namespace OSiO_9
{
    using System.Text;

    public partial class Form1 : Form
    {
        /// <summary>Поток для чтения выбранного тома (том открывается как файл \\.\X:).</summary>
        private FileStream? stream;
        /// <summary>Буква диска, для которого открыт <see cref="stream"/>.</summary>
        private string? currentDrive;
        /// <summary>Кэш загрузочного сектора текущего тома.</summary>
        private byte[]? bootCache;
        /// <summary>Распакованный список отрезков файла $MFT.</summary>
        private List<(long Start, long Length)>? mftRuns;
        /// <summary>Размер одной записи MFT в байтах (из поля 0x40 загрузочного сектора).</summary>
        private int mftRecordSize;

        /// <summary>Создаёт форму, инициализирует элементы управления и заполняет список дисков.</summary>
        public Form1()
        {
            InitializeComponent();
            RefreshDriveList();
        }

        /// <summary>Освобождает поток диска при закрытии формы.</summary>
        private void Form1_FormClosed(object? sender, FormClosedEventArgs e) => stream?.Dispose();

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

        /// <summary>Читает заданное число подряд идущих секторов с открытого тома.</summary>
        /// <param name="startSector">Номер первого читаемого сектора (нумерация с 0).</param>
        /// <param name="count">Количество секторов.</param>
        private byte[] ReadSectors(long startSector, int count)
        {
            int bps = BytesPerSector;
            var fs = GetStream();
            var data = new byte[bps * count];
            fs.Seek(startSector * bps, SeekOrigin.Begin);
            fs.ReadExactly(data, 0, data.Length);
            return data;
        }

        /// <summary>Читает 16-разрядное значение (little-endian) из массива байт по смещению.</summary>
        private static ushort ReadU16(byte[] b, int off) => (ushort)(b[off] | (b[off + 1] << 8));

        /// <summary>Читает 32-разрядное значение (little-endian) из массива байт по смещению.</summary>
        private static uint ReadU32(byte[] b, int off) =>
            (uint)(b[off] | (b[off + 1] << 8) | (b[off + 2] << 16) | (b[off + 3] << 24));

        /// <summary>Читает 64-разрядное значение (little-endian) из массива байт по смещению.</summary>
        private static ulong ReadU64(byte[] b, int off) =>
            ReadU32(b, off) | ((ulong)ReadU32(b, off + 4) << 32);

        /// <summary>Возвращает байты буфера в виде строки «XX XX XX».</summary>
        private static string Hex(byte[] b, int off, int count)
        {
            var sb = new StringBuilder();
            for (int i = 0; i < count; i++)
            {
                if (i > 0) sb.Append(' ');
                sb.Append(b[off + i].ToString("X2"));
            }
            return sb.ToString();
        }

        /// <summary>
        /// Возвращает загрузочный сектор текущего тома, проверив сигнатуру «NTFS» и маркер 0xAA55;
        /// результат кэшируется в <see cref="bootCache"/>.
        /// </summary>
        private byte[] GetBoot()
        {
            if (bootCache != null) return bootCache;
            var fs = GetStream();
            var b = new byte[512];
            fs.Seek(0, SeekOrigin.Begin);
            fs.ReadExactly(b, 0, b.Length);
            bool isNtfs = Encoding.ASCII.GetString(b, 0x03, 8).Trim() == "NTFS" && ReadU16(b, 0x1FE) == 0xAA55;
            if (!isNtfs) throw new Exception("Выбранный том не является томом NTFS.");
            int bps = ReadU16(b, 0x0B);
            if (bps is not (512 or 1024 or 2048 or 4096))
                throw new Exception("Некорректный размер сектора в загрузочном секторе: " + bps);
            if (bps > b.Length)
            {
                var full = new byte[bps];
                fs.Seek(0, SeekOrigin.Begin);
                fs.ReadExactly(full, 0, full.Length);
                b = full;
            }
            bootCache = b;
            return b;
        }

        /// <summary>Загрузочный сектор: число байт в секторе (поле 0x0B).</summary>
        private ushort BytesPerSector => ReadU16(GetBoot(), 0x0B);

        /// <summary>Загрузочный сектор: число секторов в кластере (поле 0x0D).</summary>
        private byte SectorsPerCluster => GetBoot()[0x0D];

        /// <summary>Загрузочный сектор: стартовый кластер файла $MFT (поле 0x30).</summary>
        private long MftStartCluster => (long)ReadU64(GetBoot(), 0x30);

        /// <summary>Размер кластера в байтах.</summary>
        private int ClusterSize => SectorsPerCluster * BytesPerSector;

