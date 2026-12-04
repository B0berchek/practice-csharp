using System;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        CultureInfo ru = new CultureInfo("ru-RU");

        public Form1()
        {
            InitializeComponent();

            // СКОПИРОВАТЬ: dateTimePickerBirth
            dateTimePickerBirth.MaxDate = DateTime.Today;

            dateTimePickerBirth.ValueChanged += dateTimePickerBirth_ValueChanged;

            CalculateAll();
        }

        // Основной метод, который выполняет все расчеты
        private void CalculateAll()
        {
            DateTime birth = dateTimePickerBirth.Value.Date;
            DateTime today = DateTime.Today;

            // =====================================
            // 1. ТЕКУЩАЯ ДАТА
            // =====================================

            // СКОПИРОВАТЬ: labelCurrentFull
            labelCurrentFull.Text = "Полная дата: " +
                today.ToString("D", ru);

            // СКОПИРОВАТЬ: labelCurrentShort
            labelCurrentShort.Text = "Краткая дата: " +
                today.ToString("d", ru);


            // =====================================
            // 2. ДЕНЬ НЕДЕЛИ РОЖДЕНИЯ
            // =====================================

            // СКОПИРОВАТЬ: labelWeekDay
            labelWeekDay.Text = "День недели рождения: " +
                birth.ToString("dddd", ru);


            // =====================================
            // 3. ВИСОКОСНЫЙ ГОД
            // =====================================

            // СКОПИРОВАТЬ: labelLeapYear
            if (DateTime.IsLeapYear(birth.Year))
            {
                labelLeapYear.Text = "Год рождения високосный";
            }
            else
            {
                labelLeapYear.Text = "Год рождения не високосный";
            }


            // =====================================
            // 4. КОЛИЧЕСТВО ПРОЖИТЫХ ДНЕЙ
            // =====================================

            int daysLived = (today - birth).Days;

            // СКОПИРОВАТЬ: labelDaysLived
            labelDaysLived.Text = "Прожито дней: " + daysLived;


            // =====================================
            // 5. СЛЕДУЮЩИЙ ДЕНЬ РОЖДЕНИЯ
            // =====================================

            DateTime nextBirthday = GetBirthdayDate(
                birth, today.Year);

            if (nextBirthday < today)
            {
                nextBirthday = GetBirthdayDate(
                    birth, today.Year + 1);
            }

            int daysToBirthday = (nextBirthday - today).Days;

            // СКОПИРОВАТЬ: labelBirthday
            if (daysToBirthday == 0)
            {
                labelBirthday.Text = "Сегодня у вас день рождения!";
            }
            else
            {
                labelBirthday.Text = "До следующего дня рождения: " +
                    daysToBirthday + " дней";
            }


            // =====================================
            // 6. ПОЛНЫЕ ГОДЫ, МЕСЯЦЫ И ДНИ
            // =====================================

            int years = today.Year - birth.Year;

            if (birth.AddYears(years) > today)
            {
                years--;
            }

            DateTime lastDate = birth.AddYears(years);

            int months = 0;

            while (lastDate.AddMonths(months + 1) <= today)
            {
                months++;
            }

            int remainingDays =
                (today - lastDate.AddMonths(months)).Days;

            // СКОПИРОВАТЬ: labelAge
            labelAge.Text = "Возраст: " + years + " лет, " +
                months + " месяцев, " + remainingDays + " дней";


            // =====================================
            // 7. ЗАПАДНЫЙ ЗОДИАК
            // =====================================

            string zodiac = GetZodiac(birth);

            // СКОПИРОВАТЬ: labelZodiac
            labelZodiac.Text = "Знак Зодиака: " + zodiac;

            // Путь к папкам с изображениями и описаниями
            string pathImages = Environment.CurrentDirectory +
                @"\Images\";

            string pathInfo = Environment.CurrentDirectory +
                @"\Info\";

            // Путь к изображению
            string pathPhoto = pathImages + zodiac + ".png";

            // Путь к текстовому файлу
            string pathText = pathInfo + zodiac + ".txt";

            try
            {
                // СКОПИРОВАТЬ: pictureBoxZodiac
                if (pictureBoxZodiac.Image != null)
                {
                    pictureBoxZodiac.Image.Dispose();
                }

                pictureBoxZodiac.Image = Image.FromFile(pathPhoto);

                // СКОПИРОВАТЬ: textBoxDescription
                textBoxDescription.Text = File.ReadAllText(
                    pathText, System.Text.Encoding.UTF8);
            }
            catch
            {
                textBoxDescription.Text =
                    "Не удалось загрузить изображение или описание.";
            }


            // =====================================
            // 8. ВОСТОЧНЫЙ (КИТАЙСКИЙ) ГОРОСКОП
            // =====================================

            string animal = GetChineseAnimal(birth.Year);

            // СКОПИРОВАТЬ: labelChineseAnimal
            labelChineseAnimal.Text = "Восточный знак: " + animal;

            // СКОПИРОВАТЬ: labelChineseDescription
            labelChineseDescription.Text =
                GetAnimalDescription(animal);


            // =====================================
            // 9. ПРИРОДНАЯ СТИХИЯ
            // =====================================

            string element = GetChineseElement(birth.Year);

            // СКОПИРОВАТЬ: labelElement
            labelElement.Text = "Природная стихия: " + element;

            // СКОПИРОВАТЬ: labelElementDescription
            labelElementDescription.Text =
                GetElementDescription(element);


            // =====================================
            // 10. НУМЕРОЛОГИЧЕСКИЙ ГОРОСКОП
            // =====================================

            // Персональное число по дате рождения
            int personalNumber = ReduceNumber(
                SumDigits(birth.Day) +
                SumDigits(birth.Month) +
                SumDigits(birth.Year));

            // Персональное число текущего года
            int personalYear = ReduceNumber(
                SumDigits(birth.Day) +
                SumDigits(birth.Month) +
                SumDigits(today.Year));

            // Персональное число текущего месяца
            int personalMonth = ReduceNumber(
                personalYear + today.Month);

            // Персональное число текущего дня
            int personalDay = ReduceNumber(
                personalMonth + today.Day);

            // СКОПИРОВАТЬ: labelNumerologyDay
            labelNumerologyDay.Text =
                "Число дня: " + personalDay +
                " — " + GetNumberDescription(personalDay);

            // СКОПИРОВАТЬ: labelNumerologyMonth
            labelNumerologyMonth.Text =
                "Число месяца: " + personalMonth +
                " — " + GetNumberDescription(personalMonth);

            // СКОПИРОВАТЬ: labelNumerologyYear
            labelNumerologyYear.Text =
                "Число года: " + personalYear +
                " — " + GetNumberDescription(personalYear);
        }


        // =====================================
        // ДОПОЛНИТЕЛЬНЫЕ МЕТОДЫ
        // =====================================

        // Получение даты следующего дня рождения
        private DateTime GetBirthdayDate(DateTime birth, int year)
        {
            int day = Math.Min(
                birth.Day,
                DateTime.DaysInMonth(year, birth.Month));

            return new DateTime(year, birth.Month, day);
        }


        // Определение западного знака Зодиака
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


        // Определение животного китайского гороскопа
        private string GetChineseAnimal(int year)
        {
            string[] animals =
            {
                "Крыса", "Бык", "Тигр", "Кролик",
                "Дракон", "Змея", "Лошадь", "Коза",
                "Обезьяна", "Петух", "Собака", "Свинья"
            };

            return animals[(year - 4) % 12];
        }


        // Определение китайской стихии
        private string GetChineseElement(int year)
        {
            string[] elements =
            {
                "Дерево", "Огонь", "Земля", "Металл", "Вода"
            };

            int index = ((year - 4) % 10) / 2;

            return elements[index];
        }


        // Описание животного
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


        // Описание природной стихии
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


        // Сложение цифр числа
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


        // Приведение числа к одной цифре
        private int ReduceNumber(int number)
        {
            while (number > 9)
            {
                number = SumDigits(number);
            }

            return number;
        }


        // Описание нумерологического числа
        private string GetNumberDescription(int number)
        {
            switch (number)
            {
                case 1: return "Лидерство и самостоятельность";
                case 2: return "Дипломатия и сотрудничество";
                case 3: return "Творчество и общительность";
                case 4: return "Порядок и стабильность";
                case 5: return "Свобода и перемены";
                case 6: return "Забота и ответственность";
                case 7: return "Анализ и саморазвитие";
                case 8: return "Целеустремленность и успех";
                default: return "Гармония и завершение";
            }
        }


        // Событие изменения даты рождения
        private void dateTimePickerBirth_ValueChanged(
            object sender, EventArgs e)
        {
            CalculateAll();
        }
    }
}
