namespace OSiO_8
{
    using System;
    using System.IO;
    using System.Text;
    using System.Windows.Forms;

    public partial class Form1 : Form
    {
        /// <summary>Поток для чтения выбранного логического диска (том открывается как файл \\.\X:).</summary>
        private FileStream? stream;
        /// <summary>Буква диска, для которого открыт <see cref="stream"/>; null — поток не привязан.</summary>
        private string? currentDrive;
        /// <summary>Кэш сектора 0 (загрузочная запись BR с блоком BF_BPB) текущего тома.</summary>
        private byte[]? bpbCache;

        /// <summary>Создаёт форму, инициализирует элементы управления и заполняет список дисков.</summary>
        public Form1()
        {
            InitializeComponent();
            RefreshDriveList();
        }

        /// <summary>Освобождает поток диска при закрытии формы.</summary>
        private void Form1_FormClosed(object? sender, FormClosedEventArgs e)
        {
            stream?.Dispose();
        }

        #region Чтение диска

        /// <summary>
        /// Возвращает поток открытого выбранного тома (`\\.\X:`); при смене диска переоткрывает его.
        /// </summary>
        private FileStream GetStream()
        {
            if (cbDrives.SelectedItem == null) throw new Exception("Нет доступных дисков.");
            string drive = cbDrives.SelectedItem.ToString()!;
            if (stream != null && currentDrive == drive) return stream;
            stream?.Dispose();
            currentDrive = drive;
            stream = new FileStream(@"\\.\" + drive, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            return stream;
        }

        /// <summary>
        /// Читает заданное число подряд идущих секторов (по 512 байт) с открытого тома.
        /// </summary>
        /// <param name="startSector">Номер первого читаемого сектора (нумерация с 0).</param>
        /// <param name="count">Количество секторов.</param>
        /// <returns>Буфер размером 512*count байт.</returns>
        private byte[] ReadSectors(long startSector, int count)
        {
            var fs = GetStream();
            var data = new byte[512 * count];
            fs.Seek(startSector * 512L, SeekOrigin.Begin);
            int read = 0;
            while (read < data.Length)
            {
                int r = fs.Read(data, read, data.Length - read);
                if (r == 0) throw new IOException("Достигнут конец раздела.");
                read += r;
            }
            return data;
        }

        /// <summary>Читает 16-разрядное значение (little-endian) из массива байт по смещению.</summary>
        /// <param name="b">Буфер сектора.</param><param name="off">Смещение в буфере.</param>
        private static ushort ReadU16(byte[] b, int off) => (ushort)(b[off] | (b[off + 1] << 8));

        /// <summary>Читает 32-разрядное значение (little-endian) из массива байт по смещению.</summary>
        /// <param name="b">Буфер сектора.</param><param name="off">Смещение в буфере.</param>
        private static uint ReadU32(byte[] b, int off) =>
            (uint)(b[off] | (b[off + 1] << 8) | (b[off + 2] << 16) | (b[off + 3] << 24));

        /// <summary>
        /// Возвращает загрузочный сектор (BR/BF_BPB) текущего тома, предварительно проверив сигнатуры FAT32;
        /// результат кэшируется в <see cref="bpbCache"/>.
        /// </summary>
        private byte[] GetBpb()
        {
            if (bpbCache != null) return bpbCache;
            var b = ReadSectors(0, 1);
            bool isFat32 = b.Length >= 512 &&
                           Encoding.ASCII.GetString(b, 0x52, 5).StartsWith("FAT32", StringComparison.Ordinal) &&
                           ReadU16(b, 0x11) == 0 && ReadU16(b, 0x16) == 0 &&
                           b[510] == 0x55 && b[511] == 0xAA;
            if (!isFat32) throw new Exception("Выбранный том не является томом FAT32.");
            bpbCache = b;
            return b;
        }

        /// <summary>BF_BPB: число байт в секторе (поле 0x0B, обычно 512).</summary>
        private ushort BpbBytesPerSector => ReadU16(GetBpb(), 0x0B);

        /// <summary>BF_BPB: число секторов в кластере (поле 0x0D).</summary>
        private ushort BpbSecPerCluster => (ushort)GetBpb()[0x0D];

        /// <summary>BF_BPB: число резервных секторов перед первой копией FAT (поле 0x0E, обычно 32).</summary>
        private ushort BpbReservedSectors => ReadU16(GetBpb(), 0x0E);

        /// <summary>BF_BPB: число таблиц (копий) FAT (поле 0x10, обычно 2).</summary>
        private ushort BpbFatCount => (ushort)GetBpb()[0x10];

        /// <summary>BF_BPB: размер одной копии FAT в секторах (поле 0x24).</summary>
        private uint BpbFatSize => ReadU32(GetBpb(), 0x24);

        /// <summary>BF_BPB: номер кластера корневого каталога (поле 0x2C).</summary>
        private uint BpbRootCluster => ReadU32(GetBpb(), 0x2C);

        /// <summary>BF_BPB: номер сектора структуры FSInfo в резервной области (поле 0x30, обычно 1).</summary>
        private ushort BpbFsInfoSector => ReadU16(GetBpb(), 0x30);

        /// <summary>BF_BPB: номер сектора резервной копии загрузочного сектора (поле 0x32, обычно 6).</summary>
        private ushort BpbBackupBrSector => ReadU16(GetBpb(), 0x32);

        /// <summary>BF_BPB: общее число секторов в разделе (поле 0x20).</summary>
        private uint BpbTotalSectors => ReadU32(GetBpb(), 0x20);

        /// <summary>
        /// Вычисляет номер первого сектора кластера в области данных:
        /// резервные секторы + все копии FAT + (кластер - 2) секторов в кластере.
        /// </summary>
        private long ClusterFirstSector(uint cluster) =>
            BpbReservedSectors + BpbFatCount * (long)BpbFatSize + (cluster - 2L) * BpbSecPerCluster;

        /// <summary>Возвращает элемент таблицы FAT для заданного кластера (32-разрядная запись).</summary>
        private uint FatEntry(uint cluster)
        {
            int offset = (int)(cluster * 4 % 512);
            long sector = BpbReservedSectors + cluster * 4L / 512;
            return ReadU32(ReadSectors(sector, 1), offset);
        }

        /// <summary>Расшифровывает смысл значения элемента FAT на русском языке.</summary>
        private static string FatMeaning(uint v)
        {
            if (v == 0) return "свободен";
            if (v == 0x0FFFFFF7) return "повреждён";
            if (v >= 0x0FFFFFF8) return "конец цепочки";
            return "след. кластер: " + v;
        }

        #endregion

        #region Вкладка 1: сектор

        /// <summary>Обновляет набор текстовых колонок сетки с заданными заголовками.</summary>
        private static void ShowColumn(DataGridView grid, params string[] names)
        {
            grid.Columns.Clear();
            foreach (var n in names) grid.Columns.Add(n, n);
        }

        /// <summary>
        /// Выводит данные в hex-таблицу вкладки «Чтение сектора»: смещение, 16 байт в hex и ASCII.
        /// </summary>
        private void ShowHex(byte[] data)
        {
            gridHex.Columns.Clear();
            gridHex.Columns.Add("off", "Смещение");
            for (int i = 0; i < 16; i++) gridHex.Columns.Add(i.ToString("X2"), i.ToString("X2"));
            gridHex.Columns.Add("ascii", "ASCII");
            for (int row = 0; row < data.Length / 16; row++)
            {
                var cells = new object[18];
                cells[0] = (row * 16).ToString("X4");
                var ascii = new StringBuilder();
                for (int i = 0; i < 16; i++)
                {
                    byte b = data[row * 16 + i];
                    cells[i + 1] = b.ToString("X2");
                    ascii.Append(b is >= 0x20 and <= 0x7E ? (char)b : '.');
                }
                cells[17] = ascii.ToString();
                gridHex.Rows.Add(cells);
            }
            tcTabs.SelectedIndex = 0;
        }

        /// <summary>«Читать»: показывает содержимое сектора, номер которого взят из поля на форме.</summary>
        private void btnSector_Click(object? sender, EventArgs e)
        {
            try
            {
                ShowHex(ReadSectors((long)numSector.Value, 1));
            }
            catch (Exception ex) { ShowError(ex); }
        }

        #endregion

        #region Вкладка 2: BR / FSInfo

        /// <summary>«BR (сектор 0)»: показывает расшифровку основной загрузочной записи.</summary>
        private void btnBR_Click(object? sender, EventArgs e) => ShowBr(true);

        /// <summary>«Резервная копия BR»: показывает расшифровку резервного загрузочного сектора.</summary>
        private void btnBrCopy_Click(object? sender, EventArgs e) => ShowBr(false);

        /// <summary>«FSInfo»: показывает расшифровку структуры FSInfo текущего тома.</summary>
        private void btnFSInfo_Click(object? sender, EventArgs e)
        {
            try
            {
                var b = ReadSectors(BpbFsInfoSector, 1);
                ShowColumn(gridBPB, "Смещение", "Размер, байт", "Значение", "Поле");
                gridBPB.Rows.Clear();
                void add(int off, int size, string val, string name) => gridBPB.Rows.Add("0x" + off.ToString("X3"), size, val, name);
                add(0x000, 4, "0x" + ReadU32(b, 0x000).ToString("X8"), "Сигнатура структуры FSInfo (0x41615252)");
                add(0x004, 480, "0", "Резерв (нули)");
                add(0x1E4, 4, "0x" + ReadU32(b, 0x1E4).ToString("X8"), "Сигнатура (0x61417272)");
                add(0x1E8, 4, ReadU32(b, 0x1E8).ToString(), "Текущее число свободных кластеров (0xFFFFFFFF – неизвестно)");
                add(0x1EC, 4, ReadU32(b, 0x1EC).ToString(), "Номер кластера для начала поиска свободных кластеров");
                add(0x1F0, 12, "0", "Резерв (нули)");
                add(0x1FC, 4, "0x" + ReadU32(b, 0x1FC).ToString("X8"), "Сигнатура конца структуры (0xAA550000)");
                tcTabs.SelectedIndex = 1;
            }
            catch (Exception ex) { ShowError(ex); }
        }

        /// <summary>
        /// Заполняет таблицу расшифровкой полей BR/BF_BPB (таблицы 1–2 методички)
        /// для основного (<paramref name="primary"/>) или резервного загрузочного сектора.
        /// </summary>
        private void ShowBr(bool primary)
        {
            try
            {
                ushort bootSector = BpbBackupBrSector == 0 ? (ushort)6 : BpbBackupBrSector;
                byte[] br = primary ? GetBpb() : ReadSectors(bootSector, 1);
                ShowColumn(gridBPB, "Смещение", "Размер, байт", "Значение", "Поле");
                gridBPB.Rows.Clear();
                void add(int off, int size, string val, string name) => gridBPB.Rows.Add("0x" + off.ToString("X2"), size, val, name);
                add(0x00, 3, br[0].ToString("X2") + " " + br[1].ToString("X2") + " " + br[2].ToString("X2"), "Безусловный переход (jmp) на загрузочный код");
                add(0x03, 8, Encoding.ASCII.GetString(br, 0x03, 8).Trim('\0'), "Идентификатор фирмы-изготовителя");
                add(0x0B, 2, ReadU16(br, 0x0B).ToString(), "Число байт в секторе (512)");
                add(0x0D, 1, br[0x0D].ToString(), "Число секторов в кластере");
                add(0x0E, 2, ReadU16(br, 0x0E).ToString(), "Число резервных секторов в резервной области раздела");
                add(0x10, 1, br[0x10].ToString(), "Число таблиц (копий) FAT");
                add(0x11, 2, ReadU16(br, 0x11).ToString(), "Для FAT12/FAT16 – дескрипторов в корне; для FAT32 это поле 0");
                add(0x13, 2, ReadU16(br, 0x13).ToString(), "Общее число секторов, если < 65535");
                add(0x15, 1, "0x" + br[0x15].ToString("X2"), "Тип носителя (0xF8 – HDD, 0xF0 – дискета)");
                add(0x16, 2, ReadU16(br, 0x16).ToString(), "Для FAT12/FAT16 – секторов на копию FAT; для FAT32 это поле 0");
                add(0x18, 2, ReadU16(br, 0x18).ToString(), "Число секторов на дорожке (для прерывания 0x13)");
                add(0x1A, 2, ReadU16(br, 0x1A).ToString(), "Число рабочих поверхностей (для прерывания 0x13)");
                add(0x1C, 4, ReadU32(br, 0x1C).ToString(), "Число скрытых секторов перед разделом");
                add(0x20, 4, ReadU32(br, 0x20).ToString(), "Общее число секторов в разделе (>65535)");
                add(0x24, 4, ReadU32(br, 0x24).ToString(), "Количество секторов, занимаемых одной копией FAT");
                add(0x28, 2, ReadU16(br, 0x28).ToString(), "Номер активной FAT");
                add(0x2A, 2, br[0x2B].ToString() + ":" + br[0x2A].ToString(), "Номер версии FAT32 (старший:младший)");
                add(0x2C, 4, ReadU32(br, 0x2C).ToString(), "Номер кластера для первого кластера корневого каталога");
                add(0x30, 2, ReadU16(br, 0x30).ToString(), "Номер сектора структуры FSInfo в резервной области");
                add(0x32, 2, ReadU16(br, 0x32).ToString(), "Номер сектора резервной копии загрузочного сектора");
                add(0x34, 12, "0", "Зарезервировано (содержит 0)");
                add(0x40, 1, "0x" + br[0x40].ToString("X2"), "BIOS Physical Drive Number");
                add(0x41, 1, "0x" + br[0x41].ToString("X2"), "Расширенная сигнатура загрузки (0x29)");
                add(0x42, 4, "0x" + ReadU32(br, 0x42).ToString("X8"), "Сигнатура тома (Volume ID)");
                add(0x52, 8, Encoding.ASCII.GetString(br, 0x52, 8).Trim('\0'), "Метка типа FS (FAT32)");
                string bootCode = "";
                for (int i = 0x5A; i < 0x62; i++) bootCode += br[i].ToString("X2") + " ";
                add(0x5A, 0x1FE - 0x5A, bootCode + "...", "Загрузочный код (до сигнатуры 0x55AA; показаны первые 8 байт)");
                add(0x1FE, 2, "0x" + ReadU16(br, 0x1FE).ToString("X4"), "Сигнатура загрузочного диска 0x55AA");
                tcTabs.SelectedIndex = 1;
            }
            catch (Exception ex) { ShowError(ex); }
        }

        #endregion

        #region Вкладка 3: FAT и кластеры

        /// <summary>«Информация о FAT»: сводная таблица о размещении и параметрах FAT, кластерах и FSInfo.</summary>
        private void btnFATInfo_Click(object? sender, EventArgs e)
        {
            try
            {
                GetBpb();
                ShowColumn(gridFATChain, "Параметр", "Значение");
                gridFATChain.Rows.Clear();
                uint totalSectors = BpbTotalSectors;
                long clusterCount = ((long)totalSectors - BpbReservedSectors) / BpbSecPerCluster - (long)BpbFatCount * BpbFatSize;
                var fsInfo = ReadSectors(BpbFsInfoSector, 1);
                uint free = ReadU32(fsInfo, 0x1E8);
                uint nextFree = ReadU32(fsInfo, 0x1EC);
                void add(string p, string v) => gridFATChain.Rows.Add(p, v);
                add("Резервных секторов", BpbReservedSectors.ToString());
                add("Начало FAT1 (сектор)", BpbReservedSectors.ToString());
                add("Начало FAT2 (сектор)", (BpbReservedSectors + BpbFatSize).ToString());
                add("Конец FAT2 (сектор)", (BpbReservedSectors + 2L * BpbFatSize - 1).ToString());
                add("Размер FAT (секторов)", BpbFatSize.ToString());
                add("Размер FAT (байт)", ((long)BpbFatSize * BpbBytesPerSector).ToString());
                add("Копий FAT", BpbFatCount.ToString());
                add("Первый кластер корневого каталога", BpbRootCluster.ToString());
                add("Сектор FSInfo", BpbFsInfoSector.ToString());
                add("Сектор резервной копии BR", BpbBackupBrSector.ToString());
                add("Секторов в кластере", BpbSecPerCluster.ToString());
                add("Размер кластера (байт)", ((long)BpbSecPerCluster * BpbBytesPerSector).ToString());
                add("Всего секторов в разделе", totalSectors.ToString());
                add("Всего кластеров в области данных", clusterCount.ToString());
                add("Свободных кластеров (из FSInfo)", free == 0xFFFFFFFF ? "неизвестно (0xFFFFFFFF)" : free.ToString());
                add("Первый свободный кластер (из FSInfo)", nextFree == 0xFFFFFFFF ? "неизвестно (0xFFFFFFFF)" : nextFree.ToString());
                tcTabs.SelectedIndex = 2;
            }
            catch (Exception ex) { ShowError(ex); }
        }

        /// <summary>«Записи FAT»: показывает заданное число записей FAT, начиная с кластера из поля «Начиная от».</summary>
        private void btnFATEntries_Click(object? sender, EventArgs e)
        {
            long count = Math.Min((long)numFATEntries.Value, 100_000);
            try
            {
                GetBpb();
                long start = (long)numFATOffset.Value; // номер кластера, с которого начинаем показ
                ShowColumn(gridFATChain, "Кластер", "Значение FAT (hex)", "Смысл");
                gridFATChain.Rows.Clear();
                // читаем секторы FAT, покрывающие диапазон [start, start + count)
                long firstByte = start * 4;
                long sectorIndex = firstByte / 512;          // сектор FAT, в котором начинается диапазон
                int skipBytes = (int)(firstByte % 512);
                var fat = ReadSectors(BpbReservedSectors + sectorIndex,
                    (int)Math.Max(1, Math.Min(64, (skipBytes + count * 4) / 512 + 1)));
                for (long i = 0; i < count; i++)
                {
                    long pos = skipBytes + i * 4;
                    if (pos + 4 > fat.Length) break;
                    uint v = ReadU32(fat, (int)pos);
                    gridFATChain.Rows.Add(start + i, "0x" + v.ToString("X8"), FatMeaning(v));
                }
                tcTabs.SelectedIndex = 2;
            }
            catch (Exception ex) { ShowError(ex); }
        }

        /// <summary>«Цепочка кластеров»: идёт по FAT от стартового кластера до маркера конца цепочки.</summary>
        private void btnChain_Click(object? sender, EventArgs e)
        {
            uint c = (uint)numChainCluster.Value;
            try
            {
                GetBpb();
                ShowColumn(gridFATChain, "Кластер", "Значение FAT (hex)", "Смысл");
                gridFATChain.Rows.Clear();
                if (c < 2) throw new Exception("Номер кластера должен быть >= 2.");
                int guard = 0;
                while (true)
                {
                    uint v = FatEntry(c);
                    gridFATChain.Rows.Add(c, "0x" + v.ToString("X8"), FatMeaning(v));
                    if (v == 0 || v == 0x0FFFFFF7 || v >= 0x0FFFFFF8) break;
                    if (++guard > 1_000_000) throw new Exception("Слишком длинная цепочка — возможно, FAT повреждена.");
                    c = v;
                }
                tcTabs.SelectedIndex = 2;
            }
            catch (Exception ex) { ShowError(ex); }
        }

        /// <summary>«Секторы кластера»: показывает hex-дамп всех секторов кластера и синхронизирует поле «Номер сектора».</summary>
        private void btnCluster_Click(object? sender, EventArgs e)
        {
            uint cluster = (uint)numCluster.Value;
            try
            {
                GetBpb();
                if (cluster < 2) throw new Exception("Номер кластера должен быть >= 2.");
                long sector = ClusterFirstSector(cluster);
                int spc = BpbSecPerCluster;
                ShowHex(ReadSectors(sector, spc)); // покажет на вкладке «Чтение сектора»
                numSector.Value = Math.Min(sector, numSector.Maximum); // синхронизируем поле «Номер сектора»
            }
            catch (Exception ex) { ShowError(ex); }
        }

        /// <summary>Показывает окно с сообщением об ошибке для исключения <paramref name="ex"/>.</summary>
        private static void ShowError(Exception ex)
            => MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);

        #endregion

        #region Список дисков

        /// <summary>Заполняет список дисков фиксированными и съёмными томами, сохраняя текущий выбор.</summary>
        private void RefreshDriveList()
        {
            var old = (string?)cbDrives.SelectedItem;
            cbDrives.SelectedIndexChanged -= cbDrives_SelectedIndexChanged;
            cbDrives.Items.Clear();
            foreach (var d in DriveInfo.GetDrives())
                if (d.DriveType == DriveType.Fixed || d.DriveType == DriveType.Removable)
                    cbDrives.Items.Add(d.Name.TrimEnd('\\'));
            cbDrives.SelectedIndexChanged += cbDrives_SelectedIndexChanged;
            if (old != null && cbDrives.Items.Contains(old)) cbDrives.SelectedItem = old;
            else if (cbDrives.Items.Count > 0) cbDrives.SelectedIndex = 0;
        }

        /// <summary>Смена диска: сбрасывает кэш BPB и закрывает поток старого тома.</summary>
        private void cbDrives_SelectedIndexChanged(object? sender, EventArgs e)
        {
            bpbCache = null;
            stream?.Dispose();
            stream = null;
            currentDrive = null;
        }

        #endregion
    }
}
