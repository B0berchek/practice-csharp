using System;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Tab;

namespace WinFormHoroscope
{
    public partial class Form1 : Form
    {
        CultureInfo ru = new CultureInfo("ru-RU");

        public Form1()
        {
            InitializeComponent();

            dateTimePickerBirth.MaxDate = DateTime.Today;
            dateTimePickerBirth.Value = DateTime.Today;

            CalculateHoroscope();

            radioButtonWeekPeriod.Checked = true;

            dateTimePickerFrom.Enabled = false;
            dateTimePickerTo.Enabled = false;

            checkBoxShowLegend.Checked = true;

            checkBoxPhysChar.Checked = true;
            checkBoxEmoteChar.Checked = true; 
            checkBoxIntellegenceChar.Checked = true;

            //chartBiorythm.ChartAreas[0].AxisX.IsMarginVisible = false;

            CalculateBiorhythm();
        }

        private DateTime GetBirthdayDate(DateTime birth, int year)
        {
            // Если в месяце меньше дней чем день рождение, то берём последний день этого месяца
            int day = Math.Min(
                birth.Day,
                DateTime.DaysInMonth(year, birth.Month));

            return new DateTime(year, birth.Month, day);
        }

        private string GetZodiac(DateTime date)
        {
            int day = date.Day;
            int month = date.Month;

            if ((month == 3 && day >= 21) ||
                (month == 4 && day <= 19))
                return "Овен";

            if ((month == 4 && day >= 20) ||
                (month == 5 && day <= 20))
                return "Телец";

            if ((month == 5 && day >= 21) ||
                (month == 6 && day <= 20))
                return "Близнецы";

            if ((month == 6 && day >= 21) ||
                (month == 7 && day <= 22))
                return "Рак";

            if ((month == 7 && day >= 23) ||
                (month == 8 && day <= 22))
                return "Лев";

            if ((month == 8 && day >= 23) ||
                (month == 9 && day <= 22))
                return "Дева";

            if ((month == 9 && day >= 23) ||
                (month == 10 && day <= 22))
                return "Весы";

            if ((month == 10 && day >= 23) ||
                (month == 11 && day <= 21))
                return "Скорпион";

            if ((month == 11 && day >= 22) ||
                (month == 12 && day <= 21))
                return "Стрелец";

            if ((month == 12 && day >= 22) ||
                (month == 1 && day <= 19))
                return "Козерог";

            if ((month == 1 && day >= 20) ||
                (month == 2 && day <= 18))
                return "Водолей";

            return "Рыбы";
        }


        // Китайский элемент и животное

        private string GetChineseAnimal(int year)
        {
            string[] animals =
            {
                "Крыса", "Бык", "Тигр", "Кролик",
                "Дракон", "Змея", "Лошадь", "Коза",
                "Обезьяна", "Петух", "Собака", "Свинья"
            };

            // Формула нейрослоп, не нашёл источник (именно с формулой)
            return animals[(year - 4) % 12];
        }

        private string GetChineseElement(int year)
        {
            string[] elements =
            {
                "Дерево", "Огонь", "Земля", "Металл", "Вода"
            };

            // Формула нейрослоп, не нашёл источник (именно с формулой)
            return elements[((year - 4) % 10) / 2];
        }

        private string GetAnimalDescription(string animal)
        {
            switch (animal)
            {
                case "Крыса":
                    return "Крыса — сообразительность, " +
                        "активность и находчивость.";

                case "Бык":
                    return "Бык — трудолюбие, терпение " +
                        "и надежность.";

                case "Тигр":
                    return "Тигр — смелость, энергия " +
                        "и решительность.";

                case "Кролик":
                    return "Кролик — спокойствие, " +
                        "доброта и дипломатичность.";

                case "Дракон":
                    return "Дракон — уверенность, " +
                        "сила и целеустремленность.";

                case "Змея":
                    return "Змея — мудрость, " +
                        "рассудительность и наблюдательность.";

                case "Лошадь":
                    return "Лошадь — независимость, " +
                        "энергичность и общительность.";

                case "Коза":
                    return "Коза — творчество, " +
                        "чувствительность и доброта.";

                case "Обезьяна":
                    return "Обезьяна — любознательность, " +
                        "изобретательность и остроумие.";

                case "Петух":
                    return "Петух — организованность, " +
                        "уверенность и трудолюбие.";

                case "Собака":
                    return "Собака — верность, " +
                        "честность и справедливость.";

                default:
                    return "Свинья — доброжелательность, " +
                        "искренность и щедрость.";
            }
        }

