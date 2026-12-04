using System;
using System.Windows.Forms;

namespace WinFormGladiator
{
    public partial class Form1 : Form
    {
        // Готовность гладиаторов и состояние боя
        bool ready1 = false;
        bool ready2 = false;
        bool fightStarted = false;
        bool fightFinished = false;

        // Не даём удержанию клавиши засчитываться как несколько ударов
        bool wPressed = false;
        bool upPressed = false;

        // Переменные обратного отсчёта
        int countdown = 3;
        bool countdownGoShown = false;

        Random random = new Random();
        System.Windows.Forms.Timer fightTimer = new System.Windows.Forms.Timer();

        // Здоровье гладиаторов
        int health1 = 0;
        int health2 = 0;

        int basedhealth1 = 400;
        int basedhealth2 = 400;

        // Характеристики первого гладиатора
        string name1;
        string weapon1;
        string armor1;

        int minDamage1;
        int maxDamage1;
        int durability1;
        int protection1;

        // Характеристики второго гладиатора
        string name2;
        string weapon2;
        string armor2;

        int minDamage2;
        int maxDamage2;
        int durability2;
        int protection2;

        public Form1()
        {
            InitializeComponent();

            // Позволяет форме получать нажатия клавиш,
            // даже если курсор находится в другом элементе
            this.KeyPreview = true;
            this.KeyDown += Form1_KeyDown;
            this.KeyUp += Form1_KeyUp;

            fightTimer.Interval = 1000;
            fightTimer.Tick += fightTimer_Tick;

            health1 = basedhealth1;
            health1 = basedhealth1;

            labelCountdown.Text = "Боевой журнал";
            labelHPbar1.Text = $"HP: {health1}";
            labelHPbar2.Text = $"HP: {health2}";

            buttonStartFight.Enabled = false;
        }

        private void GetWeapon(int choice, int gladiator)
        {
            if (gladiator == 1)
            {
                if (choice == 0)
                {
                    weapon1 = "Меч";
                    minDamage1 = 25;
                    maxDamage1 = 40;
                }
                else if (choice == 1)
                {
                    weapon1 = "Топор";
                    minDamage1 = 35;
                    maxDamage1 = 55;
                }
                else if (choice == 2)
                {
                    weapon1 = "Копьё";
                    minDamage1 = 15;
                    maxDamage1 = 35;
                }
            }
            else
            {
                if (choice == 0)
                {
                    weapon2 = "Меч";
                    minDamage2 = 25;
                    maxDamage2 = 40;
                }
                else if (choice == 1)
                {
                    weapon2 = "Топор";
                    minDamage2 = 35;
                    maxDamage2 = 55;
                }
                else if (choice == 2)
                {
                    weapon2 = "Копьё";
                    minDamage2 = 15;
                    maxDamage2 = 35;
                }
            }
        }

        private void GetArmor(int choice, int gladiator)
        {
            if (gladiator == 1)
            {
                if (choice == 0)
                {
                    armor1 = "Лёгкая броня";
                    durability1 = 70;
                    protection1 = 15;
                }
                else if (choice == 1)
                {
                    armor1 = "Средняя броня";
                    durability1 = 120;
                    protection1 = 35;
                }
                else if (choice == 2)
                {
                    armor1 = "Тяжёлая броня";
                    durability1 = 180;
                    protection1 = 55;
                }
            }
            else
            {
                if (choice == 0)
                {
                    armor2 = "Лёгкая броня";
                    durability2 = 70;
                    protection2 = 15;
                }
                else if (choice == 1)
                {
                    armor2 = "Средняя броня";
                    durability2 = 120;
                    protection2 = 35;
                }
                else if (choice == 2)
                {
                    armor2 = "Тяжёлая броня";
                    durability2 = 180;
                    protection2 = 55;
                }
            }
        }

        private void CheckReady()
        {
            if (ready1 == true && ready2 == true)
            {
                textBoxBattleLog.Clear();

                textBoxBattleLog.AppendText("========== БОЙ ПРЕДСТОИТ ==========\r\n\r\n");

                textBoxBattleLog.AppendText("ГЛАДИАТОР №1\r\n");
                textBoxBattleLog.AppendText("Имя: " + name1 + "\r\n");
                textBoxBattleLog.AppendText("Оружие: " + weapon1 + "\r\n");
                textBoxBattleLog.AppendText("Урон: " + minDamage1 + "-" + maxDamage1 + "\r\n");
                textBoxBattleLog.AppendText("Броня: " + armor1 + "\r\n");
                textBoxBattleLog.AppendText("Прочность: " + durability1 + "\r\n");
                textBoxBattleLog.AppendText("Защита: " + protection1 + "%\r\n\r\n");

                textBoxBattleLog.AppendText("ГЛАДИАТОР №2\r\n");
                textBoxBattleLog.AppendText("Имя: " + name2 + "\r\n");
                textBoxBattleLog.AppendText("Оружие: " + weapon2 + "\r\n");
                textBoxBattleLog.AppendText("Урон: " + minDamage2 + "-" + maxDamage2 + "\r\n");
                textBoxBattleLog.AppendText("Броня: " + armor2 + "\r\n");
                textBoxBattleLog.AppendText("Прочность: " + durability2 + "\r\n");
                textBoxBattleLog.AppendText("Защита: " + protection2 + "%\r\n\r\n");

                textBoxBattleLog.AppendText("==================================\r\n");
                textBoxBattleLog.AppendText("Оба гладиатора готовы к бою!\r\n");
                textBoxBattleLog.AppendText("Нажмите «Начать бой», чтобы начать.");

                buttonStartFight.Enabled = true;
            }
        }

