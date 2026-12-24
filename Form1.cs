using System;
using System.Media;
using System.Windows.Forms;

namespace WinFormTimer
{
    public partial class Form1 : Form
    {
        // Секундомер
        Timer stopwatchTimer = new Timer();
        int milliseconds = 0;
        int seconds = 0;
        int minutes = 0;
        int hours = 0;

        // Обратный отсчёт
        Timer countdownTimer = new Timer();
        int countdownSeconds = 0;


        bool countdownStarted = false;

        // Будильник
        Timer alarmTimer = new Timer();
        DateTime alarmDateTime;
        bool alarmIsSet = false;

        public Form1()
        {
            InitializeComponent();

            // Секундомер обновляется каждые 10 миллисекунд
            stopwatchTimer.Interval = 10;
            stopwatchTimer.Tick += StopwatchTimer_Tick;

            // Аналогично
            countdownTimer.Interval = 1000;
            countdownTimer.Tick += CountdownTimer_Tick;

            // Аналогично
            alarmTimer.Interval = 1000;
            alarmTimer.Tick += AlarmTimer_Tick;

            // Добавляем варианты звука в выпадающий список
            alarmSoundBox.Items.Add("Стандартный сигнал");
            alarmSoundBox.Items.Add("Предупреждение");
            alarmSoundBox.Items.Add("Ошибка");

            // При запуске программы в поле будильника будет время на минуту вперёд
            alarmTimePicker.Value = DateTime.Now.AddMinutes(1);

            alarmSoundBox.SelectedIndex = 0;

            UpdateStopwatchDisplay();
            UpdateCountdownDisplay();
        }

        // Секундомер
        private void StopwatchTimer_Tick(object sender, EventArgs e)
        {
            milliseconds += 10;

            if (milliseconds >= 1000)
            {
                milliseconds = 0;
                seconds++;
            }

            if (seconds >= 60)
            {
                seconds = 0;
                minutes ++;
            }

            if (minutes >= 60)
            {
                minutes = 0;
                hours ++;
            }

            UpdateStopwatchDisplay();
        }

        private void StartPauseButton_Click(object sender, EventArgs e)
        {
            // Enabled показывает, запущен таймер или нет
            if (stopwatchTimer.Enabled)
            {
                // Если таймер работает, останавливаем его
                stopwatchTimer.Stop();
                startPauseButton.Text = "Продолжить";
            }
            else
            {
                // Если таймер остановлен, запускаем его
                stopwatchTimer.Start();
                startPauseButton.Text = "Пауза";
            }
        }

        private void ResetButton_Click(object sender, EventArgs e)
        {
            // Сначала останавливаем секундомер
            stopwatchTimer.Stop();

            // Обнуляем все части времени
            milliseconds = 0;
            seconds = 0;
            minutes = 0;
            hours = 0;

            // Возвращаем кнопке исходный текст
            startPauseButton.Text = "Старт";

            // Сразу показываем нули на экране
            UpdateStopwatchDisplay();
        }

        private void LapButton_Click(object sender, EventArgs e)
        {
            // Если секундомер остановлен и всё время равно нулю
            if (stopwatchTimer.Enabled == false &&
                milliseconds == 0 &&
                seconds == 0 &&
                minutes == 0 &&
                hours == 0)
            {
                return;
            }

            // Номер следующей записи = количество записей + 1
            int number = lapsList.Items.Count + 1;

            // Создаём строку списка и записываем в неё номер
            ListViewItem item = new ListViewItem(number.ToString());

            // Обновляем время и получаем его в виде строки
            // Эту строку добавляем во вторую колонку фиксации
            item.SubItems.Add(UpdateStopwatchDisplay());

            // Добавляем готовую строку в список на форме
            lapsList.Items.Add(item);
        }

        private void ClearLapsButton_Click(object sender, EventArgs e)
        {
            // Удаляем все строки с зафиксированным временем
            lapsList.Items.Clear();
        }

        private string UpdateStopwatchDisplay()
        {
            // Собираем время в одну строку
            // Формат "00" добавляет ноль слева, если число меньше 10
            string time =
                hours.ToString("00") + ":" +
                minutes.ToString("00") + ":" +
                seconds.ToString("00") + "." +
                (milliseconds / 10).ToString("00");

            // Выводим эту строку в надпись
            stopwatchDisplay.Text = time;

            // Возвращаем строку, чтобы её можно было использовать при добавлении фиксации в список
            return time;
        }

