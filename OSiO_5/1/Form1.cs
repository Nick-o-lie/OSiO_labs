namespace _1
{
    public partial class MainForm : Form
    {
        static object _lock = new();
        Bitmap _car1, _car2;
        Bitmap _buffer;
        Bitmap _car1Flipped, _car2Flipped;
        static int[] _carPositions = new int[2];
        static bool[] _carRight = { true, true };
        static bool _running = true;
        CarRunner[] _carRunners = new CarRunner[2];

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
        /// и запускает оба потока движения, если они еще не запущены,
        /// с приоритетами из положения регуляторов TrackBar.
        /// </summary>
        /// <param name="sender">Источник события (кнопка).</param>
        /// <param name="e">Аргументы события.</param>
        private void _btnStart_Click(object sender, EventArgs e)
        {
            _running = true;
            if (!_carRunners[0].IsRunning())
                _carRunners[0].StartExecuting(trackBar1.Value);
            if (!_carRunners[1].IsRunning())
                _carRunners[1].StartExecuting(trackBar2.Value);
        }

        /// <summary>
        /// Класс, инкапсулирующий поток, который двигает один автомобиль по панели.
        /// Хранит номер автомобиля, панель отрисовки, ширину изображения
        /// и ссылку на форму для доступа к общим данным и буферу.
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
            public CarRunner(int carIndex,MainForm form, Panel panel, int carWidth)
            {
                _carIndex = carIndex;
                _panel = panel;
                _carWidth = carWidth;
                _thread = new(MoveCar);
                _form = form;
            }

            /// <summary>
            /// Запускает поток движения машины, если он еще не запущен.
            /// При необходимости пересоздает поток (если прежний уже завершен)
            /// и устанавливает переданный приоритет потока перед запуском.
            /// </summary>
            /// <param name="priority">Приоритет потока (из регулятора TrackBar).</param>
            public void StartExecuting(int priority)
            {
                if (!IsRunning())
                {
                    if (_thread.ThreadState == ThreadState.Stopped || _thread.ThreadState == ThreadState.Aborted)
                        _thread = new(MoveCar);
                    _thread.Priority = (ThreadPriority)priority;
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
            /// Изменяет приоритет потока движения машины, если он еще
            /// не завершен и не прерван.
            /// </summary>
            /// <param name="priority">Новый приоритет потока (из регулятора TrackBar).</param>
            public void SetPriority(int priority)
            {
                if (!(_thread.ThreadState == ThreadState.Stopped || _thread.ThreadState == ThreadState.Aborted))
                    _thread.Priority = (ThreadPriority)priority;
            }

            /// <summary>
            /// Основной цикл движения машины. Пока флаг _running установлен, поток изменяет
            /// координату машины, проверяет границы, отражает направление движения
            /// и формирует кадр в буфере. Шаг и обновление буфера выполняются внутри
            /// критической секции _lock.
            /// </summary>
            private void MoveCar()
            {
                while (_running)
                {
                    int direction = (_carRight[_carIndex] ? 1 : -1) * 3;
                    lock (_lock)
                    {
                        _carPositions[_carIndex] += direction;
                        if (_carPositions[_carIndex] > _panel.Width - _carWidth) _carRight[_carIndex] = false;
                        if (_carPositions[_carIndex] < 0) _carRight[_carIndex] = true;

                        _form.UpdateBuffer();
                        Thread.Sleep(16);
                    }
                }
            }
        }

        // Вызывается из рабочих потоков внутри критической секции:
        // объекты GDI+ не потокобезопасны, и одновременная отрисовка
        // двух потоков в один буфер искажает изображение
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
                    Thread.Sleep(50);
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
        /// Обработчик перемещения регулятора TrackBar. Устанавливает
        /// новый приоритет потока движения первой машины.
        /// </summary>
        /// <param name="sender">Источник события (TrackBar).</param>
        /// <param name="e">Аргументы события.</param>
        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            _carRunners[0].SetPriority(((TrackBar)sender).Value);
        }

        /// <summary>
        /// Обработчик перемещения регулятора TrackBar. Устанавливает
        /// новый приоритет потока движения второй машины.
        /// </summary>
        /// <param name="sender">Источник события (TrackBar).</param>
        /// <param name="e">Аргументы события.</param>
        private void trackBar2_Scroll(object sender, EventArgs e)
        {
            _carRunners[1].SetPriority(((TrackBar)sender).Value);
        }
    }
}