        private void buttonReady1_Click(object sender, EventArgs e)
        {
            if (textBoxName1.Text.Trim() == "")
            {
                MessageBox.Show("Введите имя гладиатора!");
                return;
            }

            if (comboBoxWeapon1.SelectedIndex == -1 || comboBoxArmor1.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите оружие и броню!");
                comboBoxWeapon1.SelectedIndex = 0;
                comboBoxArmor1.SelectedIndex = 1;
                return;
            }

            name1 = textBoxName1.Text;
            GetWeapon(comboBoxWeapon1.SelectedIndex, 1);
            GetArmor(comboBoxArmor1.SelectedIndex, 1);
            

            ready1 = true;
            buttonReady1.Enabled = false;

            CheckReady();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (textBoxName2.Text.Trim() == "")
            {
                MessageBox.Show("Введите имя гладиатора!");
                return;
            }

            if (comboBoxWeapon2.SelectedIndex == -1 || comboBoxArmor2.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите оружие и броню!");
                comboBoxWeapon2.SelectedIndex = 0;
                comboBoxArmor2.SelectedIndex = 1;
                return;
            }

            name2 = textBoxName2.Text;
            GetWeapon(comboBoxWeapon2.SelectedIndex, 2);
            GetArmor(comboBoxArmor2.SelectedIndex, 2);
            

            ready2 = true;
            buttonReady2.Enabled = false;

            CheckReady();
        }

        private void buttonStartFight_Click(object sender, EventArgs e)
        {
            // После завершения боя эта же кнопка начинает подготовку заново
            if (fightFinished == true)
            {
                ResetFight();
                return;
            }

            if (ready1 == false || ready2 == false)
            {
                MessageBox.Show("Сначала оба гладиатора должны подготовиться к бою!");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Вы действительно хотите начать бой?",
                "Начать бой",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
            {
                return;
            }

            // Восстанавливаем здоровье и прочность брони перед боем
            health1 = 400;
            health2 = 400;
            GetArmor(comboBoxArmor1.SelectedIndex, 1);
            GetArmor(comboBoxArmor2.SelectedIndex, 2);

            UpdateHealthLabels();

            fightStarted = false;
            fightFinished = false;
            wPressed = false;
            upPressed = false;

            countdown = 3;
            countdownGoShown = false;

            textBoxBattleLog.AppendText("\r\n\r\n========== ПОДГОТОВКА К БОЮ ==========\r\n");
            labelCountdown.Text = "Бой начнётся через 3...";
            buttonStartFight.Enabled = false;

            fightTimer.Interval = 1000;
            fightTimer.Start();
        }

        private void fightTimer_Tick(object sender, EventArgs e)
        {
            if (fightFinished == true)
            {
                fightTimer.Stop();
                return;
            }

            // Показываем 2, затем 1. Цифра 3 уже показана при нажатии кнопки
            if (countdown > 0)
            {
                labelCountdown.Text = "Бой начнётся через " + countdown + "...";
                countdown--;
            }
            else if (countdownGoShown == false)
            {
                // Бой начинается одновременно с появлением надписи «БОЙ!»
                labelCountdown.Text = "БОЙ!";
                countdownGoShown = true;
                fightStarted = true;

                textBoxBattleLog.AppendText("\r\n========== БОЙ НАЧАЛСЯ! ==========\r\n");
                textBoxBattleLog.AppendText("W — атакует " + name1 + "\r\n");
                textBoxBattleLog.AppendText("Стрелка вверх — атакует " + name2 + "\r\n\r\n");
                ScrollBattleLog();

                this.Focus();
            }
            else
            {
                // Через секунду после начала боя возвращаем заголовок журнала
                labelCountdown.Text = "Боевой журнал";
                fightTimer.Stop();
                countdownGoShown = false;
            }
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (fightStarted == false || fightFinished == true)
            {
                return;
            }

            // Первый гладиатор атакует клавишей W
            if (e.KeyCode == Keys.W && wPressed == false)
            {
                wPressed = true;
                Attack(1);
                e.SuppressKeyPress = true;
            }

            // Второй гладиатор атакует стрелкой вверх
            if (e.KeyCode == Keys.Up && upPressed == false)
            {
                upPressed = true;
                Attack(2);
                e.SuppressKeyPress = true;
            }
        }

        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.W)
            {
                wPressed = false;
            }