        // Обратный отсчёт
        private void TimerStartPauseButton_Click(object sender, EventArgs e)
        {
            UpdateCountdownDisplay();

            // Если таймер уже работает, ставим его на паузу
            if (countdownTimer.Enabled)
            {
                countdownTimer.Stop();
                timerStartPauseButton.Text = "Продолжить";
                return;
            }

            // При первом запуске переводим минуты и секунды в секунды, если продолжаем, то этот блок скипаем чтобы остаток отсавался
            if (countdownStarted == false)
            {
                countdownSeconds = (int)timerMinutes.Value * 60 + (int)timerSeconds.Value;
            }

            // Проверяем, что пользователь задал время больше нуля
            if (countdownSeconds <= 0)
            {
                MessageBox.Show(
                    "Укажите время больше нуля",
                    "Таймер",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            countdownStarted = true;

            countdownTimer.Start();
            timerStartPauseButton.Text = "Пауза";
        }

        private void CountdownTimer_Tick(object sender, EventArgs e)
        {
            // Tick вызывается раз в секунду, поэтому отнимаем одну секунду
            countdownSeconds -= 1;

            UpdateCountdownDisplay();

            // Если время закончилось, останавливаем обратный отсчёт
            if (countdownSeconds <= 0)
            {
                countdownTimer.Stop();
                countdownStarted = false;
                timerStartPauseButton.Text = "Старт";

                SystemSounds.Beep.Play();

                MessageBox.Show(
                    "Время вышло!",
                    "Таймер",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
               );
            }
        }

        private void TimerResetButton_Click(object sender, EventArgs e)
        {
            // Останавливаем обратный отсчёт
            countdownTimer.Stop();

            // Сбрасываем оставшееся время и состояние запуска
            countdownSeconds = 0;
            countdownStarted = false;

            // Возвращаем кнопке исходный текст и показываем нули
            timerStartPauseButton.Text = "Старт";
            UpdateCountdownDisplay();
        }

        private void UpdateCountdownDisplay()
        {
            // Деление на 60 даёт целое количество минут
            int minutes = countdownSeconds / 60;

            // Остаток от деления на 60 — это секунды
            int seconds = countdownSeconds % 60;

            // Выводим время на экран в формате 00:00
            timerDisplay.Text =
                minutes.ToString("00") + ":" +
                seconds.ToString("00");
        }

        // Будильник
        private void AlarmSetButton_Click(object sender, EventArgs e)
        {
            DateTime now = DateTime.Now;

            // Берём сегодняшнюю дату и добавляем выбранное пользователем время
            alarmDateTime = DateTime.Today.Add(alarmTimePicker.Value.TimeOfDay);

            // Если выбранное время сегодня уже прошло, переносим срабатывание на следующий день
            if (alarmDateTime <= now)
            {
                alarmDateTime = alarmDateTime.AddDays(1);
            }

            // Отмечаем, что будильник установлен, и запускаем проверку
            alarmIsSet = true;
            alarmTimer.Start();

            alarmStatusLabel.Text = "Установлен на " + alarmDateTime.ToString("HH:mm");
        }

        private void AlarmCancelButton_Click(object sender, EventArgs e)
        {
            // Останавливаем проверку времени и отключаем будильник.
            alarmTimer.Stop();
            alarmIsSet = false;

            alarmStatusLabel.Text = "Будильник не установлен";
        }

        private void AlarmTimer_Tick(object sender, EventArgs e)
        {
            // Проверяем, установлен ли будильник и наступило ли его время.
            if (alarmIsSet && DateTime.Now >= alarmDateTime)
            {
                // Останавливаем таймер, чтобы сигнал не повторялся каждую секунду.
                alarmTimer.Stop();
                alarmIsSet = false;

                // Показываем, что будильник сработал.
                alarmStatusLabel.Text = "Будильник сработал";

                // Воспроизводим выбранный пользователем системный звук.
                PlaySelectedAlarmSound();

                // Сообщаем пользователю о срабатывании будильника.
                MessageBox.Show("Время пришло!", "Будильник",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void PlaySelectedAlarmSound()
        {
            // 0 — дефолтный виндовский сигнал, 1 — предупреждение, 2 — ошибка

            if (alarmSoundBox.SelectedIndex == 1)
            {
                SystemSounds.Exclamation.Play();
            }
            else if (alarmSoundBox.SelectedIndex == 2)
            {
                SystemSounds.Hand.Play();
            }
            else
            {
                // Если выбран первый пункт, проигрываем обычный сигнал
                SystemSounds.Beep.Play();
            }
        }
    }
}