        /// <summary>
        /// Размер записи MFT. Поле 0x40 — знаковый логарифм: если значение положительное,
        /// это число кластеров на запись, если отрицательное — логарифм размера в байтах (обычно 0xF6 = 1024 байта).
        /// </summary>
        private int RecordSize
        {
            get
            {
                if (mftRecordSize != 0) return mftRecordSize;
                sbyte n = (sbyte)GetBoot()[0x40];
                long size = n > 0 ? n * (long)ClusterSize : n is < 0 and >= -30 ? 1L << -n : 0;
                if (size is < 512 or > 65536)
                    throw new Exception("Некорректный размер записи MFT (поле 0x40 = " + GetBoot()[0x40] + ").");
                mftRecordSize = (int)size;
                return mftRecordSize;
            }
        }

        #endregion

        #region Загрузочный сектор

        /// <summary>Обновляет набор текстовых колонок сетки с заданными заголовками.</summary>
        private static void ShowColumn(DataGridView grid, params string[] names)
        {
            grid.Columns.Clear();
            foreach (var n in names) grid.Columns.Add(n, n);
        }

        /// <summary>Выводит hex-дамп данных: смещение, 16 байт в hex и ASCII.</summary>
        private static void ShowHex(DataGridView grid, byte[] data)
        {
            ShowColumn(grid, "Смещение");
            for (int i = 0; i < 16; i++) grid.Columns.Add(i.ToString("X2"), i.ToString("X2"));
            grid.Columns.Add("ascii", "ASCII");
            grid.Rows.Clear();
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
                grid.Rows.Add(cells);
            }
        }

        /// <summary>«Читать загрузочный сектор»: показывает его содержимое и расшифровку полей.</summary>
        private void btnBoot_Click(object? sender, EventArgs e)
        {
            try
            {
                var b = GetBoot();
                ShowHex(gridHex, b);
                ShowColumn(gridBoot, "Смещение", "Размер, байт", "Значение", "Поле");
                gridBoot.Rows.Clear();
                void add(int off, int size, string val, string name) =>
                    gridBoot.Rows.Add("0x" + off.ToString("X2"), size, val, name);

                add(0x00, 3, Hex(b, 0x00, 3), "Команда перехода на загрузочный код");
                add(0x03, 8, Encoding.ASCII.GetString(b, 0x03, 8).Trim(), "Сигнатура 'NTFS '");
                add(0x0B, 2, ReadU16(b, 0x0B).ToString(), "Количество байт в секторе");
                add(0x0D, 1, b[0x0D].ToString(), "Количество секторов в кластере");
                add(0x0E, 2, ReadU16(b, 0x0E).ToString(), "Должно равняться нулю");
                add(0x10, 3, Hex(b, 0x10, 3), "Не используется (нули)");
                add(0x13, 2, ReadU16(b, 0x13).ToString(), "Не используется");
                add(0x15, 1, "0x" + b[0x15].ToString("X2"), "Тип носителя");
                add(0x16, 2, ReadU16(b, 0x16).ToString(), "Должно равняться нулю");
                add(0x18, 2, ReadU16(b, 0x18).ToString(), "Число секторов на дорожке");
                add(0x1A, 2, ReadU16(b, 0x1A).ToString(), "Число рабочих поверхностей");
                add(0x1C, 4, ReadU32(b, 0x1C).ToString(), "Не используется");
                add(0x20, 4, ReadU32(b, 0x20).ToString(), "Должно равняться нулю");
                add(0x24, 4, "0x" + ReadU32(b, 0x24).ToString("X8"), "Не используется");
                add(0x28, 8, ReadU64(b, 0x28).ToString(), "Число секторов в томе");
                add(0x30, 8, ReadU64(b, 0x30).ToString(), "Стартовый кластер MFT");
                add(0x38, 8, ReadU64(b, 0x38).ToString(), "Стартовый кластер копии MFT ($MFTMirr)");
                add(0x40, 1,
                    b[0x40].ToString() + " (0x" + b[0x40].ToString("X2") + ")",
                    "Кластеров на запись MFT (двоичный логарифм); размер записи = " + RecordSize + " байт");
                add(0x41, 3, Hex(b, 0x41, 3), "Не используется");
                add(0x44, 1, b[0x44].ToString(), "Кластеров на индексную запись");
                add(0x45, 3, Hex(b, 0x45, 3), "Не используется");
                add(0x48, 8, "0x" + ReadU64(b, 0x48).ToString("X16"), "Серийный номер тома");
                add(0x50, 4, "0x" + ReadU32(b, 0x50).ToString("X8"), "Не используется");
                add(0x54, 426, Hex(b, 0x54, 8) + " ...", "Загрузочный код (показаны первые 8 байт)");
                add(0x1FE, 2, "0x" + ReadU16(b, 0x1FE).ToString("X4"), "Маркер конца (0xAA55)");
                tcTabs.SelectedIndex = 0;
            }
            catch (Exception ex) { ShowError(ex); }
        }

        #endregion

        #region Запись MFT