        private string GetElementDescription(string element)
        {
            switch (element)
            {
                case "Дерево":
                    return "Дерево символизирует рост, " +
                        "развитие и стремление к новым знаниям.";

                case "Огонь":
                    return "Огонь символизирует энергию, " +
                        "активность и решительность.";

                case "Земля":
                    return "Земля символизирует стабильность, " +
                        "надежность и практичность.";

                case "Металл":
                    return "Металл символизирует силу воли, " +
                        "дисциплину и упорство.";

                default:
                    return "Вода символизирует гибкость, " +
                        "интуицию и мудрость.";
            }
        }


        // Нумералогия

        private int SumDigits(int number)
        {
            int sum = 0;

            while (number > 0)
            {
                sum += number % 10;
                number /= 10;
            }

            return sum;
        }

        /// <summary>
        /// Превращение в однозначное число
        /// </summary>
        /// <param name="number"></param>
        /// <returns></returns>
        private int ReduceNumber(int number)
        {
            while (number > 9)
            {
                number = SumDigits(number);
            }

            return number;
        }

        private string GetNumberDescription(int number)
        { 
            switch (number)
            {
                case 1:
                    return "Лидерство и самостоятельность";
                case 2: 
                    return "Дипломатия и сотрудничество";
                case 3: 
                    return "Творчество и общительность";
                case 4: 
                    return "Порядок и стабильность";
                case 5: 
                    return "Свобода и перемены";
                case 6: 
                    return "Забота и ответственность";
                case 7: 
                    return "Анализ и саморазвитие";
                case 8: 
                    return "Целеустремленность и успех";
                default: // case 9. Если не ставить дефолт, то метод начинает ругаться
                    return "Гармония и завершение";
            }
        }

