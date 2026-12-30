using System.Diagnostics;

using ThreadState = System.Threading.ThreadState;

namespace _2
{
    public partial class MainForm : Form
    {
        Bitmap _car1, _car2;
        Bitmap _buffer;
        Bitmap _car1Flipped, _car2Flipped;
        static int[] _carPositions = new int[2];
        static bool[] _carRight = { true, true };
        static bool _running = true;
        CarRunner[] _carRunners = new CarRunner[2];
        static Mutex _mutex = new();
        static long delay = 100;

        /// <summary>
        /// Инициализация формы. Создает изображения машин из ресурсов,
        /// зеркальные отражения изображений, общий растровый буфер
        /// и объекты движения для каждого из автомобилей.
        /// </summary>
        public MainForm()
        {
            _car1 = Properties.Resources.Car1;
            _car2 = Properties.Resources.Car2;
            _car1Flipped = (Bitmap)_car1.Clone();
            _car1Flipped.RotateFlip(RotateFlipType.RotateNoneFlipX);
            _car2Flipped = (Bitmap)_car2.Clone();
            _car2Flipped.RotateFlip(RotateFlipType.RotateNoneFlipX);
            InitializeComponent();
            // Внеэкранный буфер для отрисовки без мерцания. Форма имеет
            // фиксированный размер, поэтому буфер создается один раз
            _buffer = new Bitmap(panel1.Width, panel1.Height);
            using (Graphics g = Graphics.FromImage(_buffer))
                g.Clear(Color.Gray);
            _carRunners[0] = new(0, this, panel1, _car1.Width);
            _carRunners[1] = new(1, this, panel1, _car2.Width);
        }

        /// <summary>
        /// Обработчик нажатия кнопки "старт". Устанавливает флаг работы в true
        /// и запускает оба потока движения, если они еще не запущены.
        /// </summary>
        /// <param name="sender">Источник события (кнопка).</param>
        /// <param name="e">Аргументы события.</param>
        private void _btnStart_Click(object sender, EventArgs e)
        {
            _running = true;
            if (!_carRunners[0].IsRunning())
                _carRunners[0].StartExecuting();
            if (!_carRunners[1].IsRunning())
                _carRunners[1].StartExecuting();
        }

        /// <summary>
        /// Класс, инкапсулирующий поток, который двигает один автомобиль по панели.
        /// Очередность движения автомобилей регулируется общим объектом Mutex, а
        /// длительность владения им задается полем delay, изменяемым через NumericUpDown.
        /// </summary>
        class CarRunner
        {
            int _carIndex;
            Panel _panel;
            int _carWidth;
            Thread _thread;
            MainForm _form;

            /// <summary>
            /// Конструктор класса CarRunner. Запоминает номер машины, ссылку на форму,
            /// панель и ширину машины; создает поток для метода MoveCar.
            /// </summary>
            /// <param name="carIndex">Номер машины (0 или 1).</param>
            /// <param name="panel">Панель, на которой воспроизводится движение.</param>
            /// <param name="carWidth">Ширина изображения машины в пикселях.</param>
            public CarRunner(int carIndex, MainForm form, Panel panel, int carWidth)
            {
                _carIndex = carIndex;
                _panel = panel;
                _carWidth = carWidth;
                _thread = new(MoveCar);
                _form = form;
            }

            /// <summary>
            /// Запускает поток движения машины, если он еще не запущен.
            /// При необходимости пересоздает поток (если прежний уже завершен).
            /// </summary>
            public void StartExecuting()
            {
                if (!IsRunning())
                {
                    if (_thread.ThreadState == ThreadState.Stopped || _thread.ThreadState == ThreadState.Aborted)
                        _thread = new(MoveCar);
                    _thread.Start();
                }
            }

            /// <summary>
            /// Определяет, находится ли поток в состоянии активного движения машины.
            /// </summary>
            /// <returns>True, если поток находится в состоянии Running; иначе false.</returns>
            public bool IsRunning()
            {
                return _thread.ThreadState == ThreadState.Running || _thread.ThreadState == ThreadState.WaitSleepJoin;
            }