        /// <summary>
        /// Восстанавливает содержимое секторов записи по массиву обновления (update sequence array):
        /// проверяет номер последовательности в конце каждого сектора и подставляет сохранённые слова.
        /// </summary>
        private static void ApplyFixup(byte[] rec, int bytesPerSector)
        {
            int usaOffset = ReadU16(rec, 0x04);
            int usaCount = ReadU16(rec, 0x06);
            if (usaCount < 2 || usaOffset + usaCount * 2 > rec.Length)
                throw new Exception("Некорректный заголовок записи MFT (массив обновления).");
            ushort usn = ReadU16(rec, usaOffset);
            for (int i = 1; i < usaCount; i++)
            {
                int end = i * bytesPerSector - 2;
                if (end + 2 > rec.Length) break;
                if (ReadU16(rec, end) != usn)
                    throw new Exception("Запись MFT повреждена: не совпала последовательность обновления.");
            }
            for (int i = 1; i < usaCount; i++)
            {
                int end = i * bytesPerSector - 2;
                if (end + 2 > rec.Length) break;
                ushort value = ReadU16(rec, usaOffset + i * 2);
                rec[end] = (byte)value;
                rec[end + 1] = (byte)(value >> 8);
            }
        }

        /// <summary>Возвращает смещение первого атрибута заданного типа в записи MFT (или -1).</summary>
        private static int FindAttrOffset(byte[] rec, uint type)
        {
            int off = ReadU16(rec, 0x14);
            while (off + 8 <= rec.Length)
            {
                uint t = ReadU32(rec, off);
                if (t == 0xFFFFFFFF) return -1;
                int len = ReadU16(rec, off + 4);
                if (len < 8 || off + len > rec.Length) return -1;
                if (t == type) return off;
                off += len;
            }
            return -1;
        }

        /// <summary>
        /// Распаковывает список отрезков (run-list) нерезидентного атрибута.
        /// Адреса отрезков хранятся как приращения к предыдущему начальному кластеру.
        /// </summary>
        private static List<(long Start, long Length)> ParseRuns(byte[] rec, int offset)
        {
            var runs = new List<(long Start, long Length)>();
            long lcn = 0;
            int off = offset;
            while (off < rec.Length)
            {
                byte header = rec[off++];
                if (header == 0) break;
                int lengthSize = header & 0x0F;
                int offsetSize = header >> 4;
                if (lengthSize == 0 || offsetSize == 0 || off + lengthSize + offsetSize > rec.Length)
                    throw new Exception("Некорректный список отрезков.");
                long length = 0;
                for (int i = 0; i < lengthSize; i++) length |= (long)rec[off++] << (8 * i);
                long delta = 0;
                for (int i = 0; i < offsetSize; i++) delta |= (long)rec[off++] << (8 * i);
                int shift = (8 - offsetSize) * 8;
                delta = (delta << shift) >> shift; // знаковое расширение поля смещения
                lcn += delta;
                if (length <= 0 || lcn < 0) throw new Exception("Некорректный отрезок в списке.");
                runs.Add((lcn, length));
            }
            return runs;
        }

        /// <summary>
        /// Читает запись MFT по её физическому адресу. Для записей 'FILE' восстанавливает секторы
        /// по массиву обновления; нулевая запись считается неиспользуемой.
        /// </summary>
        private byte[] ReadRecordAtSector(long sector)
        {
            int bps = BytesPerSector;
            int count = (RecordSize + bps - 1) / bps;
            var rec = ReadSectors(sector, count);
            uint signature = ReadU32(rec, 0x00);
            if (signature == 0x454C4946) // 'FILE'
            {
                ApplyFixup(rec, bps);
            }
            else if (signature == 0x44414142) // 'BAAD'
            {
                throw new Exception("Запись MFT повреждена (сигнатура BAAD).");
            }
            else if (signature != 0)
            {
                throw new Exception("В секторе " + sector + " нет корректной записи MFT (сигнатура 0x" + signature.ToString("X8") + ").");
            }
            return rec;
        }

        /// <summary>
        /// Возвращает список отрезков файла $MFT: читает запись 0, находит в ней атрибут $DATA
        /// и распаковывает его список отрезков.
        /// </summary>
        private List<(long Start, long Length)> GetMftRuns()
        {
            if (mftRuns != null) return mftRuns;
            var rec = ReadRecordAtSector(MftStartCluster * SectorsPerCluster);
            int dataOff = FindAttrOffset(rec, 0x80);
            if (dataOff < 0) throw new Exception("В записи $MFT не найден атрибут $DATA.");
            if (rec[dataOff + 8] == 0) throw new Exception("Атрибут $DATA записи $MFT резидентный (некорректно).");
            mftRuns = ParseRuns(rec, dataOff + ReadU16(rec, dataOff + 0x20));
            return mftRuns;
        }

