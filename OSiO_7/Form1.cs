using System.Runtime.InteropServices;
using System.Text;

namespace OSiO_7
{
    public partial class Form1 : Form
    {
        //Проекция файлов для обмена данными
        private const string MappingName = "MMFSharedData";
        private const int MapFileSize = 256;

        private static HandleRef hMapping = new HandleRef(null, IntPtr.Zero); //Описатель объекта "проецируемый файл"

        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        private static extern IntPtr CreateFileMapping(
            IntPtr hFile,
            IntPtr lpFileMappingAttributes,
            int flProtect,
            uint dwMaximumSizeHigh,
            uint dwMaximumSizeLow,
            string lpName);

        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        private static extern IntPtr OpenFileMapping(
            int dwDesiredAccess,
            bool bInheritHandle,
            string lpName);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr MapViewOfFile(
            IntPtr hFileMappingObject,
            int dwDesiredAccess,
            uint dwFileOffsetHigh,
            uint dwFileOffsetLow,
            uint dwNumberOfBytesToMap);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool UnmapViewOfFile(IntPtr lpBaseAddress);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool CloseHandle(IntPtr hObject);

        private const int PAGE_READWRITE = 0x04;
        private const int FILE_MAP_ALL_ACCESS = 0xF001F;
        private const int ERROR_ALREADY_EXISTS = 183;

        public Form1()
        {
            InitializeComponent();
        }

        //Процедура создания проецируемого файла
        private void buttonCreate_Click(object sender, EventArgs e)
        {
            hMapping = new HandleRef(null, CreateFileMapping(new IntPtr(-1), IntPtr.Zero,
                PAGE_READWRITE, 0, MapFileSize, MappingName));
            // Проверка наличия объекта с выбранным именем: код ошибки читается
            // методом GetLastWin32Error (SetLastError = true в объявлении
            // CreateFileMapping сохраняет его для этого метода)
            bool llInit = Marshal.GetLastWin32Error() != ERROR_ALREADY_EXISTS;
            if (hMapping.Handle == IntPtr.Zero)
            {
                MessageBox.Show("Не удалось создать проецируемый файл", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                Application.Exit();
                return;
            }
            //Проецирование файла на адресное пространство
            IntPtr pMapData = MapViewOfFile(hMapping.Handle, FILE_MAP_ALL_ACCESS, 0, 0, 0);
            //Проверка на успешное проецирование
            if (pMapData == IntPtr.Zero)
            {
                CloseHandle(hMapping.Handle);
                MessageBox.Show("Не удалось выполнить проецирование на память", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                Application.Exit();
                return;
            }
            //Размещение содержимого TextBox в проецируемый файл
            if (llInit)
            {
                byte[] bytes = Encoding.Unicode.GetBytes(textBoxData.Text + '\0');
                Marshal.Copy(bytes, 0, pMapData, bytes.Length);
                UnmapViewOfFile(pMapData);
                //Пользователь не может создать еще один файл
                buttonCreate.Enabled = false;
                buttonClose.Enabled = true;
            }
            else
            {
                UnmapViewOfFile(pMapData);
                CloseHandle(hMapping.Handle);
                hMapping = new HandleRef(null, IntPtr.Zero);
                MessageBox.Show("Проекция уже существует", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //Процедура закрытия объекта "Проецируемый файл"
        private void buttonClose_Click(object sender, EventArgs e)
        {
            if (hMapping.Handle != IntPtr.Zero)
            {
                CloseHandle(hMapping.Handle);
                hMapping = new HandleRef(null, IntPtr.Zero);
            }
            buttonClose.Enabled = false;
            buttonCreate.Enabled = true;
        }

        //Процедура открытия проецируемого файла
        private void buttonOpen_Click(object sender, EventArgs e)
        {
            IntPtr opMapping = OpenFileMapping(FILE_MAP_ALL_ACCESS, false, MappingName);
            if (opMapping == IntPtr.Zero)
            {
                MessageBox.Show("Не удалось открыть проекцию", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                Application.Exit();
                return;
            }
            //Проецирование на адресное пространство процесса
            IntPtr pMapData = MapViewOfFile(opMapping, FILE_MAP_ALL_ACCESS, 0, 0, 0);
            //Проверка на успешное проецирование
            if (pMapData == IntPtr.Zero)
            {
                CloseHandle(opMapping);
                MessageBox.Show("Не удалось выполнить проецирование", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                Application.Exit();
                return;
            }
            //Помещаем содержимое файла в поле TextBox
            textBoxData.Text = Marshal.PtrToStringUni(pMapData) ?? "";
            UnmapViewOfFile(pMapData);
            CloseHandle(opMapping);
        }

        //Процедура выхода из программы
        private void buttonExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        //Подчистка при закрытии приложения: закрываем проекцию, если она ещё открыта
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (hMapping.Handle != IntPtr.Zero)
            {
                CloseHandle(hMapping.Handle);
                hMapping = new HandleRef(null, IntPtr.Zero);
            }
        }
    }
}
