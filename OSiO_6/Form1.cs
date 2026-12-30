using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;

namespace OSiO_6
{
    public partial class MainForm : Form
    {
        // P/Invoke объявления 
        [DllImport("kernel32.dll")]
        public static extern void GetNativeSystemInfo(out SYSTEM_INFO lpSystemInfo);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool GlobalMemoryStatusEx(ref MEMORYSTATUSEX lpBuffer);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern IntPtr VirtualQueryEx(IntPtr hProcess, IntPtr lpAddress, out MEMORY_BASIC_INFORMATION lpBuffer, IntPtr dwLength);
        
        // Структуры 

        [StructLayout(LayoutKind.Sequential)]
        public struct SYSTEM_INFO
        {
            public ushort wProcessorArchitecture;
            public ushort wReserved;
            public uint dwPageSize;
            public IntPtr lpMinimumApplicationAddress;
            public IntPtr lpMaximumApplicationAddress;
            public IntPtr dwActiveProcessorMask;
            public uint dwNumberOfProcessors;
            public uint dwProcessorType;
            public uint dwAllocationGranularity;
            public ushort dwProcessorLevel;
            public ushort dwProcessorRevision;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct MEMORYSTATUSEX
        {
            public uint dwLength;
            public uint dwMemoryLoad;
            public ulong ullTotalPhys;
            public ulong ullAvailPhys;
            public ulong ullTotalPageFile;
            public ulong ullAvailPageFile;
            public ulong ullTotalVirtual;
            public ulong ullAvailVirtual;
            public ulong ullAvailExtendedVirtual;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct MEMORY_BASIC_INFORMATION
        {
            public IntPtr BaseAddress;
            public IntPtr AllocationBase;
            public uint AllocationProtect;
            public IntPtr RegionSize;
            public uint State;
            public uint Protect;
            public uint Type;
        }

        // Конструктор 

        public MainForm()
        {
            InitializeComponent();
        }

        // Обработчики 

        private void getSystemInfoButton_Click(object sender, EventArgs e)
        {
            SYSTEM_INFO si;
            GetNativeSystemInfo(out si);

            StringBuilder result = new(" GetSystemInfo() \r\n");
            result.Append($"Архитектура процессора: {GetArchitectureName(si.wProcessorArchitecture)}\r\n");
            result.Append($"Размер страницы: {si.dwPageSize} байт\r\n");
            result.Append($"Минимальный адрес приложения: 0x{si.lpMinimumApplicationAddress.ToInt64():X}\r\n");
            result.Append($"Максимальный адрес приложения: 0x{si.lpMaximumApplicationAddress.ToInt64():X}\r\n");
            result.Append($"Маска активных процессоров: 0x{si.dwActiveProcessorMask.ToInt64():X}\r\n");
            result.Append($"Количество процессоров: {si.dwNumberOfProcessors}\r\n");
            result.Append($"Тип процессора: {GetProcessorTypeName(si.dwProcessorType)}\r\n");
            result.Append($"Гранулярность выделения: {si.dwAllocationGranularity} байт\r\n");
            result.Append($"Уровень процессора: {si.dwProcessorLevel}\r\n");
            result.Append($"Ревизия процессора: {si.dwProcessorRevision}\r\n");

            outputTextBox.Text = result.ToString();
        }

        private void globalMemoryStatusButton_Click(object sender, EventArgs e)
        {
            MEMORYSTATUSEX ms = new MEMORYSTATUSEX();
            ms.dwLength = (uint)Marshal.SizeOf(typeof(MEMORYSTATUSEX));
            if (!GlobalMemoryStatusEx(ref ms))
            {
                outputTextBox.Text = "GlobalMemoryStatusEx не удалась.";
                return;
            }

            StringBuilder result = new(" GlobalMemoryStatusEx() \r\n");
            result.Append($"Загрузка памяти: {ms.dwMemoryLoad}%\r\n");
            result.Append($"Всего физической памяти: {FormatBytes((long)ms.ullTotalPhys)}\r\n");
            result.Append($"Доступно физической памяти: {FormatBytes((long)ms.ullAvailPhys)}\r\n");
            result.Append($"Всего файла подкачки: {FormatBytes((long)ms.ullTotalPageFile)}\r\n");
            result.Append($"Доступно файла подкачки: {FormatBytes((long)ms.ullAvailPageFile)}\r\n");
            result.Append($"Всего виртуальной памяти: {FormatBytes((long)ms.ullTotalVirtual)}\r\n");
            result.Append($"Доступно виртуальной памяти: {FormatBytes((long)ms.ullAvailVirtual)}\r\n");

            outputTextBox.Text = result.ToString();
        }

        private void virtualQueryButton_Click(object sender, EventArgs e)
        {
            // Запрашиваем информацию о первой странице памяти текущего процесса
             // Типичный базовый адрес для .NET, но можно взять и IntPtr.Zero
            MEMORY_BASIC_INFORMATION mbi;
            int size = Marshal.SizeOf(typeof(MEMORY_BASIC_INFORMATION));

            //IntPtr currentProcess = (IntPtr)(-1);
            IntPtr currentProcess = Process.GetCurrentProcess().Handle;
            IntPtr address = (IntPtr)0x00400000;
            StringBuilder output = new(" VirtualQuery() \r\n");
            do
            {
                IntPtr result = VirtualQueryEx(currentProcess, address, out mbi, (IntPtr)size);

                if (result == IntPtr.Zero)
                {
                    int err = Marshal.GetLastWin32Error();
                    outputTextBox.Text = $"Ошибка в VirtualQueryEx. Win32Error = {err}";
                    return;
                }

                output.Append($"Запрошенный адрес: 0x{address.ToInt64():X}\r\n");
                output.Append($"Базовый адрес: 0x{mbi.BaseAddress.ToInt64():X}\r\n");
                output.Append($"Базовый адрес выделения: 0x{mbi.AllocationBase.ToInt64():X}\r\n");
                output.Append($"Защита при выделении: {GetProtectName(mbi.AllocationProtect)}\r\n");
                output.Append($"Размер региона: {FormatBytes(mbi.RegionSize.ToInt64())}\r\n");
                output.Append($"Состояние: {GetStateName(mbi.State)}\r\n");
                output.Append($"Защита: {GetProtectName(mbi.Protect)}\r\n");
                output.Append($"Тип: {GetTypeName(mbi.Type)}\r\n");

                address = (IntPtr)((long)address + (long)mbi.RegionSize);
            } while (mbi.State == 0x10000);
            outputTextBox.Text = output.ToString();
        }

        // Вспомогательные методы 

        private string GetArchitectureName(ushort arch)
        {
            switch (arch)
            {
                case 0: return "Intel (x86)";
                case 5: return "ARM";
                case 6: return "IA64";
                case 9: return "AMD64 (x64)";
                case 12: return "ARM64";
                default: return $"Неизвестно ({arch})";
            }
        }

        private string GetStateName(uint state)
        {
            switch (state)
            {
                case 0x1000: return "MEM_COMMIT (выделена)";
                case 0x2000: return "MEM_RESERVE (зарезервирована)";
                case 0x10000: return "MEM_FREE (свободна)";
                default: return $"Неизвестно (0x{state:X})";
            }
        }

        private string GetTypeName(uint type)
        {
            switch (type)
            {
                case 0x0: return "0x0 (нет типа — MEM_FREE)";
                case 0x20000: return "MEM_PRIVATE";
                case 0x40000: return "MEM_MAPPED";
                case 0x1000000: return "MEM_IMAGE";
                default: return $"Неизвестно (0x{type:X})";
            }
        }

        private string FormatBytes(long bytes)
        {
            string[] suffixes = { "Б", "КБ", "МБ", "ГБ", "ТБ" };
            int i = 0;
            double size = bytes;
            while (size >= 1024 && i < suffixes.Length - 1)
            {
                size /= 1024;
                i++;
            }
            return $"{size:F2} {suffixes[i]} ({bytes} байт)";
        }

        private string GetProcessorTypeName(uint processorType)
        {
            switch (processorType)
            {
                case 386: return "PROCESSOR_INTEL_386 (386)";
                case 486: return "PROCESSOR_INTEL_486 (486)";
                case 586: return "PROCESSOR_INTEL_PENTIUM (586)";
                case 2200: return "PROCESSOR_INTEL_IA64 (2200)";
                case 8664: return "PROCESSOR_AMD_X8664 (8664)";
                default:
                    // Для ARM и других значений константа зарезервирована / не определена
                    return $"Неизвестно / зарезервировано ({processorType})";
            }
        }

        private string GetProtectName(uint protect)
        {
            if (protect == 0) return "0x0 (нет защиты / MEM_FREE)";

            var flags = new System.Collections.Generic.List<string>();
            uint baseProtect = protect & 0xFF;

            switch (baseProtect)
            {
                case 0x01: flags.Add("PAGE_NOACCESS"); break;
                case 0x02: flags.Add("PAGE_READONLY"); break;
                case 0x04: flags.Add("PAGE_READWRITE"); break;
                case 0x08: flags.Add("PAGE_WRITECOPY"); break;
                case 0x10: flags.Add("PAGE_EXECUTE"); break;
                case 0x20: flags.Add("PAGE_EXECUTE_READ"); break;
                case 0x40: flags.Add("PAGE_EXECUTE_READWRITE"); break;
                case 0x80: flags.Add("PAGE_EXECUTE_WRITECOPY"); break;
                default: flags.Add($"0x{baseProtect:X2}"); break;
            }

            if ((protect & 0x100) != 0) flags.Add("PAGE_GUARD");
            if ((protect & 0x200) != 0) flags.Add("PAGE_NOCACHE");
            if ((protect & 0x400) != 0) flags.Add("PAGE_WRITECOMBINE");

            return $"0x{protect:X} ({string.Join(" | ", flags)})";
        }

    }
}