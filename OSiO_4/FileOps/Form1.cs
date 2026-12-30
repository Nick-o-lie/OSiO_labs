using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;

namespace FileOps
{
    public partial class MainForm : Form
    {
        // БЛОК P/INVOKE — объявления Win32 API функций из kernel32.dll
        // Атрибут DllImport сообщает CLR, что реализация метода находится
        // во внешней библиотеке. CharSet.Unicode -> используются W-версии
        // функций (корректная работа с русскими строками).
        // SetLastError=true -> сохраняет код ошибки, читаемый через
        // Marshal.GetLastWin32Error().

        /// <summary>
        /// Получает текущий каталог процесса.
        /// </summary>
        /// <param name="nBufferLength">Размер буфера в символах.</param>
        /// <param name="lpBuffer">Буфер для приёма пути.</param>
        /// <returns>Число символов, записанных в буфер (без завершающего нуля), или 0 при ошибке.</returns>
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern uint GetCurrentDirectory(uint nBufferLength, StringBuilder lpBuffer);

        /// <summary>
        /// Создаёт новый каталог. lpSecurityAttributes = IntPtr.Zero -> атрибуты по умолчанию.
        /// </summary>
        /// <param name="lpPathName">Путь к создаваемому каталогу.</param>
        /// <param name="lpSecurityAttributes">Атрибуты безопасности (обычно IntPtr.Zero).</param>
        /// <returns>true при успехе; иначе false (код ошибки — GetLastWin32Error).</returns>
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern bool CreateDirectory(string lpPathName, IntPtr lpSecurityAttributes);

        /// <summary>
        /// Удаляет пустой каталог.
        /// </summary>
        /// <param name="lpPathName">Путь к удаляемому каталогу.</param>
        /// <returns>true при успехе; иначе false.</returns>
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern bool RemoveDirectory(string lpPathName);

        /// <summary>
        /// Создаёт или открывает файл. Возвращает HANDLE или INVALID_HANDLE_VALUE.
        /// </summary>
        /// <param name="lpFileName">Имя файла.</param>
        /// <param name="dwDesiredAccess">Права доступа: GENERIC_READ, GENERIC_WRITE.</param>
        /// <param name="dwShareMode">Режим совместного доступа.</param>
        /// <param name="lpSecurityAttributes">Атрибуты безопасности (обычно IntPtr.Zero).</param>
        /// <param name="dwCreationDisposition">Действие: CREATE_ALWAYS, OPEN_EXISTING и т.д.</param>
        /// <param name="dwFlagsAndAttributes">Атрибуты файла.</param>
        /// <param name="hTemplateFile">Шаблон файла (обычно IntPtr.Zero).</param>
        /// <returns>Дескриптор файла или INVALID_HANDLE_VALUE при ошибке.</returns>
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern IntPtr CreateFile(
            string lpFileName,
            uint dwDesiredAccess,
            uint dwShareMode,
            IntPtr lpSecurityAttributes,
            uint dwCreationDisposition,
            uint dwFlagsAndAttributes,
            IntPtr hTemplateFile);

        /// <summary>
        /// Читает данные из файла.
        /// </summary>
        /// <param name="hFile">Дескриптор файла.</param>
        /// <param name="lpBuffer">Буфер для принятых байт.</param>
        /// <param name="nNumberOfBytesToRead">Сколько байт запрошено.</param>
        /// <param name="lpNumberOfBytesRead">Фактически прочитано байт.</param>
        /// <param name="lpOverlapped">Структура для асинхронного ввода-вывода (обычно IntPtr.Zero).</param>
        /// <returns>true при успехе; иначе false.</returns>
        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool ReadFile(IntPtr hFile, byte[] lpBuffer,
            uint nNumberOfBytesToRead, out uint lpNumberOfBytesRead, IntPtr lpOverlapped);

        /// <summary>
        /// Записывает данные в файл.
        /// </summary>
        /// <param name="hFile">Дескриптор файла.</param>
        /// <param name="lpBuffer">Буфер с записываемыми байтами.</param>
        /// <param name="nNumberOfBytesToWrite">Сколько байт записать.</param>
        /// <param name="lpNumberOfBytesWritten">Фактически записано байт.</param>
        /// <param name="lpOverlapped">Структура для асинхронного ввода-вывода (обычно IntPtr.Zero).</param>
        /// <returns>true при успехе; иначе false.</returns>
        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool WriteFile(IntPtr hFile, byte[] lpBuffer,
            uint nNumberOfBytesToWrite, out uint lpNumberOfBytesWritten, IntPtr lpOverlapped);

        /// <summary>
        /// Перемещает указатель файла. dwMoveMethod: FILE_BEGIN/END/CURRENT.
        /// </summary>
        /// <param name="hFile">Дескриптор файла.</param>
        /// <param name="lDistanceToMove">Смещение (младшие 32 бита).</param>
        /// <param name="lpDistanceToMoveHigh">Старшие 32 бита смещения (обычно IntPtr.Zero).</param>
        /// <param name="dwMoveMethod">Метод перемещения: FILE_BEGIN, FILE_END, FILE_CURRENT.</param>
        /// <returns>Новая позиция указателя или INVALID_SET_FILE_POINTER при ошибке.</returns>
        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern uint SetFilePointer(IntPtr hFile, int lDistanceToMove,
            IntPtr lpDistanceToMoveHigh, uint dwMoveMethod);

        /// <summary>
        /// Закрывает дескриптор (файла, каталога, объекта ядра).
        /// </summary>
        /// <param name="hObject">Дескриптор для закрытия.</param>
        /// <returns>true при успехе; иначе false.</returns>
        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool CloseHandle(IntPtr hObject);

