using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace PE11
{
    public sealed class NotPeFileException : Exception
    {
        public NotPeFileException(string message) : base(message) { }
    }

    public sealed class Sheet
    {
        public string Title;
        public string[] Columns;
        public List<string[]> Rows = new List<string[]>();

        public Sheet(string title, params string[] columns)
        {
            Title = title;
            Columns = columns.Length == 0
                ? new[] { "Смещение", "Название поля", "Размер", "Значение" } : columns;
        }
    }

    // Читается только структура файла. Код выбранной программы не запускается.
    public sealed class PeReader
    {
        public readonly List<Sheet> Sheets = new List<Sheet>();
        public string Summary { get; private set; }
        public long FileSize { get; private set; }

        private readonly BinaryReader input;
        private Sheet current;
        private long Position
        {
            get { return input.BaseStream.Position; }
            set { input.BaseStream.Position = value; }
        }

        public static PeReader Read(string path)
        {
            using (var stream = File.OpenRead(path))
            using (var reader = new BinaryReader(stream))
            {
                return new PeReader(reader);
            }
        }

        private static void Require(bool ok, string error)
        {
            if (!ok) throw new InvalidDataException(error);
        }

        private static void RequirePe(bool ok, string error)
        {
            if (!ok) throw new NotPeFileException(error);
        }

        private void Begin(string title)
        {
            current = new Sheet(title);
            Sheets.Add(current);
        }

        private static string HexOffset(long offset)
        {
            return "0x" + offset.ToString("X4");
        }

        private static string HexValue(ulong value, int bytes)
        {
            return "0x" + value.ToString("X" + (2 * bytes));
        }

        // BinaryReader читает целые числа в порядке little-endian.
        private ulong ReadValue(int bytes)
        {
            switch (bytes)
            {
                case 1: return input.ReadByte();
                case 2: return input.ReadUInt16();
                case 4: return input.ReadUInt32();
                case 8: return input.ReadUInt64();
                default: throw new ArgumentOutOfRangeException("bytes");
            }
        }

        private ulong Field(string name, int bytes = 2)
        {
            long offset = Position;
            ulong value = ReadValue(bytes);
            current.Rows.Add(new[] { HexOffset(offset), name,
                bytes.ToString(), HexValue(value, bytes) });
            return value;
        }

        private ulong SectionField(Sheet table, string section, string name, int bytes)
        {
            long offset = Position;
            ulong value = ReadValue(bytes);
            table.Rows.Add(new[] { section, HexOffset(offset), name,
                bytes.ToString(), HexValue(value, bytes) });
            return value;
        }

        private void Fields(int bytes, string names)
        {
            foreach (string name in names.Split(' '))
            {
                Field(name, bytes);
            }
        }

        private PeReader(BinaryReader reader)
        {
            input = reader;
            long length = input.BaseStream.Length;
            FileSize = length;

            Begin("DOS-заголовок");
            RequirePe(length >= 2, "Файл не является PE-файлом: файл слишком мал.");
            RequirePe(Field("e_magic") == 0x5A4D,
                "Файл не является PE-файлом: отсутствует сигнатура MZ.");
            RequirePe(length >= 64,
                "Файл не является PE-файлом: неполный DOS-заголовок.");
            Fields(2, "e_cblp e_cp e_crlc e_cparhdr e_minalloc e_maxalloc e_ss e_sp e_csum e_ip e_cs e_lfarlc e_ovno");
            for (int i = 0; i < 4; i++) Field("e_res[" + i + "]");
            Fields(2, "e_oemid e_oeminfo");
            for (int i = 0; i < 10; i++) Field("e_res2[" + i + "]");
            long pe = (long)Field("e_lfanew", 4);
            RequirePe(pe >= 64 && pe + 24 <= length,
                "Файл не является PE-файлом: PE-заголовок находится за границами файла.");

            Position = pe;
            Begin("Обязательная часть PE-заголовка");
            RequirePe(Field("Signature", 4) == 0x4550,
                "Файл не является PE-файлом: неверная сигнатура PE.");
            Field("Machine");
            int count = (int)Field("NumberOfSections");
            Fields(4, "TimeDateStamp PointerToSymbolTable NumberOfSymbols");
            int size = (int)Field("SizeOfOptionalHeader");
            bool dll = (Field("Characteristics") & 0x2000) != 0;

            Require(size >= 2, "Отсутствует опциональный заголовок.");
            Require(Position + size <= length, "Опциональный заголовок выходит за границы файла.");
            long table = Position + size;
            Require(count <= 96 && table + 40L * count <= length,
                "Некорректная таблица разделов.");

            bool wide = ReadOptional(table);
            Position = table;
            ReadSections(count, length);
            Summary = String.Format("{0}, {1}, PE-заголовок: 0x{2:X}, разделов: {3}",
                wide ? "PE32+" : "PE32", dll ? "DLL" : "EXE", pe, count);
        }

        private bool ReadOptional(long end)
        {
            Begin("Опциональная часть PE-заголовка");
            long start = Position;
            ulong magic = Field("Magic");
            bool wide = magic == 0x20B;
            Require(wide || magic == 0x10B, "Неизвестный формат опционального заголовка.");
            Require(end - start >= (wide ? 112 : 96), "Неполный опциональный заголовок.");
            int width = wide ? 8 : 4;
            Fields(1, "MajorLinkerVersion MinorLinkerVersion");
            Fields(4, "SizeOfCode SizeOfInitializedData SizeOfUninitializedData AddressOfEntryPoint BaseOfCode");
            if (!wide) Field("BaseOfData", 4);
            Field("ImageBase", width);
            Fields(4, "SectionAlignment FileAlignment");
            Fields(2, "MajorOperatingSystemVersion MinorOperatingSystemVersion MajorImageVersion MinorImageVersion MajorSubsystemVersion MinorSubsystemVersion");
            Fields(4, "Win32VersionValue SizeOfImage SizeOfHeaders CheckSum");
            Fields(2, "Subsystem DllCharacteristics");
            Fields(width, "SizeOfStackReserve SizeOfStackCommit SizeOfHeapReserve SizeOfHeapCommit");
            Field("LoaderFlags", 4);
            long count = (long)Field("NumberOfRvaAndSizes", 4);
            Require(Position + count * 8 <= end, "Каталоги данных выходят за границы опционального заголовка.");

            Begin("Каталоги данных (опциональная часть PE-заголовка)");
            string[] names = "Export Import Resource Exception Security BaseReloc Debug Architecture GlobalPtr TLS LoadConfig BoundImport IAT DelayImport CLR Reserved".Split(' ');
            for (int i = 0; i < (int)count; i++)
            {
                string name = i < names.Length ? names[i] : i.ToString();
                Field(name + (i == 4 ? ".FileOffset" : ".VirtualAddress"), 4);
                Field(name + ".Size", 4);
            }
            return wide;
        }

        private void ReadSections(int count, long length)
        {
            var list = new Sheet("Список разделов", "Смещение", "Имя", "RVA", "Размер в файле", "Начало данных");
            Sheets.Add(list);
            var table = new Sheet("Таблица разделов", "Раздел", "Смещение", "Название поля", "Размер", "Значение");
            Sheets.Add(table);
            for (int i = 1; i <= count; i++)
            {
                string offset = HexOffset(Position);
                string name = Encoding.ASCII.GetString(input.ReadBytes(8)).Split('\0')[0];
                string section = i + (name.Length > 0 ? " (" + name + ")" : "");
                table.Rows.Add(new[] { section, offset, "Name", "8", name });
                SectionField(table, section, "VirtualSize", 4);
                ulong rva = SectionField(table, section, "VirtualAddress", 4);
                ulong size = SectionField(table, section, "SizeOfRawData", 4);
                ulong raw = SectionField(table, section, "PointerToRawData", 4);
                Require(size == 0 || raw + size <= (ulong)length, "Данные раздела выходят за границы файла.");
                SectionField(table, section, "PointerToRelocations", 4);
                SectionField(table, section, "PointerToLinenumbers", 4);
                SectionField(table, section, "NumberOfRelocations", 2);
                SectionField(table, section, "NumberOfLinenumbers", 2);
                SectionField(table, section, "Characteristics", 4);
                list.Rows.Add(new[] { offset, name, "0x" + rva.ToString("X4"),
                    "0x" + size.ToString("X4"), "0x" + raw.ToString("X4") });
            }
        }
    }
}
