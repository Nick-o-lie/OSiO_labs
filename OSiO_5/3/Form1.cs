using System.Diagnostics;

using ThreadState = System.Threading.ThreadState;

namespace _3
{
    public partial class MainForm : Form
    {
        Bitmap _car1, _car2;
        Bitmap _car1Flipped, _car2Flipped;
        static int[] _carPositions = new int[2];
        static bool[] _carRight = { true, true };
        static bool _running = true;
        CarRunner[] _carRunners = new CarRunner[2];
        Thread _passengerIncrementer;
        static int _delay = 1000;
        const int _walkDelay = 250;   // время подхода пассажира к машине, мс
        static int[] _passengersCounts = new int[2];
        static AutoResetEvent[] _resetEvents =
        [
            new(false), new(false)
        ];
        static int[] _carSpeeds =
        [
            1, 1
        ];
        static int[] _passengerProbabilities =
        [
            100, 100
        ];


        /// <summary>
        /// Инициализация формы. Создает изображения машин из ресурсов,
        /// зеркальные отражения изображений, объекты движения CarRunner
        /// для каждого автомобиля, а также поток генерации пассажиров.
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
            // Автомобили начинают движение от правого края панели
            _carPositions[0] = panel1.Width - _car1.Width;
            _carPositions[1] = panel1.Width - _car2.Width;
            _carRunners[0] = new(0, this, panel1, _car1.Width);
            _carRunners[1] = new(1, this, panel1, _car2.Width);
            _passengerIncrementer = new(PassengerUpdater);
        }