        /// <summary>
        /// Устанавливает атрибуты файла.
        /// </summary>
        /// <param name="lpFileName">Имя файла.</param>
        /// <param name="dwFileAttributes">Битовая маска атрибутов.</param>
        /// <returns>true при успехе; иначе false.</returns>
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern bool SetFileAttributes(string lpFileName, uint dwFileAttributes);

        /// <summary>
        /// Получает атрибуты файла.
        /// </summary>
        /// <param name="lpFileName">Имя файла.</param>
        /// <returns>Битовая маска атрибутов или INVALID_FILE_ATTRIBUTES при ошибке.</returns>
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern uint GetFileAttributes(string lpFileName);

        /// <summary>
        /// Переименовывает или перемещает файл.
        /// </summary>
        /// <param name="lpExistingFileName">Текущее имя файла.</param>
        /// <param name="lpNewFileName">Новое имя файла.</param>
        /// <returns>true при успехе; иначе false.</returns>
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern bool MoveFile(string lpExistingFileName, string lpNewFileName);

        /// <summary>
        /// Копирует файл. bFailIfExists=true -> ошибка, если приёмник существует.
        /// </summary>
        /// <param name="lpExistingFileName">Исходный файл.</param>
        /// <param name="lpNewFileName">Файл-приёмник.</param>
        /// <param name="bFailIfExists">true — не перезаписывать существующий файл.</param>
        /// <returns>true при успехе; иначе false.</returns>
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern bool CopyFile(string lpExistingFileName,
            string lpNewFileName, bool bFailIfExists);

        /// <summary>
        /// Удаляет файл.
        /// </summary>
        /// <param name="lpFileName">Имя удаляемого файла.</param>
        /// <returns>true при успехе; иначе false.</returns>
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern bool DeleteFile(string lpFileName);

        /// <summary>
        /// Устанавливает метку тома. Пустая строка "" удаляет метку.
        /// </summary>
        /// <param name="lpRootPathName">Корневой путь тома (например, "C:\").</param>
        /// <param name="lpVolumeName">Новая метка тома.</param>
        /// <returns>true при успехе; иначе false.</returns>
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern bool SetVolumeLabel(string lpRootPathName, string lpVolumeName);

        /// <summary>
        /// Читает информацию о томе: метку, серийный номер, файловую систему.
        /// </summary>
        /// <param name="lpRootPathName">Корневой путь тома.</param>
        /// <param name="lpVolumeNameBuffer">Буфер для метки тома.</param>
        /// <param name="nVolumeNameSize">Размер буфера метки.</param>
        /// <param name="lpVolumeSerialNumber">Серийный номер тома.</param>
        /// <param name="lpMaximumComponentLength">Макс. длина компонента имени файла.</param>
        /// <param name="lpFileSystemFlags">Флаги файловой системы.</param>
        /// <param name="lpFileSystemNameBuffer">Буфер для имени файловой системы.</param>
        /// <param name="nFileSystemNameSize">Размер буфера имени ФС.</param>
        /// <returns>true при успехе; иначе false.</returns>
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern bool GetVolumeInformation(
            string lpRootPathName,
            StringBuilder lpVolumeNameBuffer, int nVolumeNameSize,
            out uint lpVolumeSerialNumber,
            out uint lpMaximumComponentLength,
            out uint lpFileSystemFlags,
            StringBuilder lpFileSystemNameBuffer, int nFileSystemNameSize);

        /// <summary>
        /// Начинает перечисление файлов в каталоге.
        /// </summary>
        /// <param name="lpFileName">Маска поиска (например, "C:\dir\*").</param>
        /// <param name="lpFindFileData">Структура с данными о найденном файле.</param>
        /// <returns>Дескриптор поиска или INVALID_HANDLE_VALUE при ошибке.</returns>
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern IntPtr FindFirstFile(string lpFileName, out WIN32_FIND_DATA lpFindFileData);

        /// <summary>
        /// Продолжает перечисление файлов.
        /// </summary>
        /// <param name="hFindFile">Дескриптор поиска.</param>
        /// <param name="lpFindFileData">Структура с данными о следующем файле.</param>
        /// <returns>true при успехе; false — файлы закончились или ошибка.</returns>
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern bool FindNextFile(IntPtr hFindFile, out WIN32_FIND_DATA lpFindFileData);

        /// <summary>
        /// Закрывает дескриптор поиска.
        /// </summary>
        /// <param name="hFindFile">Дескриптор поиска.</param>
        /// <returns>true при успехе; иначе false.</returns>
        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool FindClose(IntPtr hFindFile);

        /// <summary>
        /// Устанавливает время создания, последнего доступа и последней записи файла.
        /// </summary>
        /// <param name="hFile">Дескриптор файла.</param>
        /// <param name="lpCreationTime">Новое время создания (FILETIME).</param>
        /// <param name="lpLastAccessTime">Новое время последнего доступа (IntPtr.Zero — не менять).</param>
        /// <param name="lpLastWriteTime">Новое время последней записи (IntPtr.Zero — не менять).</param>
        /// <returns>true при успехе; иначе false.</returns>
        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool SetFileTime(
            IntPtr hFile,
            ref long lpCreationTime,
            IntPtr lpLastAccessTime,
            IntPtr lpLastWriteTime);

