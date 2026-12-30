namespace _4
{
    public partial class Form1 : Form
    {
        Bitmap _drop;
        int[] _dropXs = new int[10];
        int[] _dropYs = new int[10];
        bool _running = false;
        SemaphoreSlim _semaphore = new(5, 10);
        int _semaphoreMax = 5;
        readonly object _adjustLock = new();
        Thread[] _dropThreads = new Thread[10];
        ManualResetEventSlim _pause = new(true);
        int _sleepMs = 1000;
        int _dropHeight;

        /// <summary>
        /// Инициализация формы. Загружает изображение капли из ресурсов,
        /// расставляет капли равномерно по ширине панели над ее верхней
        /// границей (отрицательные Y-координаты) и создает потоки движения
        /// капель по одному на каждую каплю.
        /// </summary>
        public Form1()
        {
            _drop = Properties.Resources.Drop;

            InitializeComponent();
            int spacing = (panel1.Width - _drop.Width * _dropXs.Length) / (_dropXs.Length + 1);
            int x = spacing;
            for (int i = 0; i < _dropXs.Length; i++)
            {
                _dropXs[i] = x;
                x += _drop.Width + spacing;
                _dropYs[i] = -_drop.Height;
                int index = i;
                _dropThreads[i] = new Thread(() => Drop(index));
            }
            _dropHeight = _drop.Height;
        }

        /// <summary>
        /// Обработчик события отрисовки панели. Выводит все капли
        /// по их текущим координатам.
        /// </summary>
        /// <param name="sender">Источник события (панель).</param>
        /// <param name="e">Аргументы события, содержащие объект Graphics для отрисовки.</param>
        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            for (int i = 0; i < _dropXs.Length; i++)
            {
                e.Graphics.DrawImage(_drop, _dropXs[i], _dropYs[i], _drop.Width, _drop.Height);
            }
        }

        /// <summary>
        /// Основной цикл движения капли. Пока флаг _running установлен, поток
        /// ожидает семафор: одновременно падать может не более заданного
        /// количества капель, остальные потоки ожидают освобождения слота.
        /// Получив слот, капля падает до нижнего края панели, после чего
        /// освобождает слот для следующей капли.
        /// </summary>
        /// <param name="dropIndex">Индекс капли (0..9), которой управляет поток.</param>
        private void Drop(int dropIndex)
        {
            while (_running)
            {
                _semaphore.Wait();
                if (!_running)
                {
                    // Флаг завершения мог быть установлен, пока поток ожидал
                    // семафор: освобождаем слот и выходим, не начиная падения
                    _semaphore.Release();
                    break;
                }
                _dropYs[dropIndex] = -_dropHeight;
                while (_dropYs[dropIndex] < panel1.Height && _running)
                {
                    _pause.Wait();
                    if (!_running) break;
                    _dropYs[dropIndex] += 10;
                    panel1.Invalidate();
                    Thread.Sleep(16);
                }
                _semaphore.Release();
                Thread.Sleep(1);
            }
        }

        /// <summary>
        /// Обработчик нажатия кнопки "старт". Устанавливает флаг работы в true
        /// и запускает все потоки капель, которые еще не запущены.
        /// При необходимости пересоздает завершенные потоки.
        /// </summary>
        /// <param name="sender">Источник события (кнопка).</param>
        /// <param name="e">Аргументы события.</param>
        private void button1_Click(object sender, EventArgs e)
        {
            _running = true;
            for (int i = 0; i < _dropThreads.Length; i++)
            {
                if (!(_dropThreads[i].ThreadState == ThreadState.Running || _dropThreads[i].ThreadState == ThreadState.WaitSleepJoin))
                {
                    int index = i;
                    if (_dropThreads[i].ThreadState == ThreadState.Stopped || _dropThreads[i].ThreadState == ThreadState.Aborted)
                        _dropThreads[i] = new Thread(() => Drop(index));
                    _dropThreads[i].Start();
                }
            }
        }

        /// <summary>
        /// Обработчик нажатия кнопки "финиш". Сбрасывает флаг _running,
        /// после чего потоки завершают свои циклы и заканчивают работу,
        /// и убирает капли с панели.
        /// </summary>
        /// <param name="sender">Источник события (кнопка).</param>
        /// <param name="e">Аргументы события.</param>
        private void button2_Click(object sender, EventArgs e)
        {
            _running = false;
            // Убираем капли с панели: иначе их изображения остались бы
            // на экране замороженными в последних позициях. Капли, ожидающие
            // семафор, при перезапуске также ждут своей очереди за экраном
            for (int i = 0; i < _dropYs.Length; i++)
                _dropYs[i] = -_dropHeight;
            panel1.Invalidate();
        }

        /// <summary>
        /// Обработчик нажатия кнопки "сон". Переводит событие _pause в
        /// несигнальное состояние, приостанавливая все потоки движения
        /// на вызове Wait. Заданный интервал ожидает отдельный фоновый
        /// поток, поэтому интерфейс приложения остается отзывчивым.
        /// По истечении интервала событие устанавливается, и капли
        /// продолжают падение.
        /// </summary>
        /// <param name="sender">Источник события (кнопка).</param>
        /// <param name="e">Аргументы события.</param>
        private void button3_Click(object sender, EventArgs e)
        {
            if (_pause.IsSet)
            {
                button3.Enabled = false;
                _pause.Reset();
                new Thread(() =>
                {
                    Thread.Sleep(_sleepMs);
                    _pause.Set();
                    if (IsHandleCreated && !IsDisposed)
                        BeginInvoke(new Action(() => button3.Enabled = true));
                })
                { IsBackground = true }.Start();
            }
        }

        /// <summary>
        /// Обработчик изменения значения NumericUpDown. Изменяет значение поля _sleepMs,
        /// задающее длительность приостановки потоков кнопкой "сон" (в миллисекундах).
        /// </summary>
        /// <param name="sender">Источник события (NumericUpDown).</param>
        /// <param name="e">Аргументы события.</param>
        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            _sleepMs = (int)((NumericUpDown)sender).Value;
        }

        /// <summary>
        /// Обработчик изменения NumericUpDown, задающего максимально возможное
        /// количество одновременно падающих капель. Изменяет текущее значение
        /// семафора на разницу значений: при увеличении освобождает дополнительные
        /// слоты методом Release, при уменьшении захватывает лишние методом Wait.
        /// Подстройка выполняется в отдельном фоновом потоке: поток интерфейса
        /// не блокируется, даже если слоты освобождаются не сразу — капли,
        /// превысившие новый максимум, завершат текущее падение и отпустят семафор.
        /// </summary>
        /// <param name="sender">Источник события (NumericUpDown).</param>
        /// <param name="e">Аргументы события.</param>
        private void numericUpDown2_ValueChanged(object sender, EventArgs e)
        {
            int delta = (int)((NumericUpDown)sender).Value - _semaphoreMax;
            if (delta == 0) return;
            _semaphoreMax += delta;
            new Thread(() =>
            {
                lock (_adjustLock)
                {
                    while (delta > 0)
                    {
                        delta--;
                        _semaphore.Release();
                    }
                    while (delta < 0)
                    {
                        delta++;
                        _semaphore.Wait();
                    }
                }
            })
            { IsBackground = true }.Start();
        }

        /// <summary>
        /// Обработчик события закрытия формы. Сбрасывает флаг _running и событие
        /// _pause (капли могли быть приостановлены кнопкой "сон" — иначе они не
        /// увидели бы завершение), после чего ожидает завершения всех потоков.
        /// Поток, ожидавший семафор, после освобождения слота проверяет флаг
        /// _running и завершается, не начиная нового падения.
        /// </summary>
        /// <param name="sender">Источник события (форма).</param>
        /// <param name="e">Аргументы события закрытия формы.</param>
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            _running = false;
            _pause.Set();
            for (int i = 0; i < _dropThreads.Length; i++)
            {
                while (_dropThreads[i].ThreadState == ThreadState.Running
                    || _dropThreads[i].ThreadState == ThreadState.WaitSleepJoin)
                    Thread.Sleep(100);
            }
        }
    }
}