        /// <summary>
        /// Читает запись MFT с заданным номером, находя её физический сектор через отрезки $MFT.
        /// </summary>
        private byte[] ReadRecord(long number, out long sector)
        {
            var runs = GetMftRuns();
            long offset = number * RecordSize;
            long passed = 0;
            foreach (var run in runs)
            {
                long runBytes = run.Length * ClusterSize;
                if (offset < passed + runBytes)
                {
                    long inside = offset - passed;
                    long lcn = run.Start + inside / ClusterSize;
                    sector = lcn * SectorsPerCluster + (inside % ClusterSize) / BytesPerSector;
                    return ReadRecordAtSector(sector);
                }
                passed += runBytes;
            }
            throw new Exception("Запись №" + number + " выходит за пределы файла $MFT.");
        }

        /// <summary>
        /// «Читать запись»: выводит сведения о записи MFT с заданным номером
        /// и список отрезков её нерезидентного атрибута $DATA.
        /// </summary>
        private void btnRecord_Click(object? sender, EventArgs e)
        {
            try
            {
                long number = (long)numRecord.Value;
                byte[] rec = ReadRecord(number, out long sector);

                ShowColumn(gridRecord, "Параметр", "Значение");
                gridRecord.Rows.Clear();
                void add(string p, string v) => gridRecord.Rows.Add(p, v);

                ushort flags = ReadU16(rec, 0x16);
                bool inUse = (flags & 0x01) != 0;
                bool isDir = (flags & 0x02) != 0;
                string type = !inUse ? "не используется" : isDir ? "каталог" : "файл";
                uint signature = ReadU32(rec, 0x00);

                add("Сигнатура записи", signature == 0 ? "нет (нули)" : Encoding.ASCII.GetString(rec, 0, 4));
                add("Номер записи в заголовке", ReadU32(rec, 0x2C).ToString());
                add("Начальный сектор записи", sector.ToString());
                add("Запись описывает", type + " (флаги 0x" + flags.ToString("X4") + ")");
                add("Реальный размер записи (байт)", ReadU32(rec, 0x18).ToString());
                add("Выделенный размер записи (байт)", ReadU32(rec, 0x1C).ToString());
                add("Номер последовательности", ReadU16(rec, 0x10).ToString());
                add("Счётчик жёстких ссылок", ReadU16(rec, 0x12).ToString());
                add("Ссылка на базовую запись", ReadU64(rec, 0x20).ToString());
                add("Номер последовательности $LogFile (LSN)", ReadU64(rec, 0x08).ToString());
                add("Смещение первого атрибута", "0x" + ReadU16(rec, 0x14).ToString("X4"));

                ShowColumn(gridRuns, "№", "Начальный кластер (LCN)", "Кластеров", "Первый сектор", "Размер, байт");
                gridRuns.Rows.Clear();

                int dataOff = inUse ? FindAttrOffset(rec, 0x80) : -1;
                if (!inUse)
                {
                    add("Атрибут $DATA", "— (запись не используется)");
                }
                else if (dataOff < 0)
                {
                    add("Атрибут $DATA", isDir ? "отсутствует (каталог)" : "не найден");
                }
                else if (rec[dataOff + 8] == 0)
                {
                    add("Атрибут $DATA", "резидентный");
                    add("Размер данных (байт)", ReadU32(rec, dataOff + 0x10).ToString());
                }
                else
                {
                    add("Атрибут $DATA", "нерезидентный");
                    add("Реальный размер файла (байт)", ReadU64(rec, dataOff + 0x30).ToString());
                    add("Выделено под данные (байт)", ReadU64(rec, dataOff + 0x28).ToString());
                    add("Начальный VCN", ReadU64(rec, dataOff + 0x10).ToString());
                    add("Конечный VCN", ReadU64(rec, dataOff + 0x18).ToString());
                    var fileRuns = ParseRuns(rec, dataOff + ReadU16(rec, dataOff + 0x20));
                    int i = 1;
                    foreach (var run in fileRuns)
                        gridRuns.Rows.Add(i++, run.Start, run.Length,
                            run.Start * SectorsPerCluster, run.Length * (long)ClusterSize);
                }
                tcTabs.SelectedIndex = 1;
            }
            catch (Exception ex) { ShowError(ex); }
        }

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

        /// <summary>Смена диска: сбрасывает кэш загрузочного сектора и списка отрезков, закрывает поток.</summary>
        private void cbDrives_SelectedIndexChanged(object? sender, EventArgs e)
        {
            bootCache = null;
            mftRuns = null;
            mftRecordSize = 0;
            stream?.Dispose();
            stream = null;
            currentDrive = null;
        }

        /// <summary>Показывает окно с сообщением об ошибке для исключения <paramref name="ex"/>.</summary>
        private static void ShowError(Exception ex)
            => MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);

        #endregion
    }
}
