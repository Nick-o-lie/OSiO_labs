using System.Diagnostics;
using System.Runtime.InteropServices;

namespace _1
{
    public partial class Form1 : Form
    {
        // 1. Определение делегата, соответствующего сигнатуре LPTHREAD_START_ROUTINE
        public delegate uint ThreadProc(IntPtr lpParameter);

        // 2. Импорт функции CreateThread из kernel32.dll
        [LibraryImport("kernel32.dll", SetLastError = true)]
        public static partial IntPtr CreateThread(
            IntPtr lpThreadAttributes,
            uint dwStackSize,
            ThreadProc lpStartAddress,
            IntPtr lpParameter,
            uint dwCreationFlags,
            out uint lpThreadId
        );

        // 3. Импорт функции CloseHandle для освобождения ресурсов дескриптора
        [LibraryImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static partial bool CloseHandle(IntPtr hObject);

        [LibraryImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static partial bool GetExitCodeThread(IntPtr hThread, out uint lpExitCode);
        const uint STILL_ACTIVE = 259;

        [LibraryImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static partial bool SetThreadPriority(IntPtr hThread, int nPriority);

        // Храним ссылку на делегат на уровне класса, чтобы сборщик мусора (GC) не удалил его во время работы потока
        private readonly ThreadProc workerDelegate1, workerDelegate2;

        bool stopThreads = false;
        int count1 = 0;
        int count2 = 0;
        readonly Random random = new();
        readonly System.Windows.Forms.Timer timer;
        IntPtr thread1, thread2;
        public Form1()
        {
            workerDelegate1 = new ThreadProc(thread1Work);
            workerDelegate2 = new ThreadProc(thread2Work);
            timer = new System.Windows.Forms.Timer
            {
                Interval = 1000
            };
            timer.Tick += onTimer;
            timer.Start();
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            thread1 = CreateThread(
                 IntPtr.Zero,      // Атрибуты безопасности по умолчанию
                0,                 // Размер стека по умолчанию (1 МБ)
                workerDelegate1,   // Указатель на функцию потока
                IntPtr.Zero,       // Аргумент, передаваемый в поток (в данном примере не используем)
                0,                 // Флаги создания (0 = запустить немедленно)
                out _              // Переменная для получения ID потока
            );
            ((Button)sender).Enabled = false;
        }
        private void button2_Click(object sender, EventArgs e)
        {
            thread2 = CreateThread(
                IntPtr.Zero,       // Атрибуты безопасности по умолчанию
                0,                 // Размер стека по умолчанию (1 МБ)
                workerDelegate2,   // Указатель на функцию потока
                IntPtr.Zero,       // Аргумент, передаваемый в поток (в данном примере не используем)
                0,                 // Флаги создания (0 = запустить немедленно)
                out _              // Переменная для получения ID потока
            );
            ((Button)sender).Enabled = false;
        }

        private uint thread1Work(IntPtr lpParameter)
        {
            while (!stopThreads)
            {
                int total = 0;
                for (int i = 0; i < 10; i++)
                {
                    total += random.Next();
                }
#pragma warning disable IDE0059 // Ненужное присваивание значения
                int average = total / 10;
#pragma warning restore IDE0059 // Ненужное присваивание значения
                count1++;
            }
            return 0;
        }

        private uint thread2Work(IntPtr lpParameter)
        {
            while (!stopThreads)
            {
                int total = 0;
                for (int i = 0; i < 10; i++)
                {
                    total += random.Next();
                }
#pragma warning disable IDE0059 // Ненужное присваивание значения
                int average = total / 10;
#pragma warning restore IDE0059 // Ненужное присваивание значения
                count2++;
            }
            return 0;
        }

        private static bool IsThreadAlive(IntPtr thread)
        {
            return GetExitCodeThread(thread, out uint exitCode)
                && exitCode == STILL_ACTIVE;
        }

        private void onTimer(object? sender, EventArgs e)
        {
            if (IsThreadAlive(thread1) || IsThreadAlive(thread2))
            {
                textBox1.Text = count1.ToString();
                count1 = 0;
                textBox2.Text = count2.ToString();
                count2 = 0;
            }
        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            int value = ((TrackBar)sender).Value;
            SetThreadPriority(thread1, value);
        }

        private void trackBar2_Scroll(object sender, EventArgs e)
        {
            int value = ((TrackBar)sender).Value;
            SetThreadPriority(thread2, value);
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            stopThreads = true;
            while (IsThreadAlive(thread1) || IsThreadAlive(thread2))
            {
                Thread.Sleep(100);
            }
            CloseHandle(thread1);
            CloseHandle(thread2);
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