        /// <summary>
        /// Расчёт гороскопов
        /// </summary>
        private void CalculateHoroscope()
        {

            // Расчёты
            DateTime birth = dateTimePickerBirth.Value.Date;
            DateTime today = DateTime.Today;

            // Сколько дней жил
            int daysLived = (today - birth).Days;

            // Когда день рождения в этом году
            DateTime nextBirthday = GetBirthdayDate(birth, today.Year);

            // Если день рожденья был ДО сегодня, то смотрим следующий год
            if (nextBirthday < today)
            {
                nextBirthday = GetBirthdayDate(birth, today.Year + 1);
            }

            // Кол. дней до ДР
            int daysToBirthday = (nextBirthday - today).Days;

            // Разница в годах между рождением и сегодня
            int years = today.Year - birth.Year;

            // Последний ДР
            DateTime lastDate = birth.AddYears(years);

            // Если день рождения ещё не наступил, уменьшаем возраст на 1
            if (lastDate > today)
            {
                years--;
            }

            // Считаем сколько месяцев
            int months = 0;
            while (lastDate.AddMonths(months + 1) <= today)
            {
                months++;
            }

            // Считаем сколько дней
            int remainingDays =
                (today - lastDate.AddMonths(months)).Days;


            // Зодиак
            string zodiac = GetZodiac(birth);

            // Китайские
            string animal = GetChineseAnimal(birth.Year);
            string element = GetChineseElement(birth.Year);

            // Нумералогия
            int personalNumber = ReduceNumber(
                SumDigits(birth.Day) +
                SumDigits(birth.Month) +
                SumDigits(birth.Year));

            int personalYear = ReduceNumber(
                SumDigits(birth.Day) +
                SumDigits(birth.Month) +
                SumDigits(today.Year));

            int personalMonth = ReduceNumber(
                personalYear + today.Month);

            int personalDay = ReduceNumber(
                personalMonth + today.Day);


            // Выбор картинок
            // Источник: https://annapolani.com/zodiac-kartina
            string pathImages = Environment.CurrentDirectory +
                @"\assets\images\zodiac\";

            // Источник: https://ru.wikipedia.org/wiki/%D0%AD%D1%84%D1%84%D0%B5%D0%BA%D1%82_%D0%91%D0%B0%D1%80%D0%BD%D1%83%D0%BC%D0%B0#%C2%AB%D0%A2%D0%B0%D0%B8%D0%BD%D1%81%D1%82%D0%B2%D0%BE_%D0%B4%D0%B5%D0%BC%D0%B0%D0%B3%D0%BE%D0%B3%D0%B8%D0%B8%C2%BB_%D0%BF%D0%BE_%D0%92._%D0%9B._%D0%9B%D0%B5%D0%B2%D0%B8
            string pathInfo = Environment.CurrentDirectory +
                @"\assets\info\";

            string pathPhoto = pathImages + zodiac + ".jpg";

            string pathText = pathInfo + zodiac + ".txt";

            // Вставка
            // *У нас label-ы, так что без StringBuilder

            labelCurrentFull.Text = "Сегодня:\n\r" +
                today.ToString("D", ru);

            labelCurrentShort.Text = "Краткий формат:\n\r" +
                today.ToString("d", ru);

            labelWeekDay.Text = "День недели рождения: " +
                birth.ToString("dddd", ru);

            if (DateTime.IsLeapYear(birth.Year))
            {
                labelLeapYear.Text = "Год рождения високосный";
            }
            else
            {
                labelLeapYear.Text = "Год рождения не високосный";
            }

            labelDaysLived.Text = "Прожито дней: " + daysLived;

            if (daysToBirthday == 0)
            {
                labelBirthday.Text = "Сегодня у вас день рождения!";
            }
            else
            {
                labelBirthday.Text = "До следующего дня рождения: " +
                    daysToBirthday + " дней";
            }

            labelAge.Text = "Возраст: " + years + " лет, " +
                months + " месяцев, " + remainingDays + " дней";

            labelZodiac.Text = "Ваш знак Зодиака:\n\r" + zodiac;

            try
            {
                // Очищаем картинку из памяти, иначе может потечь
                // хотя программа и короткоживущая
                if (pictureBoxZodiac.Image != null)
                {
                    pictureBoxZodiac.Image.Dispose();
                }

                pictureBoxZodiac.Image = Image.FromFile(pathPhoto);

                textBoxDescription.Text = File.ReadAllText(
                    pathText, System.Text.Encoding.UTF8);
            }
            catch
            {
                textBoxDescription.Text =
                    "Не удалось загрузить изображение или описание.";
            }

            labelChineseAnimal.Text = "Восточный знак: " + animal;
            labelChineseDescription.Text = GetAnimalDescription(animal);

            labelElement.Text = "Природная стихия: " + element;
            labelElementDescription.Text = GetElementDescription(element);

            labelNumerologyDay.Text =
                "Число дня: " + personalDay +
                " — " + GetNumberDescription(personalDay);

            labelNumerologyMonth.Text =
                "Число месяца: " + personalMonth +
                " — " + GetNumberDescription(personalMonth);

            labelNumerologyYear.Text =
                "Число года: " + personalYear +
                " — " + GetNumberDescription(personalYear);
        }

        // Тригер
        private void dateTimePickerBirth_ValueChanged(object sender, EventArgs e)
        {
            CalculateHoroscope();
            dateTimePickerBirth2.Value = dateTimePickerBirth.Value;
        }

        // Биоритмы 

        private int GetAmountDays()
        {
            if (radioButtonWeekPeriod.Checked)
            {
                return 7;
            }

            if (radioButtonMonthPeriod.Checked)
            {
                return 30;
            }

            return (dateTimePickerTo.Value - dateTimePickerFrom.Value).Days;
        }