            if (e.KeyCode == Keys.Up)
            {
                upPressed = false;
            }
        }

        private void Attack(int gladiator)
        {
            int rawDamage;
            int damage;
            int protection;
            int targetHealth;

            if (gladiator == 1)
            {
                rawDamage = random.Next(minDamage1, maxDamage1 + 1);

                if (durability2 > 0)
                {
                    protection = protection2;
                }
                else
                {
                    protection = 0;
                }

                damage = rawDamage - (rawDamage * protection / 100);
                durability2 -= rawDamage;
                if (durability2 < 0)
                {
                    durability2 = 0;
                }

                health2 -= damage;
                if (health2 < 0)
                {
                    health2 = 0;
                }

                textBoxBattleLog.AppendText(name1 + " наносит удар: " + rawDamage +
                    " урона. С учётом брони: " + damage + "\r\n");
            }
            else
            {
                rawDamage = random.Next(minDamage2, maxDamage2 + 1);

                if (durability1 > 0)
                {
                    protection = protection1;
                }
                else
                {
                    protection = 0;
                }

                damage = rawDamage - (rawDamage * protection / 100);
                durability1 -= rawDamage;
                if (durability1 < 0)
                {
                    durability1 = 0;
                }

                health1 -= damage;
                if (health1 < 0)
                {
                    health1 = 0;
                }

                textBoxBattleLog.AppendText(name2 + " наносит удар: " + rawDamage +
                    " урона. С учётом брони: " + damage + "\r\n");
            }

            UpdateHealthLabels();
            ScrollBattleLog();

            if (health1 <= 0 || health2 <= 0)
            {
                EndFight();
            }
        }

        private void UpdateHealthLabels()
        {
            if (health1 > 0)
            {
                labelHPbar1.Text = "HP: " + health1;
            }

            if (health2 > 0)
            {
                labelHPbar2.Text = "HP: " + health2;
            }
        }

        private void EndFight()
        {
            fightStarted = false;
            fightFinished = true;
            fightTimer.Stop();

            if (health1 <= 0 && health2 <= 0)
            {
                labelHPbar1.Text = "НИЧЬЯ";
                labelHPbar2.Text = "НИЧЬЯ";
                textBoxBattleLog.AppendText("\r\nБОЙ ОКОНЧЕН! НИЧЬЯ!\r\n");
                MessageBox.Show("Бой закончился ничьёй!", "Результат боя");
            }
            else if (health1 <= 0)
            {
                labelHPbar1.Text = "ПОРАЖЕНИЕ";
                labelHPbar2.Text = "ПОБЕДА";
                textBoxBattleLog.AppendText("\r\nПОБЕДИТЕЛЬ: " + name2 + "!\r\n");
                MessageBox.Show("Победил " + name2 + "!", "Результат боя");
            }
            else
            {
                labelHPbar1.Text = "ПОБЕДА";
                labelHPbar2.Text = "ПОРАЖЕНИЕ";
                textBoxBattleLog.AppendText("\r\nПОБЕДИТЕЛЬ: " + name1 + "!\r\n");
                MessageBox.Show("Победил " + name1 + "!", "Результат боя");
            }

            labelCountdown.Text = "Боевой журнал";
            textBoxBattleLog.AppendText("Нажмите «Начать сначала», чтобы провести новый бой.\r\n");
            ScrollBattleLog();

            buttonStartFight.Text = "Начать сначала";
            buttonStartFight.Enabled = true;
        }

        private void ResetFight()
        {
            fightTimer.Stop();

            ready1 = false;
            ready2 = false;
            fightStarted = false;
            fightFinished = false;

            wPressed = false;
            upPressed = false;

            health1 = 300;
            health2 = 300;

            labelHPbar1.Text = $"HP: {health1}";
            labelHPbar2.Text = $"HP: {health2}";
            labelCountdown.Text = "Боевой журнал";

            textBoxBattleLog.Clear();
            textBoxBattleLog.AppendText("Выберите имя, оружие и броню для обоих гладиаторов.\r\n");

            buttonReady1.Enabled = true;
            buttonReady2.Enabled = true;

            buttonStartFight.Text = "Начать бой";
            buttonStartFight.Enabled = false;

            countdown = 3;
            countdownGoShown = false;
        }

        private void ScrollBattleLog()
        {
            textBoxBattleLog.SelectionStart = textBoxBattleLog.Text.Length;
            textBoxBattleLog.ScrollToCaret();
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