        /// <summary>
        /// Структура, возвращаемая FindFirstFile / FindNextFile.
        /// LayoutKind.Sequential — поля идут по порядку, как в C-структуре.
        /// ByValTStr — строка фиксированной длины внутри структуры.
        /// </summary>
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct WIN32_FIND_DATA
        {
            public uint dwFileAttributes;
            public System.Runtime.InteropServices.ComTypes.FILETIME ftCreationTime;
            public System.Runtime.InteropServices.ComTypes.FILETIME ftLastAccessTime;
            public System.Runtime.InteropServices.ComTypes.FILETIME ftLastWriteTime;
            public uint nFileSizeHigh;
            public uint nFileSizeLow;
            public uint dwReserved0;
            public uint dwReserved1;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)] // MAX_PATH
            public string cFileName;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 14)]
            public string cAlternateFileName;
        }

        // Константы
        private const uint GENERIC_READ = 0x80000000;
        private const uint GENERIC_WRITE = 0x40000000;
        private const uint FILE_WRITE_ATTRIBUTES = 0x00000100;
        private const uint FILE_SHARE_READ = 0x00000001;
        private const uint FILE_SHARE_WRITE = 0x00000002;
        private const uint OPEN_EXISTING = 3;
        private const uint CREATE_ALWAYS = 2;
        private const uint OPEN_ALWAYS = 4;
        private const uint FILE_BEGIN = 0;
        private const uint FILE_END = 2;
        private const uint FILE_ATTRIBUTE_NORMAL = 0x80;
        private const uint FILE_ATTRIBUTE_HIDDEN = 0x02;
        private const uint FILE_ATTRIBUTE_READONLY = 0x01;
        private const uint FILE_ATTRIBUTE_DIRECTORY = 0x10;
        private const uint INVALID_FILE_ATTRIBUTES = 0xFFFFFFFF;
        private const uint INVALID_SET_FILE_POINTER = 0xFFFFFFFF;

        private const int ERROR_ALREADY_EXISTS = 183;
        private const int ERROR_NO_MORE_FILES = 18;
        private const int ERROR_HANDLE_EOF = 38;

        // INVALID_HANDLE_VALUE = (HANDLE)-1 — сигнал ошибки CreateFile
        private static readonly IntPtr INVALID_HANDLE_VALUE = new IntPtr(-1);

        public MainForm()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Добавляет строку в лог.
        /// </summary>
        /// <param name="msg">Текст сообщения.</param>
        private void Log(string msg) => _log.AppendText(msg + Environment.NewLine);

        /// <summary>
        /// Форматирует код ошибки Win32 в человекочитаемую строку.
        /// ВАЖНО: вызывающий должен передать код, полученный от
        /// Marshal.GetLastWin32Error() сразу после сбойного вызова.
        /// </summary>
        /// <param name="errorCode">Код ошибки Win32.</param>
        /// <returns>Строка вида "Код N: описание".</returns>
        private static string FormatWin32Error(int errorCode)
        {
            var ex = new Win32Exception(errorCode);
            return $"Код {errorCode}: {ex.Message}";
        }

        /// <summary>
        /// Корректно разбирает атрибуты: "0x03" -> hex, иначе — decimal.
        /// </summary>
        /// <param name="s">Строка с числом (hex или decimal).</param>
        /// <param name="attrs">Результат — битовая маска атрибутов.</param>
        /// <returns>true при успешном разборе; иначе false.</returns>
        private static bool TryParseAttributes(string s, out uint attrs)
        {
            attrs = 0;
            s = (s ?? "").Trim();
            if (s.Length == 0) return false;
            if (s.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
                return uint.TryParse(s.Substring(2), NumberStyles.HexNumber,
                                    CultureInfo.InvariantCulture, out attrs);
            return uint.TryParse(s, NumberStyles.Integer,
                                 CultureInfo.InvariantCulture, out attrs);
        }

        /// <summary>
        /// Перемещает указатель файла с проверкой ошибки.
        /// 0xFFFFFFFF может быть как ошибкой, так и валидной позицией.
        /// Различить можно только через GetLastError (0 = успех).
        /// </summary>
        /// <param name="hFile">Дескриптор файла.</param>
        /// <param name="distance">Смещение.</param>
        /// <param name="method">Метод перемещения (FILE_BEGIN/END/CURRENT).</param>
        /// <param name="opName">Имя операции для лога.</param>
        /// <returns>true при успехе; иначе false.</returns>
        private bool TrySetFilePointer(IntPtr hFile, int distance, uint method, string opName)
        {
            uint res = SetFilePointer(hFile, distance, IntPtr.Zero, method);
            if (res == INVALID_SET_FILE_POINTER)
            {
                int err = Marshal.GetLastWin32Error();
                if (err != 0)
                {
                    Log($"{opName}: SetFilePointer — ошибка — {FormatWin32Error(err)}");
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// Операция: получить текущий каталог.
        /// </summary>
        /// <returns>Путь к текущему каталогу или null при ошибке.</returns>
        private string? OpGetCurrentDirectory()
        {
            var sb = new StringBuilder(260);
            uint len = GetCurrentDirectory((uint)sb.Capacity, sb);
            if (len == 0)
            {
                Log($"GetCurrentDirectory: ошибка — {FormatWin32Error(Marshal.GetLastWin32Error())}");
                return null;
            }
            if (len > sb.Capacity)
            {
                sb = new StringBuilder((int)len);
                len = GetCurrentDirectory((uint)sb.Capacity, sb);
                if (len == 0 || len > sb.Capacity)
                {
                    Log($"GetCurrentDirectory: ошибка — {FormatWin32Error(Marshal.GetLastWin32Error())}");
                    return null;
                }
            }
            Log($"Текущий каталог: {sb}");
            return sb.ToString();
        }

        /// <summary>
        /// Операция: создать каталог.
        /// </summary>
        /// <param name="path">Путь к создаваемому каталогу.</param>
        /// <returns>true при успехе (в т.ч. если уже существует); иначе false.</returns>
        private bool OpCreateDirectory(string path)
        {
            if (string.IsNullOrWhiteSpace(path)) { Log("CreateDirectory: путь не задан"); return false; }
            if (CreateDirectory(path, IntPtr.Zero)) { Log($"Создан: {path}"); return true; }
            int err = Marshal.GetLastWin32Error();
            if (err == ERROR_ALREADY_EXISTS) { Log($"Уже существует: {path}"); return true; }
            Log($"CreateDirectory({path}): ошибка — {FormatWin32Error(err)}");
            return false;
        }

        /// <summary>
        /// Операция: удалить пустой каталог.
        /// </summary>
        /// <param name="path">Путь к удаляемому каталогу.</param>
        /// <returns>true при успехе; иначе false.</returns>
        private bool OpRemoveDirectory(string path)
        {
            if (string.IsNullOrWhiteSpace(path)) { Log("RemoveDirectory: путь не задан"); return false; }
            if (RemoveDirectory(path)) { Log($"Удалён каталог: {path}"); return true; }
            Log($"RemoveDirectory({path}): ошибка — {FormatWin32Error(Marshal.GetLastWin32Error())}");
            return false;
        }

        /// <summary>
        /// Операция: создать файл и записать в него текст.
        /// </summary>
        /// <param name="file">Путь к файлу.</param>
        /// <param name="text">Записываемый текст.</param>
        /// <returns>true при успехе; иначе false.</returns>
        private bool OpCreateFileWrite(string file, string text)
        {
            if (string.IsNullOrWhiteSpace(file)) { Log("CreateFile: файл не задан"); return false; }

            IntPtr hFile = CreateFile(file,
                GENERIC_READ | GENERIC_WRITE,
                FILE_SHARE_READ | FILE_SHARE_WRITE,
                IntPtr.Zero, CREATE_ALWAYS,
                FILE_ATTRIBUTE_NORMAL, IntPtr.Zero);
            if (hFile == INVALID_HANDLE_VALUE)
            {
                Log($"CreateFile({file}): ошибка — {FormatWin32Error(Marshal.GetLastWin32Error())}");
                return false;
            }
            try
            {
                byte[] data = Encoding.Default.GetBytes(text ?? "");
                if (!WriteFile(hFile, data, (uint)data.Length, out uint written, IntPtr.Zero))
                {
                    Log($"WriteFile: ошибка — {FormatWin32Error(Marshal.GetLastWin32Error())}");
                    return false;
                }
                if (written != data.Length)
                    Log($"WriteFile: предупреждение — записано {written} из {data.Length} байт");
                Log($"Записано {written} байт: «{text}»");
                return true;
            }
            finally
            {
                // CloseHandle тоже проверяем
                if (!CloseHandle(hFile))
                    Log($"CloseHandle: ошибка — {FormatWin32Error(Marshal.GetLastWin32Error())}");
            }
        }

        /// <summary>
        /// Операция: прочитать файл целиком.
        /// </summary>
        /// <param name="file">Путь к файлу.</param>
        /// <returns>true при успехе; иначе false.</returns>
        private bool OpReadAll(string file)
        {
            if (string.IsNullOrWhiteSpace(file)) { Log("ReadFile: файл не задан"); return false; }
            IntPtr hFile = CreateFile(file, GENERIC_READ,
                FILE_SHARE_READ, IntPtr.Zero,
                OPEN_EXISTING, FILE_ATTRIBUTE_NORMAL, IntPtr.Zero);
            if (hFile == INVALID_HANDLE_VALUE)
            {
                Log($"CreateFile({file}): ошибка — {FormatWin32Error(Marshal.GetLastWin32Error())}");
                return false;
            }
            try
            {
                byte[] buf = new byte[4096];
                if (!ReadFile(hFile, buf, (uint)buf.Length, out uint read, IntPtr.Zero))
                {
                    int err = Marshal.GetLastWin32Error();
                    if (err == ERROR_HANDLE_EOF) { Log("ReadFile: файл пуст"); return true; }
                    Log($"ReadFile: ошибка — {FormatWin32Error(err)}");
                    return false;
                }
                Log($"Прочитано {read} байт: «{Encoding.Default.GetString(buf, 0, (int)read)}»");
                return true;
            }
            finally
            {
                if (!CloseHandle(hFile))
                    Log($"CloseHandle: ошибка — {FormatWin32Error(Marshal.GetLastWin32Error())}");
            }
        }

        /// <summary>
        /// Операция: прочитать часть файла с заданной позиции.
        /// </summary>
        /// <param name="file">Путь к файлу.</param>
        /// <param name="position">Начальная позиция.</param>
        /// <param name="count">Количество байт для чтения.</param>
        /// <returns>true при успехе; иначе false.</returns>
        private bool OpReadPart(string file, int position, int count)
        {
            if (string.IsNullOrWhiteSpace(file)) { Log("ReadFile: файл не задан"); return false; }
            if (position < 0) { Log("ReadFile: позиция < 0"); return false; }
            if (count <= 0) { Log("ReadFile: кол-во байт <= 0"); return false; }

            IntPtr hFile = CreateFile(file, GENERIC_READ,
                FILE_SHARE_READ, IntPtr.Zero,
                OPEN_EXISTING, FILE_ATTRIBUTE_NORMAL, IntPtr.Zero);
            if (hFile == INVALID_HANDLE_VALUE)
            {
                Log($"CreateFile({file}): ошибка — {FormatWin32Error(Marshal.GetLastWin32Error())}");
                return false;
            }
            try
            {
                if (!TrySetFilePointer(hFile, position, FILE_BEGIN, "ReadPart")) return false;

                byte[] buf = new byte[count];
                if (!ReadFile(hFile, buf, (uint)buf.Length, out uint read, IntPtr.Zero))
                {
                    int err = Marshal.GetLastWin32Error();
                    if (err == ERROR_HANDLE_EOF) { Log("ReadFile: позиция за пределами файла"); return false; }
                    Log($"ReadFile: ошибка — {FormatWin32Error(err)}");
                    return false;
                }
                Log($"Прочитано {read} байт с позиции {position}: «{Encoding.Default.GetString(buf, 0, (int)read)}»");
                return true;
            }
            finally
            {
                if (!CloseHandle(hFile))
                    Log($"CloseHandle: ошибка — {FormatWin32Error(Marshal.GetLastWin32Error())}");
            }
        }

        /// <summary>
        /// Операция: дописать текст в конец файла.
        /// </summary>
        /// <param name="file">Путь к файлу.</param>
        /// <param name="text">Дописываемый текст.</param>
        /// <returns>true при успехе; иначе false.</returns>
        private bool OpAppend(string file, string text)
        {
            if (string.IsNullOrWhiteSpace(file)) { Log("Append: файл не задан"); return false; }
            IntPtr hFile = CreateFile(file, GENERIC_READ | GENERIC_WRITE,
                FILE_SHARE_READ, IntPtr.Zero,
                OPEN_EXISTING, FILE_ATTRIBUTE_NORMAL, IntPtr.Zero);
            if (hFile == INVALID_HANDLE_VALUE)
            {
                Log($"CreateFile({file}): ошибка — {FormatWin32Error(Marshal.GetLastWin32Error())}");
                return false;
            }
            try
            {
                if (!TrySetFilePointer(hFile, 0, FILE_END, "Append")) return false;

                byte[] data = Encoding.Default.GetBytes(text ?? "");
                if (!WriteFile(hFile, data, (uint)data.Length, out uint written, IntPtr.Zero))
                {
                    Log($"WriteFile: ошибка — {FormatWin32Error(Marshal.GetLastWin32Error())}");
                    return false;
                }
                Log($"Дописано {written} байт в {file}");
                return true;
            }
            finally
            {
                if (!CloseHandle(hFile))
                    Log($"CloseHandle: ошибка — {FormatWin32Error(Marshal.GetLastWin32Error())}");
            }
        }

        /// <summary>
        /// Операция: установить атрибуты файла.
        /// </summary>
        /// <param name="file">Путь к файлу.</param>
        /// <param name="attrs">Битовая маска атрибутов.</param>
        /// <returns>true при успехе; иначе false.</returns>
        private bool OpSetAttributes(string file, uint attrs)
        {
            if (string.IsNullOrWhiteSpace(file)) { Log("SetFileAttributes: файл не задан"); return false; }
            if (SetFileAttributes(file, attrs))
            {
                Log($"SetFileAttributes({file}, 0x{attrs:X}) — OK");
                return true;
            }
            Log($"SetFileAttributes({file}): ошибка — {FormatWin32Error(Marshal.GetLastWin32Error())}");
            return false;
        }

        /// <summary>
        /// Операция: получить атрибуты файла.
        /// </summary>
        /// <param name="file">Путь к файлу.</param>
        /// <returns>true при успехе; иначе false.</returns>
        private bool OpGetAttributes(string file)
        {
            if (string.IsNullOrWhiteSpace(file)) { Log("GetFileAttributes: файл не задан"); return false; }
            uint attrs = GetFileAttributes(file);
            if (attrs == INVALID_FILE_ATTRIBUTES)
            {
                Log($"GetFileAttributes({file}): ошибка — {FormatWin32Error(Marshal.GetLastWin32Error())}");
                return false;
            }
            Log($"Атрибуты {file}: 0x{attrs:X} ({DescribeAttributes(attrs)})");
            return true;
        }

        /// <summary>
        /// Операция: установить время создания файла.
        /// </summary>
        /// <param name="file">Путь к файлу.</param>
        /// <param name="newTime">Новое время создания.</param>
        /// <returns>true при успехе; иначе false.</returns>
        private bool OpSetFileTime(string file, DateTime newTime)
        {
            if (string.IsNullOrWhiteSpace(file)) { Log("SetFileTime: файл не задан"); return false; }

            IntPtr hFile = CreateFile(file, FILE_WRITE_ATTRIBUTES,
                FILE_SHARE_READ, IntPtr.Zero,
                OPEN_EXISTING, FILE_ATTRIBUTE_NORMAL, IntPtr.Zero);
            if (hFile == INVALID_HANDLE_VALUE)
            {
                Log($"CreateFile({file}, FILE_WRITE_ATTRIBUTES): ошибка — {FormatWin32Error(Marshal.GetLastWin32Error())}");
                return false;
            }
            try
            {
                long ft = newTime.ToFileTime();
                if (!SetFileTime(hFile, ref ft, IntPtr.Zero, IntPtr.Zero))
                {
                    Log($"SetFileTime: ошибка — {FormatWin32Error(Marshal.GetLastWin32Error())}");
                    return false;
                }
                Log($"Время создания {file} изменено на {newTime}");
                return true;
            }
            finally
            {
                if (!CloseHandle(hFile))
                    Log($"CloseHandle: ошибка — {FormatWin32Error(Marshal.GetLastWin32Error())}");
            }
        }

        /// <summary>
        /// Операция: переименовать файл.
        /// </summary>
        /// <param name="src">Исходный путь.</param>
        /// <param name="dst">Новый путь.</param>
        /// <returns>true при успехе; иначе false.</returns>
        private bool OpRename(string src, string dst)
        {
            if (string.IsNullOrWhiteSpace(src) || string.IsNullOrWhiteSpace(dst))
            { Log("MoveFile(rename): src/dst не заданы"); return false; }
            if (MoveFile(src, dst)) { Log($"Переименован: {src} -> {dst}"); return true; }
            Log($"MoveFile({src} -> {dst}): ошибка — {FormatWin32Error(Marshal.GetLastWin32Error())}");
            return false;
        }

        /// <summary>
        /// Операция: переместить файл.
        /// </summary>
        /// <param name="src">Исходный путь.</param>
        /// <param name="dst">Путь назначения.</param>
        /// <returns>true при успехе; иначе false.</returns>
        private bool OpMove(string src, string dst)
        {
            if (string.IsNullOrWhiteSpace(src) || string.IsNullOrWhiteSpace(dst))
            { Log("MoveFile: src/dst не заданы"); return false; }
            if (MoveFile(src, dst)) { Log($"Перемещён: {src} -> {dst}"); return true; }
            Log($"MoveFile({src} -> {dst}): ошибка — {FormatWin32Error(Marshal.GetLastWin32Error())}");
            return false;
        }

        /// <summary>
        /// Операция: копировать файл.
        /// </summary>
        /// <param name="src">Исходный файл.</param>
        /// <param name="dst">Файл-приёмник.</param>
        /// <param name="failIfExists">true — не перезаписывать существующий файл.</param>
        /// <returns>true при успехе; иначе false.</returns>
        private bool OpCopy(string src, string dst, bool failIfExists)
        {
            if (string.IsNullOrWhiteSpace(src) || string.IsNullOrWhiteSpace(dst))
            { Log("CopyFile: src/dst не заданы"); return false; }
            if (CopyFile(src, dst, failIfExists)) { Log($"Скопирован: {src} -> {dst}"); return true; }
            Log($"CopyFile({src} -> {dst}): ошибка — {FormatWin32Error(Marshal.GetLastWin32Error())}");
            return false;
        }

        /// <summary>
        /// Операция: удалить файл.
        /// </summary>
        /// <param name="file">Путь к файлу.</param>
        /// <returns>true при успехе; иначе false.</returns>
        private bool OpDeleteFile(string file)
        {
            if (string.IsNullOrWhiteSpace(file)) { Log("DeleteFile: файл не задан"); return false; }
            if (DeleteFile(file)) { Log($"Удалён файл: {file}"); return true; }
            Log($"DeleteFile({file}): ошибка — {FormatWin32Error(Marshal.GetLastWin32Error())}");
            return false;
        }

        /// <summary>
        /// Операция: получить список файлов в каталоге.
        /// </summary>
        /// <param name="dir">Путь к каталогу.</param>
        /// <returns>Строка со списком имён файлов через "; ".</returns>
        private string OpListDirectory(string dir)
        {
            if (string.IsNullOrWhiteSpace(dir)) { Log("ListDirectory: каталог не задан"); return "(не задан)"; }

            IntPtr hFind = FindFirstFile(dir + @"\*", out WIN32_FIND_DATA fd);
            if (hFind == INVALID_HANDLE_VALUE)
            {
                Log($"FindFirstFile({dir}): ошибка — {FormatWin32Error(Marshal.GetLastWin32Error())}");
                return "(ошибка)";
            }
            var result = new StringBuilder();
            try
            {
                do
                {
                    if (fd.cFileName == "." || fd.cFileName == "..") continue;
                    if (result.Length > 0) result.Append("; ");
                    result.Append(fd.cFileName);
                }
                while (FindNextFile(hFind, out fd));

                // FindNextFile == false — нормальное завершение, если код 18
                int lastErr = Marshal.GetLastWin32Error();
                if (lastErr != ERROR_NO_MORE_FILES)
                    Log($"FindNextFile: ошибка — {FormatWin32Error(lastErr)}");
            }
            finally
            {
                if (!FindClose(hFind))
                    Log($"FindClose: ошибка — {FormatWin32Error(Marshal.GetLastWin32Error())}");
            }
            string s = result.Length > 0 ? result.ToString() : "(пусто)";
            Log($"Содержимое {dir}: {s}");
            return s;
        }

        /// <summary>
        /// Операция: установить метку тома.
        /// </summary>
        /// <param name="root">Корневой путь тома.</param>
        /// <param name="label">Новая метка.</param>
        /// <returns>true при успехе; иначе false.</returns>
        private bool OpSetVolumeLabel(string root, string label)
        {
            if (string.IsNullOrWhiteSpace(root)) { Log("SetVolumeLabel: том не задан"); return false; }
            if (SetVolumeLabel(root, label ?? "")) { Log($"Метка тома {root} = «{label}»"); return true; }
            Log($"SetVolumeLabel({root}): ошибка — {FormatWin32Error(Marshal.GetLastWin32Error())}");
            return false;
        }

        /// <summary>
        /// Операция: получить информацию о томе.
        /// </summary>
        /// <param name="root">Корневой путь тома.</param>
        /// <returns>true при успехе; иначе false.</returns>
        private bool OpGetVolumeInfo(string root)
        {
            if (string.IsNullOrWhiteSpace(root)) { Log("GetVolumeInformation: том не задан"); return false; }
            var volName = new StringBuilder(261);
            var fsName = new StringBuilder(261);
            if (!GetVolumeInformation(root, volName, volName.Capacity,
                    out uint serial, out uint maxCompLen, out uint fsFlags,
                    fsName, fsName.Capacity))
            {
                Log($"GetVolumeInformation({root}): ошибка — {FormatWin32Error(Marshal.GetLastWin32Error())}");
                return false;
            }
            Log($"Метка тома:        «{volName}»");
            Log($"Файловая система:  {fsName}");
            Log($"Серийный номер:    0x{serial:X8}");
            Log($"Макс. длина имени: {maxCompLen}");
            Log($"Флаги ФС:          0x{fsFlags:X}");
            return true;
        }

        /// <summary>
        /// Рекурсивно удаляет каталог со всем содержимым (только для очистки перед RunAll).
        /// </summary>
        /// <param name="dir">Путь к удаляемому каталогу.</param>
        private void DeleteDirectoryRecursive(string dir)
        {
            IntPtr hFind = FindFirstFile(dir + @"\*", out WIN32_FIND_DATA fd);
            if (hFind != INVALID_HANDLE_VALUE)
            {
                try
                {
                    do
                    {
                        if (fd.cFileName == "." || fd.cFileName == "..") continue;
                        string path = dir + "\\" + fd.cFileName;
                        if ((fd.dwFileAttributes & FILE_ATTRIBUTE_DIRECTORY) != 0)
                            DeleteDirectoryRecursive(path);
                        else
                        {
                            SetFileAttributes(path, FILE_ATTRIBUTE_NORMAL);
                            DeleteFile(path);
                        }
                    }
                    while (FindNextFile(hFind, out fd));
                }
                finally { FindClose(hFind); }
            }
            RemoveDirectory(dir);
        }

        /// <summary>
        /// Формирует текстовое описание атрибутов файла.
        /// </summary>
        /// <param name="attrs">Битовая маска атрибутов.</param>
        /// <returns>Строка с перечислением атрибутов (READONLY, HIDDEN, DIRECTORY или NORMAL).</returns>
        private static string DescribeAttributes(uint attrs)
        {
            if (attrs == INVALID_FILE_ATTRIBUTES) return "ошибка";
            var list = new System.Collections.Generic.List<string>();
            if ((attrs & FILE_ATTRIBUTE_READONLY) != 0) list.Add("READONLY");
            if ((attrs & FILE_ATTRIBUTE_HIDDEN) != 0) list.Add("HIDDEN");
            if ((attrs & FILE_ATTRIBUTE_DIRECTORY) != 0) list.Add("DIRECTORY");
            if (list.Count == 0) list.Add("NORMAL");
            return string.Join(" | ", list);
        }

        // Обработчики событий

        /// <summary>
        /// Обработчик кнопки "Получить текущий каталог".
        /// </summary>
        private void _btnGetCurrentDir_Click(object sender, EventArgs e)
        {
            string? dir = OpGetCurrentDirectory();
            if (dir != null) _txtPath.Text = dir;
        }

        /// <summary>
        /// Обработчик кнопки "Создать каталог".
        /// </summary>
        private void _btnCreateDir_Click(object sender, EventArgs e)
            => OpCreateDirectory(_txtPath.Text.Trim());

        /// <summary>
        /// Обработчик кнопки "Удалить каталог".
        /// </summary>
        private void _btnRemoveDir_Click(object sender, EventArgs e)
            => OpRemoveDirectory(_txtPath.Text.Trim());

        /// <summary>
        /// Обработчик кнопки "Список файлов в каталоге".
        /// </summary>
        private void _btnListDir_Click(object sender, EventArgs e)
            => OpListDirectory(_txtPath.Text.Trim());

        /// <summary>
        /// Обработчик кнопки "Удалить файл".
        /// </summary>
        private void _btnDeleteFile_Click(object sender, EventArgs e)
            => OpDeleteFile(_txtFile.Text.Trim());

        /// <summary>
        /// Обработчик кнопки "Создать файл и записать".
        /// </summary>
        private void _btnCreateFileWrite_Click(object sender, EventArgs e)
            => OpCreateFileWrite(_txtFile.Text.Trim(), _txtText.Text);

        /// <summary>
        /// Обработчик кнопки "Прочитать файл целиком".
        /// </summary>
        private void _btnReadAll_Click(object sender, EventArgs e)
            => OpReadAll(_txtFile.Text.Trim());

        /// <summary>
        /// Обработчик кнопки "Прочитать часть файла".
        /// </summary>
        private void _btnReadPart_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(_txtPosition.Text.Trim(), out int pos))
            { Log("Позиция: не число"); return; }
            if (!int.TryParse(_txtCount.Text.Trim(), out int cnt))
            { Log("Кол-во байт: не число"); return; }
            OpReadPart(_txtFile.Text.Trim(), pos, cnt);
        }

        /// <summary>
        /// Обработчик кнопки "Дописать в файл".
        /// </summary>
        private void _btnAppend_Click(object sender, EventArgs e)
            => OpAppend(_txtFile.Text.Trim(), _txtText.Text);

        /// <summary>
        /// Обработчик кнопки "Установить атрибуты".
        /// </summary>
        private void _btnSetAttributes_Click(object sender, EventArgs e)
        {
            if (!TryParseAttributes(_txtAttributes.Text, out uint attrs))
            { Log("Атрибуты: не удалось разобрать значение"); return; }
            OpSetAttributes(_txtFile.Text.Trim(), attrs);
        }

        /// <summary>
        /// Обработчик кнопки "Получить атрибуты".
        /// </summary>
        private void _btnGetAttributes_Click(object sender, EventArgs e)
            => OpGetAttributes(_txtFile.Text.Trim());

        /// <summary>
        /// Обработчик кнопки "Установить время создания".
        /// </summary>
        private void _btnSetFileTime_Click(object sender, EventArgs e)
        {
            if (!DateTime.TryParse(_txtNewTime.Text.Trim(),
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dt))
            { Log("Новая дата: не удалось разобрать"); return; }
            OpSetFileTime(_txtFile.Text.Trim(), dt);
        }

        /// <summary>
        /// Обработчик кнопки "Переименовать файл".
        /// </summary>
        private void _btnRename_Click(object sender, EventArgs e)
            => OpRename(_txtFile.Text.Trim(), _txtDest.Text.Trim());

        /// <summary>
        /// Обработчик кнопки "Переместить файл".
        /// </summary>
        private void _btnMove_Click(object sender, EventArgs e)
            => OpMove(_txtFile.Text.Trim(), _txtDest.Text.Trim());

        /// <summary>
        /// Обработчик кнопки "Копировать файл".
        /// </summary>
        private void _btnCopy_Click(object sender, EventArgs e)
            => OpCopy(_txtFile.Text.Trim(), _txtDest.Text.Trim(), false);

        /// <summary>
        /// Обработчик кнопки "Установить метку тома".
        /// </summary>
        private void _btnSetVolLabel_Click(object sender, EventArgs e)
            => OpSetVolumeLabel(_txtVolume.Text.Trim(), _txtLabel.Text);

        /// <summary>
        /// Обработчик кнопки "Получить информацию о томе".
        /// </summary>
        private void _btnGetVolInfo_Click(object sender, EventArgs e)
            => OpGetVolumeInfo(_txtVolume.Text.Trim());

        /// <summary>
        /// Обработчик кнопки "Выполнить всё" — последовательный сценарий
        /// демонстрации всех файловых операций.
        /// </summary>
        private void _btnRun_Click(object sender, EventArgs e)
        {
            _log.Clear();

            // Базовая директория
            string? baseDir = OpGetCurrentDirectory();
            if (baseDir == null) return;

            string s1 = baseDir + @"\S1";
            string s2 = baseDir + @"\S2";
            string s3 = s2 + @"\S3";
            string s4 = s2 + @"\S4";
            string s5 = s1 + @"\S5";
            string s6 = s5 + @"\S6";
            string file1 = s1 + @"\file1.txt";
            string file2 = s1 + @"\file2.txt";
            string file2_s2 = s2 + @"\file2.txt";
            string file2_s3 = s3 + @"\file2.txt";

            // Предварительная очистка
            DeleteDirectoryRecursive(s1);
            DeleteDirectoryRecursive(s2);

            Log("1. Создание каталогов");
            foreach (var d in new[] { s1, s2, s3, s4, s5, s6 })
            {
                _txtPath.Text = d;
                OpCreateDirectory(d);
            }

            Log("\r\n2. Создание файла и запись");
            _txtFile.Text = file1;
            _txtText.Text = "Текстовая строка";
            OpCreateFileWrite(file1, _txtText.Text);

            Log("\r\n3. Чтение файла целиком");
            _txtFile.Text = file1;
            OpReadAll(file1);

            Log("\r\n4. Чтение 8 байт с позиции 5");
            _txtFile.Text = file1;
            _txtPosition.Text = "5";
            _txtCount.Text = "8";
            OpReadPart(file1, 5, 8);

            Log("\r\n5. Дописывание строки");
            _txtFile.Text = file1;
            _txtText.Text = "\r\nДополнительная строка";
            OpAppend(file1, _txtText.Text);
            OpReadAll(file1);

            Log("\r\n6. Установка атрибутов HIDDEN|READONLY");
            _txtFile.Text = file1;
            _txtAttributes.Text = "0x03";
            OpSetAttributes(file1, FILE_ATTRIBUTE_HIDDEN | FILE_ATTRIBUTE_READONLY);
            OpGetAttributes(file1);
            // Попытка удаления должна провалиться (READONLY)
            OpDeleteFile(file1);

            Log("\r\n7. Снятие атрибута HIDDEN");
            _txtAttributes.Text = "0x01";
            OpSetAttributes(file1, FILE_ATTRIBUTE_READONLY);
            OpGetAttributes(file1);

            Log("\r\nУстановка даты создания");
            _txtNewTime.Text = "2012-12-21";
            OpSetFileTime(file1, new DateTime(2012, 12, 21));

            Log("\r\n8. Снятие READONLY (NORMAL)");
            _txtAttributes.Text = "0x80";
            OpSetAttributes(file1, FILE_ATTRIBUTE_NORMAL);

            Log("\r\n8. Переименование file1.txt -> file2.txt");
            _txtFile.Text = file1;
            _txtDest.Text = file2;
            OpRename(file1, file2);

            Log("\r\n9. Перемещение file2.txt -> S2, копирование в S3");
            _txtFile.Text = file2;
            _txtDest.Text = file2_s2;
            OpMove(file2, file2_s2);

            _txtFile.Text = file2_s2;
            _txtDest.Text = file2_s3;
            OpCopy(file2_s2, file2_s3, false);

            Log("\r\nСписок файлов в S1, S2, S3");
            _txtPath.Text = s1; OpListDirectory(s1);
            _txtPath.Text = s2; OpListDirectory(s2);
            _txtPath.Text = s3; OpListDirectory(s3);

            Log("\r\n10. Установка метки тома C:");
            _txtVolume.Text = "C:\\";
            _txtLabel.Text = "LABEL";
            OpSetVolumeLabel("C:\\", "LABEL");

            Log("\r\n11. Чтение информации о томе C:");
            OpGetVolumeInfo("C:\\");

            Log("\r\nГотово");
        }
    }
}