            /// <summary>
            /// Основной цикл движения машины. Пока флаг _running установлен, поток
            /// захватывает Mutex и в течение времени delay (в миллисекундах) двигает
            /// свою машину, обновляя общий буфер. По истечении задержки мьютекс
            /// освобождается и его захватывает ожидающий поток — поэтому второй
            /// автомобиль получает доступ к компоненту только через заданный
            /// интервал после первого.
            /// </summary>
            private void MoveCar()
            {
                while (_running)
                {
                    _mutex.WaitOne();
                    try
                    {
                        long ms = Stopwatch.GetTimestamp();
                        while (Stopwatch.GetElapsedTime(ms).TotalMilliseconds < delay && _running)
                        {
                            int direction = (_carRight[_carIndex] ? 1 : -1) * 3;
                            _carPositions[_carIndex] += direction;
                            if (_carPositions[_carIndex] > _panel.Width - _carWidth) _carRight[_carIndex] = false;
                            if (_carPositions[_carIndex] < 0) _carRight[_carIndex] = true;

                            _form.UpdateBuffer();
                            Thread.Sleep(16);
                        }
                    }
                    finally
                    {
                        _mutex.ReleaseMutex();
                    }
                }
            }
        }

        // Формирует кадр в общем буфере. Вызывается, пока поток владеет мьютексом,
        // поэтому одновременная отрисовка двух потоков в один буфер невозможна:
        // объекты GDI+ не потокобезопасны
        public void UpdateBuffer()
        {
            using (Graphics g = Graphics.FromImage(_buffer))
            {
                using (SolidBrush b = new(Color.Gray))
                    g.FillRectangle(b, 0, 0, _buffer.Width, _buffer.Height);
                g.DrawImage(_carRight[0] ? _car1 : _car1Flipped, _carPositions[0], 10, _car1.Width, _car1.Height);
                g.DrawImage(_carRight[1] ? _car2 : _car2Flipped, _carPositions[1], 10, _car2.Width, _car2.Height);
            }
            // Invalidate потокобезопасен: он лишь ставит запрос на перерисовку (WM_PAINT)
            panel1.Invalidate();
        }

        /// <summary>
        /// Обработчик события отрисовки панели. Выводит готовый кадр из буфера
        /// на экран одним вызовом Graphics.
        /// </summary>
        /// <param name="sender">Источник события (панель).</param>
        /// <param name="e">Аргументы события, содержащие объект Graphics для отрисовки.</param>
        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            // Кадр переносится на экран одним вызовом; отрисовка выполняется
            // в Paint, поэтому работает двойная буферизация панели —
            // мерцание отсутствует
            e.Graphics.DrawImageUnscaled(_buffer, 0, 0);
        }

        /// <summary>
        /// Обработчик события закрытия формы. Сбрасывает флаг _running, чтобы потоки
        /// завершили свои циклы, и ожидает завершения каждого потока перед закрытием.
        /// </summary>
        /// <param name="sender">Источник события (форма).</param>
        /// <param name="e">Аргументы события закрытия формы.</param>
        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            _running = false;
            foreach (CarRunner carRunner in _carRunners)
            {
                while (carRunner.IsRunning())
                    Thread.Sleep(100);
            }
        }

        /// <summary>
        /// Обработчик нажатия кнопки "финиш". Сбрасывает флаг _running,
        /// после чего потоки завершают свои циклы и заканчивают работу.
        /// </summary>
        /// <param name="sender">Источник события (кнопка).</param>
        /// <param name="e">Аргументы события.</param>
        private void button2_Click(object sender, EventArgs e)
        {
            _running = false;
        }

        /// <summary>
        /// Обработчик изменения значения NumericUpDown. Изменяет значение поля delay,
        /// задающее длительность владения мьютексом (в миллисекундах).
        /// Изменение действует для следующих захватов мьютекса.
        /// </summary>
        /// <param name="sender">Источник события (NumericUpDown).</param>
        /// <param name="e">Аргументы события.</param>
        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            delay = (long)((NumericUpDown)sender).Value;
        }
    }
}