        /// <summary>
        /// Обработчик нажатия кнопки "старт". Устанавливает флаг работы в true,
        /// запускает оба потока движения (если они еще не запущены)
        /// и поток генерации пассажиров.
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
            if (!(_passengerIncrementer.ThreadState == ThreadState.Running || _passengerIncrementer.ThreadState == ThreadState.WaitSleepJoin))
            {
                if (_passengerIncrementer.ThreadState == ThreadState.Stopped || _passengerIncrementer.ThreadState == ThreadState.Aborted)
                    _passengerIncrementer = new(PassengerUpdater);
                _passengerIncrementer.Start();
            }
        }

        /// <summary>
        /// Класс, инкапсулирующий поток, который двигает один автомобиль по полосе
        /// туда и обратно. Поток движется вправо порожняком, ожидает сигнал появления
        /// пассажира (через AutoResetEvent) и движется в обратном направлении с пассажиром.
        /// </summary>
        class CarRunner
        {
            int _carIndex;
            MainForm _form;
            Panel _panel;
            int _carWidth;
            Thread _thread;

            /// <summary>
            /// Конструктор класса CarRunner. Запоминает номер машины, ссылку на форму,
            /// панель и ширину машины; создает поток для метода MoveCar.
            /// </summary>
            /// <param name="carIndex">Номер машины (0 или 1).</param>
            /// <param name="form">Ссылка на главную форму для вызова методов обновления.</param>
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
            /// Основной цикл движения машины. Автомобиль движется вправо порожняком,
            /// затем, если пассажиров нет, ожидает событие появления пассажира,
            /// и движется в обратном направлении с пассажиром.
            /// Выход из цикла, если сбрасывается флаг _running.
            /// </summary>
            private void MoveCar()
            {
                while (_running)
                {
                    // Порожний рейс вправо
                    while (_carPositions[_carIndex] < _panel.Width - _carWidth && _running)
                    {
                        _carPositions[_carIndex] += _carSpeeds[_carIndex];
                        _panel.Invalidate();
                        Thread.Sleep(16);
                    }
                    _carRight[_carIndex] = false;

                    // Отправка влево только с пассажиром
                    if (_passengersCounts[_carIndex] <= 0 && _running)
                    {
                        // Пассажиров нет. Событие могло остаться сигнальным от
                        // предыдущего пассажира, забранного по счетчику: сбрасываем
                        // его, иначе WaitOne вернется немедленно, и автомобиль
                        // отправится без пассажира
                        _resetEvents[_carIndex].Reset();
                        // Ожидаем событие появления пассажира. AutoResetEvent
                        // автоматически сбрасывается после срабатывания
                        _resetEvents[_carIndex].WaitOne();
                    }
                    // Забираем одного пассажира для рейса
                    if (_passengersCounts[_carIndex] > 0)
                    {
                        _passengersCounts[_carIndex]--;
                    }
                    _form.UpdatePassengerLabel(_carIndex);

                    // Рейс влево с пассажиром
                    while (_carPositions[_carIndex] > 0 && _running)
                    {
                        _carPositions[_carIndex] -= _carSpeeds[_carIndex];
                        _panel.Invalidate();
                        Thread.Sleep(16);
                    }
                    _carRight[_carIndex] = true;
                }
            }
        }

        /// <summary>
        /// Обработчик события отрисовки панели. Выводит оба автомобиля
        /// на соответствующие полосы движения. Для движения влево
        /// используются зеркально отраженные копии изображений.
        /// </summary>
        /// <param name="sender">Источник события (панель).</param>
        /// <param name="e">Аргументы события, содержащие объект Graphics для отрисовки.</param>
        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.DrawImage(_carRight[0] ? _car1 : _car1Flipped, _carPositions[0], 10, _car1.Width, _car1.Height);
            e.Graphics.DrawImage(_carRight[1] ? _car2 : _car2Flipped, _carPositions[1], 110, _car2.Width, _car2.Height);
        }

        /// <summary>
        /// Обработчик события закрытия формы. Сбрасывает флаг _running, чтобы потоки
        /// завершили свои циклы. Потоки движения могут ожидать событие появления
        /// пассажира, поэтому их события устанавливаются принудительно,
        /// после чего выполняется ожидание завершения каждого потока.
        /// </summary>
        /// <param name="sender">Источник события (форма).</param>
        /// <param name="e">Аргументы события закрытия формы.</param>
        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            _running = false;
            for (int i = 0; i < _carRunners.Length; i++)
            {
                CarRunner carRunner = _carRunners[i];
                while (carRunner.IsRunning())
                {
                    _resetEvents[i].Set();
                    Thread.Sleep(100);
                }
            }
            while (_passengerIncrementer.ThreadState == ThreadState.Running
                || _passengerIncrementer.ThreadState == ThreadState.WaitSleepJoin)
                Thread.Sleep(100);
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
        /// Обработчик изменения значения NumericUpDown. Изменяет значение поля _delay,
        /// задающее временной интервал (в миллисекундах) генерации пассажиров
        /// в методе PassengerUpdater.
        /// </summary>
        /// <param name="sender">Источник события (NumericUpDown).</param>
        /// <param name="e">Аргументы события.</param>
        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            _delay = (int)((NumericUpDown)sender).Value;
        }

        /// <summary>
        /// Обработчик перемещения регулятора TrackBar. Устанавливает
        /// новую скорость движения первой машины (пикселей за шаг).
        /// </summary>
        /// <param name="sender">Источник события (TrackBar).</param>
        /// <param name="e">Аргументы события.</param>
        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            _carSpeeds[0] = ((TrackBar)sender).Value;
        }

        /// <summary>
        /// Обработчик перемещения регулятора TrackBar. Устанавливает
        /// новую скорость движения второй машины (пикселей за шаг).
        /// </summary>
        /// <param name="sender">Источник события (TrackBar).</param>
        /// <param name="e">Аргументы события.</param>
        private void trackBar2_Scroll(object sender, EventArgs e)
        {
            _carSpeeds[1] = ((TrackBar)sender).Value;
        }

        /// <summary>
        /// Поток генерации пассажиров. Пока флаг _running установлен, каждые _delay
        /// миллисекунд для каждого автомобиля с заданной вероятностью (в процентах)
        /// увеличивает счетчик ожидающих пассажиров и запускает установку
        /// соответствующего AutoResetEvent с задержкой _walkDelay, пробуждающего
        /// автомобиль, если он ожидает пассажира. Ожидание интервала выполняется
        /// порциями по 100 мс, чтобы поток быстро реагировал на установку
        /// флага завершения.
        /// </summary>
        private void PassengerUpdater()
        {
            while (_running)
            {
                long ms = Stopwatch.GetTimestamp();
                while (_running && Stopwatch.GetElapsedTime(ms).TotalMilliseconds < _delay)
                    Thread.Sleep(100);
                if (!_running) break;
                if (Random.Shared.Next(100) < _passengerProbabilities[0])
                {
                    _passengersCounts[0]++;
                    UpdatePassengerLabel(0);
                    StartArrivalEvent(0);
                }
                if (Random.Shared.Next(100) < _passengerProbabilities[1])
                {
                    _passengersCounts[1]++;
                    UpdatePassengerLabel(1);
                    StartArrivalEvent(1);
                }
            }
        }

        /// <summary>
        /// Асинхронно устанавливает событие автомобиля спустя время _walkDelay
        /// после появления пассажира: пассажир "подходит" к машине, и только затем
        /// ожидающий ее поток пробуждается и отправляется в рейс. Ожидание
        /// выполняется в отдельном потоке, чтобы не задерживать генерацию
        /// следующих пассажиров. Если автомобиль в этот момент не ожидает
        /// событие, сигнал не используется — состояние определяет счетчик.
        /// </summary>
        /// <param name="carIndex">Номер машины (0 или 1), для которой устанавливается событие.</param>
        private void StartArrivalEvent(int carIndex)
        {
            new Thread(() =>
            {
                Thread.Sleep(_walkDelay);
                _resetEvents[carIndex].Set();
            }).Start();
        }

        /// <summary>
        /// Обновляет надпись, отображающую количество ожидающих пассажиров
        /// у выбранного автомобиля. Элементы управления доступны только потоку
        /// интерфейса: если обновление запрошено из другого потока,
        /// выполняется асинхронный вызов через Invoke.
        /// </summary>
        /// <param name="carIndex">Номер машины (0 или 1), для которой обновляется надпись.</param>
        /// <exception cref="ArgumentException">Возникает, если передан несуществующий номер.</exception>
        private void UpdatePassengerLabel(int carIndex)
        {
            Label updatingLabel = carIndex switch
            {
                0 => passengerLabel1,
                1 => passengerLabel2,
                _ => throw new ArgumentException("Несуществующий номер")
            };
            if (updatingLabel is null)
                return;
            if (updatingLabel.InvokeRequired)
            {
                updatingLabel.BeginInvoke(new Action<int>(UpdatePassengerLabel), carIndex);
            }
            else
            {
                updatingLabel.Text = _passengersCounts[carIndex].ToString();
            }

        }

        /// <summary>
        /// Обработчик изменения первого NumericUpDown. Устанавливает
        /// вероятность (в процентах) появления пассажира для первой машины.
        /// </summary>
        /// <param name="sender">Источник события (NumericUpDown).</param>
        /// <param name="e">Аргументы события.</param>
        private void passengerNumericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            _passengerProbabilities[0] = (int)((NumericUpDown)sender).Value;
        }

        /// <summary>
        /// Обработчик изменения второго NumericUpDown. Устанавливает
        /// вероятность (в процентах) появления пассажира для второй машины.
        /// </summary>
        /// <param name="sender">Источник события (NumericUpDown).</param>
        /// <param name="e">Аргументы события.</param>
        private void passengerNumericUpDown2_ValueChanged(object sender, EventArgs e)
        {
            _passengerProbabilities[1] = (int)((NumericUpDown)sender).Value;
        }
    }
}