        /// <summary>
        /// Расчёт биоритмов
        /// </summary>
        private void CalculateBiorhythm()
        {
            foreach (var series in chartBiorythm.Series)
            {
                series.Points.Clear();
            }


            int period = (dateTimePickerBirth2.Value - DateTime.Today).Days;

            for (int i = 0; i <= GetAmountDays(); i++)
            {
                int K = period + i;
                chartBiorythm.Series[0].Points.AddXY(i, Math.Sin((2 * Math.PI * K) / 23));
                chartBiorythm.Series[1].Points.AddXY(i, Math.Sin((2 * Math.PI * K) / 28));
                chartBiorythm.Series[2].Points.AddXY(i, Math.Sin((2 * Math.PI * K) / 33));
            }
        }

        private void DocsBiorhythm(String filePath)
        {
            int period = (dateTimePickerBirth2.Value - DateTime.Today).Days;

            StringBuilder sb = new StringBuilder();

            for (int i = 0; i <= GetAmountDays(); i++)
            {
                sb.AppendLine(DateTime.Today.AddDays(i).ToString());

                int K = period + i;

                if (Math.Sin((2 * Math.PI * K) / 23) > 0.5)
                {
                    sb.AppendLine("Физическии - благоприятно");
                } 
                else if (Math.Sin((2 * Math.PI * K) / 23) < 0.5)
                {
                    sb.AppendLine("Физическии - неблагоприятно");
                } 
                else
                {
                    sb.AppendLine("Физическии - нейтрально");
                }

                if (Math.Sin((2 * Math.PI * K) / 28) > 0.5)
                {
                    sb.AppendLine("Эмоционально - благоприятно");
                }
                else if (Math.Sin((2 * Math.PI * K) / 28) < 0.5)
                {
                    sb.AppendLine("Эмоционально - неблагоприятно");
                }
                else
                {
                    sb.AppendLine("Эмоционально - нейтрально");
                }

                if (Math.Sin((2 * Math.PI * K) / 33) > 0.5)
                {
                    sb.AppendLine("Интелектуально - благоприятно");
                }
                else if (Math.Sin((2 * Math.PI * K) / 33) < 0.5)
                {
                    sb.AppendLine("Интелектуально - неблагоприятно");
                }
                else
                {
                    sb.AppendLine("Интелектуально - нейтрально");
                }
            }

            File.WriteAllText(filePath, sb.ToString());
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            CalculateBiorhythm();
            dateTimePickerBirth.Value = dateTimePickerBirth2.Value;
        }

        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {
            CalculateBiorhythm();
        }

        private void dateTimePicker3_ValueChanged(object sender, EventArgs e)
        {
            CalculateBiorhythm();
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            CalculateBiorhythm();
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            CalculateBiorhythm();
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            chartBiorythm.Series[0].Enabled = checkBoxPhysChar.Checked;
        }

        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {
            chartBiorythm.Series[1].Enabled = checkBoxEmoteChar.Checked;
        }

        private void checkBox5_CheckedChanged(object sender, EventArgs e)
        {
            chartBiorythm.Series[2].Enabled = checkBoxIntellegenceChar.Checked;
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            dateTimePickerFrom.Enabled = radioButtonCustomPeriod.Checked;
            dateTimePickerTo.Enabled = radioButtonCustomPeriod.Checked;
            CalculateBiorhythm();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            foreach (var area in chartBiorythm.ChartAreas)
            {
                area.Area3DStyle.Enable3D = checkBox3DChart.Checked;
            }
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            foreach (Legend legent in chartBiorythm.Legends)
            {
                legent.Enabled = checkBoxShowLegend.Checked;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            
            saveFileDialog.Title = "Сохранить отчёт как...";

            saveFileDialog.Filter = "Текстовый файл (*.txt)|*.txt|Картинка (*.png)|*.png";

            saveFileDialog.FilterIndex = 1;

            saveFileDialog.FileName = "Отчёт биоритмов";

            saveFileDialog.AddExtension = true;

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                string filePath = saveFileDialog.FileName;
                switch (saveFileDialog.FilterIndex)
                {
                    case 1: // .txt
                        DocsBiorhythm(filePath);
                        break;
                    case 2: // .png
                        chartBiorythm.SaveImage(filePath, ChartImageFormat.Png);
                        break;
                    default: // .png
                        chartBiorythm.SaveImage(filePath, ChartImageFormat.Png);
                        break;
                }

                MessageBox.Show("Файл успешно сохранен!", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            
        }
    }
}
