using System.Runtime.InteropServices;
using System.Text;

namespace Clipboard
{
    public partial class MainForm : Form
    {
        // Массив предопределённых имён форматов
        // Точно как в методичке
        // Индекс 1..17 соответствует стандартным ID форматов CF_*.
        private static readonly string?[] PredefinedClipboardNames =
        {
            null,                    // индекс 0 — не используется
            "CF_TEXT",               // 1
            "CF_BITMAP",             // 2
            "CF_METAFILEPICT",       // 3
            "CF_SYLK",               // 4
            "CF_DIF",                // 5
            "CF_TIFF",               // 6
            "CF_OEMTEXT",            // 7
            "CF_DIB",                // 8
            "CF_PALETTE",            // 9
            "CF_PENDATA",            // 10
            "CF_RIFF",               // 11
            "CF_WAVE",               // 12
            "CF_UNICODETEXT",        // 13
            "CF_ENHMETAFILE",        // 14
            "CF_HDROP",              // 15
            "CF_LOCALE",             // 16
            "CF_MAX"                 // 17
        };

        // P/INVOKE — user32.dll
        // Открыть буфер обмена. hWndNewOwner = IntPtr.Zero,
        // как в Delphi-примере (OpenClipboard(0)).
        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool OpenClipboard(IntPtr hWndNewOwner);

        // Закрыть буфер — обязательно после OpenClipboard.
        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool CloseClipboard();

        // Количество форматов у текущего владельца буфера.
        [DllImport("user32.dll", SetLastError = true)]
        private static extern int CountClipboardFormats();

        // Перечислить форматы:
        //   EnumClipboardFormats(0)  -> первый формат
        //   EnumClipboardFormats(id) -> следующий
        //   возвращает 0 в конце перечисления.
        [DllImport("user32.dll", SetLastError = true)]
        private static extern uint EnumClipboardFormats(uint format);

        // Получить имя зарегистрированного формата.
        // Для предопределённых форматов вернёт 0.
        [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        private static extern int GetClipboardFormatName(
            uint format, StringBuilder lpszFormatName, int cchMaxCount);

        public MainForm()
        {
            InitializeComponent();
        }

        // Главная процедура
        //   1) Очистить список
        //   2) Показать количество форматов
        //   3) Открыть буфер
        //   4) Перебрать форматы в цикле
        //   5) Для каждого: попытаться получить имя,
        //      если имя пустое — взять из предопределённого массива
        //   6) Закрыть буфер
        private void UpdateClipboardFormats()
        {
            // 1) Очищаем список
            _listFormats.Items.Clear();

            // 2) Количество форматов у текущего владельца
            int total = CountClipboardFormats();
            _lblCount.Text = "Всего форматов доступно: " + total;

            // Если буфер пуст — дальше нет смысла
            if (total == 0)
            {
                _listFormats.Items.Add("(буфер обмена пуст)");
                return;
            }

            // 3) Открываем буфер (0 = нет окна-владельца)
            if (!OpenClipboard(IntPtr.Zero))
            {
                _lblCount.Text = $"OpenClipboard: ошибка {Marshal.GetLastWin32Error()}";
                return;
            }

            try
            {
                // Буфер для имени формата — 256 символов
                var nameBuffer = new StringBuilder(256);

                // 4) Начинаем перечисление: 0 -> первый формат
                uint formatId = EnumClipboardFormats(0);

                // 5) Цикл, пока формат не равен 0
                while (formatId != 0)
                {
                    // Пытаемся получить зарегистрированное имя
                    int len = GetClipboardFormatName(formatId, nameBuffer, nameBuffer.Capacity);

                    if (len == 0)
                    {
                        // Предопределённый формат — берём имя из массива
                        string? predefined =
                            (formatId < PredefinedClipboardNames.Length
                                && PredefinedClipboardNames[formatId] != null)
                                ? PredefinedClipboardNames[formatId]
                                : "CF_UNKNOWN";

                        _listFormats.Items.Add(
                            $"{predefined} (Предопределенный) [{formatId}]");
                    }
                    else
                    {
                        // Зарегистрированный формат — выводим его имя
                        _listFormats.Items.Add($"{nameBuffer} [{formatId}]");
                    }

                    // Получаем ID следующего формата
                    formatId = EnumClipboardFormats(formatId);
                }
            }
            finally
            {
                // 6) Обязательно закрываем буфер
                CloseClipboard();
            }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            UpdateClipboardFormats();
        }

        private void _btnRefresh_Click(object sender, EventArgs e)
        {
            UpdateClipboardFormats();
        }
    }
}
