using System.Runtime.InteropServices;

namespace Memory
{
    public partial class MainForm : Form
    {
        // СТРУКТУРЫ, возвращаемые Win32 API.
        // LayoutKind.Sequential — поля идут в том же порядке, как в C.

        // SYSTEM_INFO — сведения о процессоре и границах адресного пространства
        [StructLayout(LayoutKind.Sequential)]
        public struct SYSTEM_INFO
        {
            public ushort wProcessorArchitecture;   // 0=x86, 9=x64, 12=ARM64
            public ushort wReserved;
            public uint dwPageSize;                 // размер страницы (обычно 4096)
            public IntPtr lpMinimumApplicationAddress;  // нижняя граница
            public IntPtr lpMaximumApplicationAddress;  // верхняя граница
            public IntPtr dwActiveProcessorMask;        // маска активных CPU
            public uint dwNumberOfProcessors;           // число процессоров
            public uint dwProcessorType;                // тип (устаревшее)
            public uint dwAllocationGranularity;        // шаг выделения (64 Кб)
            public ushort wProcessorLevel;              // уровень (6, 15, ...)
            public ushort wProcessorRevision;           // ревизия
        }

        // MEMORYSTATUS — текущее состояние физической и виртуальной памяти
        [StructLayout(LayoutKind.Sequential)]
        public struct MEMORYSTATUSEX
        {
            public uint dwLength;                  // ОБЯЗАТЕЛЬНО = Marshal.SizeOf<MEMORYSTATUSEX>()
            public uint dwMemoryLoad;
            public ulong ullTotalPhys;             // 64-бит!
            public ulong ullAvailPhys;
            public ulong ullTotalPageFile;
            public ulong ullAvailPageFile;
            public ulong ullTotalVirtual;
            public ulong ullAvailVirtual;
            public ulong ullAvailExtendedVirtual;
        }

        // MEMORY_BASIC_INFORMATION — сведения о конкретном регионе памяти
        [StructLayout(LayoutKind.Sequential)]
        public struct MEMORY_BASIC_INFORMATION
        {
            public IntPtr BaseAddress;      // базовый адрес региона
            public IntPtr AllocationBase;   // базовый адрес выделения
            public uint AllocationProtect;  // исходный атрибут защиты
            public IntPtr RegionSize;       // размер региона (байт)
            public uint State;              // MEM_COMMIT / MEM_RESERVE / MEM_FREE
            public uint Protect;            // текущий атрибут защиты
            public uint Type;               // MEM_IMAGE / MEM_MAPPED / MEM_PRIVATE
        }

        // P/INVOKE — функции из kernel32.dll

        // Заполняет SYSTEM_INFO сведениями о системе
        [DllImport("kernel32.dll")]
        private static extern void GetSystemInfo(out SYSTEM_INFO lpSystemInfo);

        // Заполняет MEMORYSTATUS текущим состоянием памяти
        [DllImport("kernel32.dll")]
        private static extern bool GlobalMemoryStatusEx(ref MEMORYSTATUSEX lpBuffer);

        // Возвращает информацию о регионе по заданному адресу
        [DllImport("kernel32.dll")]
        private static extern IntPtr VirtualQuery(IntPtr lpAddress,
            out MEMORY_BASIC_INFORMATION lpBuffer, IntPtr dwLength);

        // Константы
        private const uint MEM_COMMIT = 0x1000;   // физическая память выделена
        private const uint MEM_RESERVE = 0x2000;  // регион зарезервирован
        private const uint MEM_RELEASE = 0x8000;  // полное освобождение региона
        private const uint MEM_FREE = 0x10000;    // свободный регион
        private const uint PAGE_READWRITE = 0x04; // страницы доступны для чтения/записи

        public MainForm()
        {
            InitializeComponent();
        }

        private void Log(string msg) => _log.AppendText(msg + Environment.NewLine);

        // GetSystemInfo — выводит базовые сведения о системе.
        private void ShowSystemInfo()
        {
            _log.Clear();
            Log("GetSystemInfo");
            GetSystemInfo(out SYSTEM_INFO si);   // out — функция заполнит структуру

            // Расшифровка архитектуры
            string arch = si.wProcessorArchitecture switch
            {
                0 => "Intel x86",
                5 => "ARM",
                9 => "AMD64 (x64)",
                12 => "ARM64",
                _ => $"Неизвестная ({si.wProcessorArchitecture})"
            };

            Log($"Архитектура:                {arch}");
            Log($"Размер страницы:            {si.dwPageSize} байт (0x{si.dwPageSize:X})");
            Log($"Минимальный адрес:          0x{si.lpMinimumApplicationAddress.ToInt64():X}");
            Log($"Максимальный адрес:         0x{si.lpMaximumApplicationAddress.ToInt64():X}");
            Log($"Число процессоров:          {si.dwNumberOfProcessors}");
            Log($"Маска активных процессоров: 0x{si.dwActiveProcessorMask.ToInt64():X}");
            Log($"Тип процессора:             {si.dwProcessorType}");
            Log($"Гранулярность выделения:    0x{si.dwAllocationGranularity:X} байт");
            Log($"Уровень процессора:         {si.wProcessorLevel}");
            Log($"Ревизия процессора:         0x{si.wProcessorRevision:X4}");
        }

