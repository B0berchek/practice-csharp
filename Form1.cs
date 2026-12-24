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

        // Будильника
        Timer alarmTimer = new Timer();
        DateTime alarmDateTime;
        bool alarmIsSet = false;

        public Form1()
        {
            InitializeComponent();

            stopwatchTimer.Interval = 10;
            stopwatchTimer.Tick += StopwatchTimer_Tick;

            countdownTimer.Interval = 1000;
            countdownTimer.Tick += CountdownTimer_Tick;

            alarmTimer.Interval = 1000;
            alarmTimer.Tick += AlarmTimer_Tick;

            alarmSoundBox.Items.Add("Стандартный сигнал");
            alarmSoundBox.Items.Add("Предупреждение");
            alarmSoundBox.Items.Add("Ошибка");
            alarmSoundBox.SelectedIndex = 0;

            alarmTimePicker.Value = DateTime.Now.AddMinutes(1);

            UpdateStopwatchDisplay();
            UpdateCountdownDisplay();
        }

        // Секундомер
        private void StopwatchTimer_Tick(object sender, EventArgs e)
        {
            // Каждые 10 миллисекунд увеличиваем счётчик.
            milliseconds += 10;

            if (milliseconds >= 1000)
            {
                milliseconds = 0;
                seconds++;
            }

            if (seconds >= 60)
            {
                seconds = 0;
                minutes++;
            }

            if (minutes >= 60)
            {
                minutes = 0;
                hours++;
            }

            UpdateStopwatchDisplay();
        }

        private void StartPauseButton_Click(object sender, EventArgs e)
        {
            if (stopwatchTimer.Enabled)
            {
                stopwatchTimer.Stop();
                startPauseButton.Text = "Продолжить";
            }
            else
            {
                stopwatchTimer.Start();
                startPauseButton.Text = "Пауза";
            }
        }

        private void ResetButton_Click(object sender, EventArgs e)
        {
            stopwatchTimer.Stop();

            milliseconds = 0;
            seconds = 0;
            minutes = 0;
            hours = 0;

            startPauseButton.Text = "Старт";
            UpdateStopwatchDisplay();
        }

        private void LapButton_Click(object sender, EventArgs e)
        {
            // Не добавляем фиксацию, если секундомер ещё не запускали.
            if (!stopwatchTimer.Enabled &&
                milliseconds == 0 && seconds == 0 &&
                minutes == 0 && hours == 0)
            {
                return;
            }

            int number = lapsList.Items.Count + 1;
            ListViewItem item = new ListViewItem(number.ToString());
            item.SubItems.Add(FormatStopwatchTime());
            lapsList.Items.Add(item);
        }

        private void ClearLapsButton_Click(object sender, EventArgs e)
        {
            lapsList.Items.Clear();
        }

        private void UpdateStopwatchDisplay()
        {
            stopwatchDisplay.Text = FormatStopwatchTime();
        }

        private string FormatStopwatchTime()
        {
            // Формируем строку времени с ведущими нулями.
            return hours.ToString("00") + ":" +
                minutes.ToString("00") + ":" +
                seconds.ToString("00") + "." +
                (milliseconds / 10).ToString("00");
        }

        // Обратный отсчёт
        private void TimerStartPauseButton_Click(object sender, EventArgs e)
        {
            if (countdownTimer.Enabled)
            {
                countdownTimer.Stop();
                timerStartPauseButton.Text = "Продолжить";
                return;
            }

            // При первом запуске берём значения из полей формы.
            if (!countdownStarted)
            {
                countdownSeconds = (int)timerMinutes.Value * 60 +
                    (int)timerSeconds.Value;
            }

            if (countdownSeconds <= 0)
            {
                MessageBox.Show("Укажите время больше нуля.", "Таймер",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            countdownStarted = true;
            countdownTimer.Start();
            timerStartPauseButton.Text = "Пауза";
        }

        private void CountdownTimer_Tick(object sender, EventArgs e)
        {
            // Один Tick проходит раз в секунду, поэтому уменьшаем счётчик на 1.
            countdownSeconds--;

            UpdateCountdownDisplay();

            if (countdownSeconds <= 0)
            {
                countdownTimer.Stop();
                countdownStarted = false;
                timerStartPauseButton.Text = "Старт";

                SystemSounds.Beep.Play();
                MessageBox.Show("Время вышло!", "Таймер",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void TimerResetButton_Click(object sender, EventArgs e)
        {
            countdownTimer.Stop();
            countdownSeconds = 0;
            countdownStarted = false;

            timerStartPauseButton.Text = "Старт";
            UpdateCountdownDisplay();
        }

        private void UpdateCountdownDisplay()
        {
            int minutes = countdownSeconds / 60;
            int seconds = countdownSeconds % 60;

            timerDisplay.Text = minutes.ToString("00") + ":" +
                seconds.ToString("00");
        }

        // БУДИЛЬНИК

        private void AlarmSetButton_Click(object sender, EventArgs e)
        {
            DateTime now = DateTime.Now;
            alarmDateTime = DateTime.Today.Add(alarmTimePicker.Value.TimeOfDay);

            // Если выбранное время уже прошло, устанавливаем будильник на завтра.
            if (alarmDateTime <= now)
            {
                alarmDateTime = alarmDateTime.AddDays(1);
            }

            alarmIsSet = true;
            alarmTimer.Start();

            alarmStatusLabel.Text = "Установлен на " +
                alarmDateTime.ToString("HH:mm");
        }

        private void AlarmCancelButton_Click(object sender, EventArgs e)
        {
            alarmTimer.Stop();
            alarmIsSet = false;
            alarmStatusLabel.Text = "Будильник не установлен";
        }

        private void AlarmTimer_Tick(object sender, EventArgs e)
        {
            if (alarmIsSet && DateTime.Now >= alarmDateTime)
            {
                alarmTimer.Stop();
                alarmIsSet = false;
                alarmStatusLabel.Text = "Будильник сработал";

                PlaySelectedAlarmSound();

                MessageBox.Show("Время пришло!", "Будильник",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void PlaySelectedAlarmSound()
        {
            // Используем готовые системные звуки Windows.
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
                SystemSounds.Beep.Play();
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // Останавливаем таймеры при закрытии программы.
            stopwatchTimer.Stop();
            countdownTimer.Stop();
            alarmTimer.Stop();

            base.OnFormClosing(e);
        }
    }
}