        // GlobalMemoryStatus — текущее состояние памяти.
        private void ShowMemoryStatus()
        {
            _log.Clear();
            Log("GlobalMemoryStatus");
            var ms = new MEMORYSTATUSEX();
            ms.dwLength = (uint)Marshal.SizeOf<MEMORYSTATUSEX>();
            if (!GlobalMemoryStatusEx(ref ms))
            {
                Log($"GlobalMemoryStatusEx: ошибка {Marshal.GetLastWin32Error()}");
                return;
            }

            Log($"Загрузка памяти:            {ms.dwMemoryLoad}%");
            Log($"Всего физической:           {ms.ullTotalPhys / 1024.0 / 1024:F1} Мб");
            Log($"Доступно физической:        {ms.ullAvailPhys / 1024.0 / 1024:F1} Мб");
            Log($"Всего файла подкачки:       {ms.ullTotalPageFile / 1024.0 / 1024:F1} Мб");
            Log($"Доступно файла подкачки:    {ms.ullAvailPageFile / 1024.0 / 1024:F1} Мб");
            Log($"Всего виртуальной:          {ms.ullTotalVirtual / 1024.0 / 1024:F1} Мб");
            Log($"Доступно виртуальной:       {ms.ullAvailVirtual / 1024.0 / 1024:F1} Мб");
        }

        // VirtualQuery — карта регионов адресного пространства.
        // Идём от минимального адреса к максимальному.
        // На каждом шаге получаем информацию о регионе и перескакиваем
        // на следующий: addr = BaseAddress + RegionSize.
        private void ShowVirtualQuery()
        {
            _log.Clear();
            Log("VirtualQuery — карта регионов");

            GetSystemInfo(out SYSTEM_INFO si);
            IntPtr addr = si.lpMinimumApplicationAddress;
            IntPtr maxAddr = si.lpMaximumApplicationAddress;
            int size = Marshal.SizeOf<MEMORY_BASIC_INFORMATION>();   // размер структуры

            int count = 0;
            while (addr.ToInt64() < maxAddr.ToInt64() && count < 25)   // ограничим 25 регионами
            {
                IntPtr result = VirtualQuery(addr, out MEMORY_BASIC_INFORMATION mbi, (IntPtr)size);
                if (result == IntPtr.Zero) break;  // дальше нет информации

                Log($"\r\nРегион {++count}");
                Log($"BaseAddress:     0x{mbi.BaseAddress.ToInt64():X16}");
                Log($"AllocationBase:  0x{mbi.AllocationBase.ToInt64():X16}");
                Log($"RegionSize:      {mbi.RegionSize.ToInt64() / 1024} Кб");
                Log($"State:           0x{mbi.State:X8} ({StateToString(mbi.State)})");
                Log($"Protect:         0x{mbi.Protect:X8} ({ProtectToString(mbi.Protect)})");
                Log($"Type:            0x{mbi.Type:X8} ({TypeToString(mbi.Type)})");

                // Переход к следующему региону
                addr = (IntPtr)(mbi.BaseAddress.ToInt64() + mbi.RegionSize.ToInt64());
            }
        }

        // Расшифровки констант состояния/защиты/типа памяти.
        private string StateToString(uint state) => state switch
        {
            0x1000 => "MEM_COMMIT",
            0x2000 => "MEM_RESERVE",
            0x10000 => "MEM_FREE",
            0x4000 => "MEM_RESET",
            0x80000 => "MEM_TOP_DOWN",
            _ => "?"
        };

        private string ProtectToString(uint protect) => protect switch
        {
            0x01 => "PAGE_NOACCESS",
            0x02 => "PAGE_READONLY",
            0x04 => "PAGE_READWRITE",
            0x08 => "PAGE_WRITECOPY",
            0x10 => "PAGE_EXECUTE",
            0x20 => "PAGE_EXECUTE_READ",
            0x40 => "PAGE_EXECUTE_READWRITE",
            0x80 => "PAGE_EXECUTE_WRITECOPY",
            _ => "?"
        };

        private string TypeToString(uint type) => type switch
        {
            0x1000000 => "MEM_IMAGE",
            0x40000 => "MEM_MAPPED",
            0x20000 => "MEM_PRIVATE",
            0 => "(free)",
            _ => "?"
        };

        private void _btnSystemInfo_Click(object sender, EventArgs e)
        {
            ShowSystemInfo();
        }

        private void _btnMemoryStatus_Click(object sender, EventArgs e)
        {
            ShowMemoryStatus();
        }

        private void _btnVirtualQuery_Click(object sender, EventArgs e)
        {
            ShowVirtualQuery();
        }
    }
}
