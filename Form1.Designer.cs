namespace WinFormCalculator
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            toolTip1 = new ToolTip(components);
            button55 = new Button();
            button53 = new Button();
            button54 = new Button();
            button57 = new Button();
            button56 = new Button();
            button29 = new Button();
            button31 = new Button();
            button37 = new Button();
            button41 = new Button();
            button25 = new Button();
            button52 = new Button();
            button51 = new Button();
            button50 = new Button();
            button49 = new Button();
            button58 = new Button();
            button24 = new Button();
            button23 = new Button();
            button22 = new Button();
            button21 = new Button();
            button20 = new Button();
            tabPage2 = new TabPage();
            tableLayoutPanel4 = new TableLayoutPanel();
            tableLayoutPanel5 = new TableLayoutPanel();
            button44 = new Button();
            button40 = new Button();
            button35 = new Button();
            button38 = new Button();
            button27 = new Button();
            button32 = new Button();
            button43 = new Button();
            button47 = new Button();
            button39 = new Button();
            button33 = new Button();
            button46 = new Button();
            button42 = new Button();
            button34 = new Button();
            button26 = new Button();
            button28 = new Button();
            button36 = new Button();
            button48 = new Button();
            button45 = new Button();
            button30 = new Button();
            tableLayoutPanel6 = new TableLayoutPanel();
            OP_label_2 = new Label();
            Result_label_2 = new Label();
            Input_label_2 = new Label();
            tabPage1 = new TabPage();
            tableLayoutPanel2 = new TableLayoutPanel();
            tableLayoutPanel1 = new TableLayoutPanel();
            button11 = new Button();
            button12 = new Button();
            button10 = new Button();
            button17 = new Button();
            button7 = new Button();
            button18 = new Button();
            button8 = new Button();
            button14 = new Button();
            button9 = new Button();
            button13 = new Button();
            button19 = new Button();
            button15 = new Button();
            button5 = new Button();
            button4 = new Button();
            button16 = new Button();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button6 = new Button();
            tableLayoutPanel3 = new TableLayoutPanel();
            OP_label = new Label();
            Result_lable = new Label();
            Input_label = new Label();
            tabControl1 = new TabControl();
            tabPage2.SuspendLayout();
            tableLayoutPanel4.SuspendLayout();
            tableLayoutPanel5.SuspendLayout();
            tableLayoutPanel6.SuspendLayout();
            tabPage1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            tableLayoutPanel3.SuspendLayout();
            tabControl1.SuspendLayout();
            SuspendLayout();
            // 
            // button55
            // 
            button55.Dock = DockStyle.Fill;
            button55.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            button55.Location = new Point(113, 304);
            button55.Margin = new Padding(10);
            button55.Name = "button55";
            button55.Size = new Size(83, 78);
            button55.TabIndex = 30;
            button55.Tag = "fact";
            button55.Text = "x!";
            toolTip1.SetToolTip(button55, "Вычисляет факториал из ввода");
            button55.UseVisualStyleBackColor = true;
            button55.Click += FUNC_Button;
            // 
            // button53
            // 
            button53.Dock = DockStyle.Fill;
            button53.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            button53.Location = new Point(10, 402);
            button53.Margin = new Padding(10);
            button53.Name = "button53";
            button53.Size = new Size(83, 80);
            button53.TabIndex = 28;
            button53.Tag = "lg";
            button53.Text = "lg x";
            toolTip1.SetToolTip(button53, "Вычисляет десятичный логарифм из ввода");
            button53.UseVisualStyleBackColor = true;
            button53.Click += FUNC_Button;
            // 
            // button54
            // 
            button54.Dock = DockStyle.Fill;
            button54.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            button54.Location = new Point(113, 206);
            button54.Margin = new Padding(10);
            button54.Name = "button54";
            button54.Size = new Size(83, 78);
            button54.TabIndex = 29;
            button54.Tag = "sqrt";
            button54.Text = "√x";
            toolTip1.SetToolTip(button54, "Вычисляет корень из ввода");
            button54.UseVisualStyleBackColor = true;
            button54.Click += FUNC_Button;
            // 
            // button57
            // 
            button57.Dock = DockStyle.Fill;
            button57.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            button57.Location = new Point(113, 108);
            button57.Margin = new Padding(10);
            button57.Name = "button57";
            button57.Size = new Size(83, 78);
            button57.TabIndex = 32;
            button57.Tag = "^";
            button57.Text = "xⁿ";
            toolTip1.SetToolTip(button57, "Возводит результат в степень ввода");
            button57.UseVisualStyleBackColor = true;
            button57.Click += OP_Button;
            // 
            // button56
            // 
            button56.Dock = DockStyle.Fill;
            button56.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            button56.Location = new Point(113, 10);
            button56.Margin = new Padding(10);
            button56.Name = "button56";
            button56.Size = new Size(83, 78);
            button56.TabIndex = 31;
            button56.Tag = "power2";
            button56.Text = "x²";
            toolTip1.SetToolTip(button56, "Возводит ввод во 2 степень");
            button56.UseVisualStyleBackColor = true;
            button56.Click += FUNC_Button;
            // 
            // button29
            // 
            button29.Dock = DockStyle.Fill;
            button29.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            button29.Location = new Point(628, 402);
            button29.Margin = new Padding(10);
            button29.Name = "button29";
            button29.Size = new Size(86, 80);
            button29.TabIndex = 22;
            button29.Text = "M-";
            toolTip1.SetToolTip(button29, "Вычесть ввод из памяти");
            button29.UseVisualStyleBackColor = true;
            button29.Click += MEM_SUBTRACT_Button;
            // 
            // button31
            // 
            button31.Dock = DockStyle.Fill;
            button31.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            button31.Location = new Point(628, 304);
            button31.Margin = new Padding(10);
            button31.Name = "button31";
            button31.Size = new Size(86, 78);
            button31.TabIndex = 21;
            button31.Text = "M+";
            toolTip1.SetToolTip(button31, "Прибавить ввод к памяти");
            button31.UseVisualStyleBackColor = true;
            button31.Click += MEM_ADD_Button;
            // 
            // button37
            // 
            button37.Dock = DockStyle.Fill;
            button37.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            button37.Location = new Point(628, 206);
            button37.Margin = new Padding(10);
            button37.Name = "button37";
            button37.Size = new Size(86, 78);
            button37.TabIndex = 20;
            button37.Text = "MR";
            toolTip1.SetToolTip(button37, "Прочитать память");
            button37.UseVisualStyleBackColor = true;
            button37.Click += MEM_READ_Button;
            // 
            // button41
            // 
            button41.Dock = DockStyle.Fill;
            button41.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            button41.Location = new Point(628, 108);
            button41.Margin = new Padding(10);
            button41.Name = "button41";
            button41.Size = new Size(86, 78);
            button41.TabIndex = 19;
            button41.Text = "MS";
            toolTip1.SetToolTip(button41, "Записать в память");
            button41.UseVisualStyleBackColor = true;
            button41.Click += MEM_SET_Button;
            // 
            // button25
            // 
            button25.Dock = DockStyle.Fill;
            button25.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            button25.Location = new Point(628, 10);
            button25.Margin = new Padding(10);
            button25.Name = "button25";
            button25.Size = new Size(86, 78);
            button25.TabIndex = 23;
            button25.Text = "MC";
            toolTip1.SetToolTip(button25, "Очистить память");
            button25.UseVisualStyleBackColor = true;
            button25.Click += MEM_CLEAR_Button;
            // 
            // button52
            // 
            button52.Dock = DockStyle.Fill;
            button52.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            button52.Location = new Point(10, 304);
            button52.Margin = new Padding(10);
            button52.Name = "button52";
            button52.Size = new Size(83, 78);
            button52.TabIndex = 27;
            button52.Tag = "tg";
            button52.Text = "tg x";
            toolTip1.SetToolTip(button52, "Вычисляет тангенс из ввода (Требуются градусы)");
            button52.UseVisualStyleBackColor = true;
            button52.Click += FUNC_Button;
            // 
            // button51
            // 
            button51.Dock = DockStyle.Fill;
            button51.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            button51.Location = new Point(10, 206);
            button51.Margin = new Padding(10);
            button51.Name = "button51";
            button51.Size = new Size(83, 78);
            button51.TabIndex = 26;
            button51.Tag = "cos";
            button51.Text = "cos x";
            toolTip1.SetToolTip(button51, "Вычисляет косинус из ввода (Требуются градусы)");
            button51.UseVisualStyleBackColor = true;
            button51.Click += FUNC_Button;
            // 
            // button50
            // 
            button50.Dock = DockStyle.Fill;
            button50.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            button50.Location = new Point(10, 108);
            button50.Margin = new Padding(10);
            button50.Name = "button50";
            button50.Size = new Size(83, 78);
            button50.TabIndex = 25;
            button50.Tag = "sin";
            button50.Text = "sin x";
            toolTip1.SetToolTip(button50, "Вычисляет синус из ввода (Требуются градусы)");
            button50.UseVisualStyleBackColor = true;
            button50.Click += FUNC_Button;
            // 
            // button49
            // 
            button49.Dock = DockStyle.Fill;
            button49.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            button49.Location = new Point(10, 10);
            button49.Margin = new Padding(10);
            button49.Name = "button49";
            button49.Size = new Size(83, 78);
            button49.TabIndex = 24;
            button49.Text = "π";
            toolTip1.SetToolTip(button49, "Вставляет число π в поле ввода");
            button49.UseVisualStyleBackColor = true;
            button49.Click += Pi_Button;
            // 
            // button58
            // 
            button58.Dock = DockStyle.Fill;
            button58.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            button58.Location = new Point(113, 402);
            button58.Margin = new Padding(10);
            button58.Name = "button58";
            button58.Size = new Size(83, 80);
            button58.TabIndex = 33;
            button58.Tag = "ln";
            button58.Text = "ln x";
            toolTip1.SetToolTip(button58, "Вычисляет натуральный логарифм из ввода");
            button58.UseVisualStyleBackColor = true;
            button58.Click += FUNC_Button;
            // 
            // button24
            // 
            button24.Dock = DockStyle.Fill;
            button24.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            button24.Location = new Point(10, 108);
            button24.Margin = new Padding(10);
            button24.Name = "button24";
            button24.Size = new Size(124, 78);
            button24.TabIndex = 19;
            button24.Text = "MS";
            toolTip1.SetToolTip(button24, "Записать в память");
            button24.UseVisualStyleBackColor = true;
            button24.Click += MEM_SET_Button;
            // 
            // button23
            // 
            button23.Dock = DockStyle.Fill;
            button23.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            button23.Location = new Point(10, 206);
            button23.Margin = new Padding(10);
            button23.Name = "button23";
            button23.Size = new Size(124, 78);
            button23.TabIndex = 20;
            button23.Text = "MR";
            toolTip1.SetToolTip(button23, "Прочитать память");
            button23.UseVisualStyleBackColor = true;
            button23.Click += MEM_READ_Button;
            // 
            // button22
            // 
            button22.Dock = DockStyle.Fill;
            button22.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            button22.Location = new Point(10, 304);
            button22.Margin = new Padding(10);
            button22.Name = "button22";
            button22.Size = new Size(124, 78);
            button22.TabIndex = 21;
            button22.Text = "M+";
            toolTip1.SetToolTip(button22, "Прибавить ввод к памяти");
            button22.UseVisualStyleBackColor = true;
            button22.Click += MEM_ADD_Button;
            // 
            // button21
            // 
            button21.Dock = DockStyle.Fill;
            button21.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            button21.Location = new Point(10, 402);
            button21.Margin = new Padding(10);
            button21.Name = "button21";
            button21.Size = new Size(124, 80);
            button21.TabIndex = 22;
            button21.Text = "M-";
            toolTip1.SetToolTip(button21, "Вычесть ввод из памяти");
            button21.UseVisualStyleBackColor = true;
            button21.Click += MEM_SUBTRACT_Button;
            // 
            // button20
            // 
            button20.Dock = DockStyle.Fill;
            button20.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            button20.Location = new Point(10, 10);
            button20.Margin = new Padding(10);
            button20.Name = "button20";
            button20.Size = new Size(124, 78);
            button20.TabIndex = 23;
            button20.Text = "MC";
            toolTip1.SetToolTip(button20, "Очистить память");
            button20.UseVisualStyleBackColor = true;
            button20.Click += MEM_CLEAR_Button;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(tableLayoutPanel4);
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(736, 632);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Инженерный";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel4
            // 
            tableLayoutPanel4.ColumnCount = 1;
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel4.Controls.Add(tableLayoutPanel5, 0, 1);
            tableLayoutPanel4.Controls.Add(tableLayoutPanel6, 0, 0);
            tableLayoutPanel4.Dock = DockStyle.Fill;
            tableLayoutPanel4.Location = new Point(3, 3);
            tableLayoutPanel4.Name = "tableLayoutPanel4";
            tableLayoutPanel4.RowCount = 2;
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 20.60606F));
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 79.3939362F));
            tableLayoutPanel4.Size = new Size(730, 626);
            tableLayoutPanel4.TabIndex = 26;
            // 
            // tableLayoutPanel5
            // 
            tableLayoutPanel5.ColumnCount = 7;
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.28531F));
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.2853069F));
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.2853069F));
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.2853069F));
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.2853069F));
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.2853069F));
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.2881641F));
            tableLayoutPanel5.Controls.Add(button58, 0, 4);
            tableLayoutPanel5.Controls.Add(button49, 0, 0);
            tableLayoutPanel5.Controls.Add(button50, 0, 1);
            tableLayoutPanel5.Controls.Add(button51, 0, 2);
            tableLayoutPanel5.Controls.Add(button52, 0, 3);
            tableLayoutPanel5.Controls.Add(button25, 6, 0);
            tableLayoutPanel5.Controls.Add(button41, 6, 1);
            tableLayoutPanel5.Controls.Add(button37, 6, 2);
            tableLayoutPanel5.Controls.Add(button31, 6, 3);
            tableLayoutPanel5.Controls.Add(button29, 6, 4);
            tableLayoutPanel5.Controls.Add(button44, 5, 0);
            tableLayoutPanel5.Controls.Add(button40, 5, 1);
            tableLayoutPanel5.Controls.Add(button35, 5, 2);
            tableLayoutPanel5.Controls.Add(button38, 5, 3);
            tableLayoutPanel5.Controls.Add(button27, 4, 4);
            tableLayoutPanel5.Controls.Add(button32, 4, 3);
            tableLayoutPanel5.Controls.Add(button43, 4, 2);
            tableLayoutPanel5.Controls.Add(button47, 4, 1);
            tableLayoutPanel5.Controls.Add(button39, 4, 0);
            tableLayoutPanel5.Controls.Add(button33, 3, 0);
            tableLayoutPanel5.Controls.Add(button46, 3, 1);
            tableLayoutPanel5.Controls.Add(button42, 3, 2);
            tableLayoutPanel5.Controls.Add(button34, 3, 3);
            tableLayoutPanel5.Controls.Add(button26, 3, 4);
            tableLayoutPanel5.Controls.Add(button28, 2, 4);
            tableLayoutPanel5.Controls.Add(button36, 2, 3);
            tableLayoutPanel5.Controls.Add(button48, 2, 2);
            tableLayoutPanel5.Controls.Add(button45, 2, 1);
            tableLayoutPanel5.Controls.Add(button30, 2, 0);
            tableLayoutPanel5.Controls.Add(button56, 1, 0);
            tableLayoutPanel5.Controls.Add(button57, 1, 1);
            tableLayoutPanel5.Controls.Add(button54, 1, 2);
            tableLayoutPanel5.Controls.Add(button53, 0, 4);
            tableLayoutPanel5.Controls.Add(button55, 1, 3);
            tableLayoutPanel5.Dock = DockStyle.Fill;
            tableLayoutPanel5.Location = new Point(3, 131);
            tableLayoutPanel5.Name = "tableLayoutPanel5";
            tableLayoutPanel5.RowCount = 5;
            tableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel5.Size = new Size(724, 492);
            tableLayoutPanel5.TabIndex = 24;
            // 
            // button44
            // 
            button44.Dock = DockStyle.Fill;
            button44.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            button44.Location = new Point(525, 10);
            button44.Margin = new Padding(10);
            button44.Name = "button44";
            button44.Size = new Size(83, 78);
            button44.TabIndex = 15;
            button44.Tag = "/";
            button44.Text = "/";
            button44.UseVisualStyleBackColor = true;
            button44.Click += OP_Button;
            // 
            // button40
            // 
            button40.Dock = DockStyle.Fill;
            button40.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            button40.Location = new Point(525, 108);
            button40.Margin = new Padding(10);
            button40.Name = "button40";
            button40.Size = new Size(83, 78);
            button40.TabIndex = 14;
            button40.Tag = "*";
            button40.Text = "*";
            button40.UseVisualStyleBackColor = true;
            button40.Click += OP_Button;
            // 
            // button35
            // 
            button35.Dock = DockStyle.Fill;
            button35.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            button35.Location = new Point(525, 206);
            button35.Margin = new Padding(10);
            button35.Name = "button35";
            button35.Size = new Size(83, 78);
            button35.TabIndex = 13;
            button35.Tag = "-";
            button35.Text = "-";
            button35.UseVisualStyleBackColor = true;
            button35.Click += OP_Button;
            // 
            // button38
            // 
            button38.Dock = DockStyle.Fill;
            button38.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            button38.Location = new Point(525, 304);
            button38.Margin = new Padding(10);
            button38.Name = "button38";
            button38.Size = new Size(83, 78);
            button38.TabIndex = 12;
            button38.Tag = "+";
            button38.Text = "+";
            button38.UseVisualStyleBackColor = true;
            button38.Click += OP_Button;
            // 
            // button27
            // 
            tableLayoutPanel5.SetColumnSpan(button27, 2);
            button27.Dock = DockStyle.Fill;
            button27.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            button27.Location = new Point(422, 402);
            button27.Margin = new Padding(10);
            button27.Name = "button27";
            button27.Size = new Size(186, 80);
            button27.TabIndex = 11;
            button27.Text = "=";
            button27.UseVisualStyleBackColor = true;
            button27.Click += EQ_Button;
            // 
            // button32
            // 
            button32.Dock = DockStyle.Fill;
            button32.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            button32.Location = new Point(422, 304);
            button32.Margin = new Padding(10);
            button32.Name = "button32";
            button32.Size = new Size(83, 78);
            button32.TabIndex = 8;
            button32.Text = "3";
            button32.UseVisualStyleBackColor = true;
            button32.Click += Number_Button;
            // 
            // button43
            // 
            button43.Dock = DockStyle.Fill;
            button43.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            button43.Location = new Point(422, 206);
            button43.Margin = new Padding(10);
            button43.Name = "button43";
            button43.Size = new Size(83, 78);
            button43.TabIndex = 5;
            button43.Text = "6";
            button43.UseVisualStyleBackColor = true;
            button43.Click += Number_Button;
            // 
            // button47
            // 
            button47.Dock = DockStyle.Fill;
            button47.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            button47.Location = new Point(422, 108);
            button47.Margin = new Padding(10);
            button47.Name = "button47";
            button47.Size = new Size(83, 78);
            button47.TabIndex = 2;
            button47.Text = "9";
            button47.UseVisualStyleBackColor = true;
            button47.Click += Number_Button;
            // 
            // button39
            // 
            button39.Dock = DockStyle.Fill;
            button39.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            button39.Location = new Point(422, 10);
            button39.Margin = new Padding(10);
            button39.Name = "button39";
            button39.Size = new Size(83, 78);
            button39.TabIndex = 18;
            button39.Text = "+/-";
            button39.UseVisualStyleBackColor = true;
            button39.Click += SWITCH_Button;
            // 
            // button33
            // 
            button33.Dock = DockStyle.Fill;
            button33.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            button33.Location = new Point(319, 10);
            button33.Margin = new Padding(10);
            button33.Name = "button33";
            button33.Size = new Size(83, 78);
            button33.TabIndex = 17;
            button33.Text = "del";
            button33.UseVisualStyleBackColor = true;
            button33.Click += DELETE_Button;
            // 
            // button46
            // 
            button46.Dock = DockStyle.Fill;
            button46.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            button46.Location = new Point(319, 108);
            button46.Margin = new Padding(10);
            button46.Name = "button46";
            button46.Size = new Size(83, 78);
            button46.TabIndex = 1;
            button46.Text = "8";
            button46.UseVisualStyleBackColor = true;
            button46.Click += Number_Button;
            // 
            // button42
            // 
            button42.Dock = DockStyle.Fill;
            button42.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            button42.Location = new Point(319, 206);
            button42.Margin = new Padding(10);
            button42.Name = "button42";
            button42.Size = new Size(83, 78);
            button42.TabIndex = 4;
            button42.Text = "5";
            button42.UseVisualStyleBackColor = true;
            button42.Click += Number_Button;
            // 
            // button34
            // 
            button34.Dock = DockStyle.Fill;
            button34.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            button34.Location = new Point(319, 304);
            button34.Margin = new Padding(10);
            button34.Name = "button34";
            button34.Size = new Size(83, 78);
            button34.TabIndex = 7;
            button34.Text = "2";
            button34.UseVisualStyleBackColor = true;
            button34.Click += Number_Button;
            // 
            // button26
            // 
            button26.Dock = DockStyle.Fill;
            button26.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            button26.Location = new Point(319, 402);
            button26.Margin = new Padding(10);
            button26.Name = "button26";
            button26.Size = new Size(83, 80);
            button26.TabIndex = 10;
            button26.Text = ".";
            button26.UseVisualStyleBackColor = true;
            button26.Click += DOT_Button;
            // 
            // button28
            // 
            button28.Dock = DockStyle.Fill;
            button28.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            button28.Location = new Point(216, 402);
            button28.Margin = new Padding(10);
            button28.Name = "button28";
            button28.Size = new Size(83, 80);
            button28.TabIndex = 9;
            button28.Text = "0";
            button28.UseVisualStyleBackColor = true;
            button28.Click += Number_Button;
            // 
            // button36
            // 
            button36.Dock = DockStyle.Fill;
            button36.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            button36.Location = new Point(216, 304);
            button36.Margin = new Padding(10);
            button36.Name = "button36";
            button36.Size = new Size(83, 78);
            button36.TabIndex = 6;
            button36.Text = "1";
            button36.UseVisualStyleBackColor = true;
            button36.Click += Number_Button;
            // 
            // button48
            // 
            button48.Dock = DockStyle.Fill;
            button48.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            button48.Location = new Point(216, 206);
            button48.Margin = new Padding(10);
            button48.Name = "button48";
            button48.Size = new Size(83, 78);
            button48.TabIndex = 3;
            button48.Text = "4";
            button48.UseVisualStyleBackColor = true;
            button48.Click += Number_Button;
            // 
            // button45
            // 
            button45.Dock = DockStyle.Fill;
            button45.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            button45.Location = new Point(216, 108);
            button45.Margin = new Padding(10);
            button45.Name = "button45";
            button45.Size = new Size(83, 78);
            button45.TabIndex = 0;
            button45.Text = "7";
            button45.UseVisualStyleBackColor = true;
            button45.Click += Number_Button;
            // 
            // button30
            // 
            button30.Dock = DockStyle.Fill;
            button30.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            button30.Location = new Point(216, 10);
            button30.Margin = new Padding(10);
            button30.Name = "button30";
            button30.Size = new Size(83, 78);
            button30.TabIndex = 16;
            button30.Text = "AC";
            button30.UseVisualStyleBackColor = true;
            button30.Click += CLEAR_Button;
            // 
            // tableLayoutPanel6
            // 
            tableLayoutPanel6.ColumnCount = 2;
            tableLayoutPanel6.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel6.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 80F));
            tableLayoutPanel6.Controls.Add(OP_label_2, 0, 0);
            tableLayoutPanel6.Controls.Add(Result_label_2, 1, 0);
            tableLayoutPanel6.Controls.Add(Input_label_2, 1, 1);
            tableLayoutPanel6.Dock = DockStyle.Fill;
            tableLayoutPanel6.Location = new Point(3, 3);
            tableLayoutPanel6.Name = "tableLayoutPanel6";
            tableLayoutPanel6.RowCount = 2;
            tableLayoutPanel6.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel6.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel6.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel6.Size = new Size(724, 122);
            tableLayoutPanel6.TabIndex = 25;
            // 
            // OP_label_2
            // 
            OP_label_2.Anchor = AnchorStyles.None;
            OP_label_2.AutoSize = true;
            OP_label_2.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point);
            OP_label_2.Location = new Point(54, 42);
            OP_label_2.Name = "OP_label_2";
            tableLayoutPanel6.SetRowSpan(OP_label_2, 2);
            OP_label_2.Size = new Size(36, 37);
            OP_label_2.TabIndex = 0;
            OP_label_2.Text = "+";
            OP_label_2.TextChanged += Change_lable;
            // 
            // Result_label_2
            // 
            Result_label_2.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            Result_label_2.AutoSize = true;
            Result_label_2.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            Result_label_2.Location = new Point(147, 36);
            Result_label_2.Name = "Result_label_2";
            Result_label_2.Size = new Size(0, 25);
            Result_label_2.TabIndex = 2;
            Result_label_2.TextChanged += Change_lable;
            // 
            // Input_label_2
            // 
            Input_label_2.AutoSize = true;
            Input_label_2.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            Input_label_2.Location = new Point(147, 61);
            Input_label_2.Name = "Input_label_2";
            Input_label_2.Size = new Size(23, 25);
            Input_label_2.TabIndex = 1;
            Input_label_2.Text = "0";
            Input_label_2.TextChanged += Change_lable;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(tableLayoutPanel2);
            tabPage1.Location = new Point(4, 24);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(736, 632);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Классический";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 1;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Controls.Add(tableLayoutPanel1, 0, 1);
            tableLayoutPanel2.Controls.Add(tableLayoutPanel3, 0, 0);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(3, 3);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 2;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 20.60606F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 79.3939362F));
            tableLayoutPanel2.Size = new Size(730, 626);
            tableLayoutPanel2.TabIndex = 25;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 5;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.Controls.Add(button20, 0, 0);
            tableLayoutPanel1.Controls.Add(button11, 2, 4);
            tableLayoutPanel1.Controls.Add(button12, 3, 4);
            tableLayoutPanel1.Controls.Add(button10, 1, 4);
            tableLayoutPanel1.Controls.Add(button21, 0, 4);
            tableLayoutPanel1.Controls.Add(button17, 1, 0);
            tableLayoutPanel1.Controls.Add(button22, 0, 3);
            tableLayoutPanel1.Controls.Add(button7, 3, 3);
            tableLayoutPanel1.Controls.Add(button18, 2, 0);
            tableLayoutPanel1.Controls.Add(button8, 2, 3);
            tableLayoutPanel1.Controls.Add(button14, 4, 2);
            tableLayoutPanel1.Controls.Add(button9, 1, 3);
            tableLayoutPanel1.Controls.Add(button23, 0, 2);
            tableLayoutPanel1.Controls.Add(button13, 4, 3);
            tableLayoutPanel1.Controls.Add(button19, 3, 0);
            tableLayoutPanel1.Controls.Add(button15, 4, 1);
            tableLayoutPanel1.Controls.Add(button24, 0, 1);
            tableLayoutPanel1.Controls.Add(button5, 2, 2);
            tableLayoutPanel1.Controls.Add(button4, 3, 2);
            tableLayoutPanel1.Controls.Add(button16, 4, 0);
            tableLayoutPanel1.Controls.Add(button1, 1, 1);
            tableLayoutPanel1.Controls.Add(button2, 2, 1);
            tableLayoutPanel1.Controls.Add(button3, 3, 1);
            tableLayoutPanel1.Controls.Add(button6, 1, 2);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(3, 131);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 5;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.Size = new Size(724, 492);
            tableLayoutPanel1.TabIndex = 24;
            // 
            // button11
            // 
            button11.Dock = DockStyle.Fill;
            button11.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            button11.Location = new Point(298, 402);
            button11.Margin = new Padding(10);
            button11.Name = "button11";
            button11.Size = new Size(124, 80);
            button11.TabIndex = 10;
            button11.Text = ".";
            button11.UseVisualStyleBackColor = true;
            button11.Click += DOT_Button;
            // 
            // button12
            // 
            tableLayoutPanel1.SetColumnSpan(button12, 2);
            button12.Dock = DockStyle.Fill;
            button12.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            button12.Location = new Point(442, 402);
            button12.Margin = new Padding(10);
            button12.Name = "button12";
            button12.Size = new Size(272, 80);
            button12.TabIndex = 11;
            button12.Text = "=";
            button12.UseVisualStyleBackColor = true;
            button12.Click += EQ_Button;
            // 
            // button10
            // 
            button10.Dock = DockStyle.Fill;
            button10.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            button10.Location = new Point(154, 402);
            button10.Margin = new Padding(10);
            button10.Name = "button10";
            button10.Size = new Size(124, 80);
            button10.TabIndex = 9;
            button10.Text = "0";
            button10.UseVisualStyleBackColor = true;
            button10.Click += Number_Button;
            // 
            // button17
            // 
            button17.Dock = DockStyle.Fill;
            button17.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            button17.Location = new Point(154, 10);
            button17.Margin = new Padding(10);
            button17.Name = "button17";
            button17.Size = new Size(124, 78);
            button17.TabIndex = 16;
            button17.Text = "AC";
            button17.UseVisualStyleBackColor = true;
            button17.Click += CLEAR_Button;
            // 
            // button7
            // 
            button7.Dock = DockStyle.Fill;
            button7.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            button7.Location = new Point(442, 304);
            button7.Margin = new Padding(10);
            button7.Name = "button7";
            button7.Size = new Size(124, 78);
            button7.TabIndex = 8;
            button7.Text = "3";
            button7.UseVisualStyleBackColor = true;
            button7.Click += Number_Button;
            // 
            // button18
            // 
            button18.Dock = DockStyle.Fill;
            button18.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            button18.Location = new Point(298, 10);
            button18.Margin = new Padding(10);
            button18.Name = "button18";
            button18.Size = new Size(124, 78);
            button18.TabIndex = 17;
            button18.Text = "del";
            button18.UseVisualStyleBackColor = true;
            button18.Click += DELETE_Button;
            // 
            // button8
            // 
            button8.Dock = DockStyle.Fill;
            button8.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            button8.Location = new Point(298, 304);
            button8.Margin = new Padding(10);
            button8.Name = "button8";
            button8.Size = new Size(124, 78);
            button8.TabIndex = 7;
            button8.Text = "2";
            button8.UseVisualStyleBackColor = true;
            button8.Click += Number_Button;
            // 
            // button14
            // 
            button14.Dock = DockStyle.Fill;
            button14.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            button14.Location = new Point(586, 206);
            button14.Margin = new Padding(10);
            button14.Name = "button14";
            button14.Size = new Size(128, 78);
            button14.TabIndex = 13;
            button14.Tag = "-";
            button14.Text = "-";
            button14.UseVisualStyleBackColor = true;
            button14.Click += OP_Button;
            // 
            // button9
            // 
            button9.Dock = DockStyle.Fill;
            button9.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            button9.Location = new Point(154, 304);
            button9.Margin = new Padding(10);
            button9.Name = "button9";
            button9.Size = new Size(124, 78);
            button9.TabIndex = 6;
            button9.Text = "1";
            button9.UseVisualStyleBackColor = true;
            button9.Click += Number_Button;
            // 
            // button13
            // 
            button13.Dock = DockStyle.Fill;
            button13.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            button13.Location = new Point(586, 304);
            button13.Margin = new Padding(10);
            button13.Name = "button13";
            button13.Size = new Size(128, 78);
            button13.TabIndex = 12;
            button13.Tag = "+";
            button13.Text = "+";
            button13.UseVisualStyleBackColor = true;
            button13.Click += OP_Button;
            // 
            // button19
            // 
            button19.Dock = DockStyle.Fill;
            button19.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            button19.Location = new Point(442, 10);
            button19.Margin = new Padding(10);
            button19.Name = "button19";
            button19.Size = new Size(124, 78);
            button19.TabIndex = 18;
            button19.Text = "+/-";
            button19.UseVisualStyleBackColor = true;
            button19.Click += SWITCH_Button;
            // 
            // button15
            // 
            button15.Dock = DockStyle.Fill;
            button15.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            button15.Location = new Point(586, 108);
            button15.Margin = new Padding(10);
            button15.Name = "button15";
            button15.Size = new Size(128, 78);
            button15.TabIndex = 14;
            button15.Tag = "*";
            button15.Text = "*";
            button15.UseVisualStyleBackColor = true;
            button15.Click += OP_Button;
            // 
            // button5
            // 
            button5.Dock = DockStyle.Fill;
            button5.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            button5.Location = new Point(298, 206);
            button5.Margin = new Padding(10);
            button5.Name = "button5";
            button5.Size = new Size(124, 78);
            button5.TabIndex = 4;
            button5.Text = "5";
            button5.UseVisualStyleBackColor = true;
            button5.Click += Number_Button;
            // 
            // button4
            // 
            button4.Dock = DockStyle.Fill;
            button4.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            button4.Location = new Point(442, 206);
            button4.Margin = new Padding(10);
            button4.Name = "button4";
            button4.Size = new Size(124, 78);
            button4.TabIndex = 5;
            button4.Text = "6";
            button4.UseVisualStyleBackColor = true;
            button4.Click += Number_Button;
            // 
            // button16
            // 
            button16.Dock = DockStyle.Fill;
            button16.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            button16.Location = new Point(586, 10);
            button16.Margin = new Padding(10);
            button16.Name = "button16";
            button16.Size = new Size(128, 78);
            button16.TabIndex = 15;
            button16.Tag = "/";
            button16.Text = "/";
            button16.UseVisualStyleBackColor = true;
            button16.Click += OP_Button;
            // 
            // button1
            // 
            button1.Dock = DockStyle.Fill;
            button1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            button1.Location = new Point(154, 108);
            button1.Margin = new Padding(10);
            button1.Name = "button1";
            button1.Size = new Size(124, 78);
            button1.TabIndex = 0;
            button1.Text = "7";
            button1.UseVisualStyleBackColor = true;
            button1.Click += Number_Button;
            // 
            // button2
            // 
            button2.Dock = DockStyle.Fill;
            button2.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            button2.Location = new Point(298, 108);
            button2.Margin = new Padding(10);
            button2.Name = "button2";
            button2.Size = new Size(124, 78);
            button2.TabIndex = 1;
            button2.Text = "8";
            button2.UseVisualStyleBackColor = true;
            button2.Click += Number_Button;
            // 
            // button3
            // 
            button3.Dock = DockStyle.Fill;
            button3.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            button3.Location = new Point(442, 108);
            button3.Margin = new Padding(10);
            button3.Name = "button3";
            button3.Size = new Size(124, 78);
            button3.TabIndex = 2;
            button3.Text = "9";
            button3.UseVisualStyleBackColor = true;
            button3.Click += Number_Button;
            // 
            // button6
            // 
            button6.Dock = DockStyle.Fill;
            button6.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            button6.Location = new Point(154, 206);
            button6.Margin = new Padding(10);
            button6.Name = "button6";
            button6.Size = new Size(124, 78);
            button6.TabIndex = 3;
            button6.Text = "4";
            button6.UseVisualStyleBackColor = true;
            button6.Click += Number_Button;
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.ColumnCount = 2;
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 80F));
            tableLayoutPanel3.Controls.Add(OP_label, 0, 0);
            tableLayoutPanel3.Controls.Add(Result_lable, 1, 0);
            tableLayoutPanel3.Controls.Add(Input_label, 1, 1);
            tableLayoutPanel3.Dock = DockStyle.Fill;
            tableLayoutPanel3.Location = new Point(3, 3);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 2;
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel3.Size = new Size(724, 122);
            tableLayoutPanel3.TabIndex = 25;
            // 
            // OP_label
            // 
            OP_label.Anchor = AnchorStyles.None;
            OP_label.AutoSize = true;
            OP_label.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point);
            OP_label.Location = new Point(54, 42);
            OP_label.Name = "OP_label";
            tableLayoutPanel3.SetRowSpan(OP_label, 2);
            OP_label.Size = new Size(36, 37);
            OP_label.TabIndex = 0;
            OP_label.Text = "+";
            OP_label.TextChanged += Change_lable;
            // 
            // Result_lable
            // 
            Result_lable.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            Result_lable.AutoSize = true;
            Result_lable.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            Result_lable.Location = new Point(147, 36);
            Result_lable.Name = "Result_lable";
            Result_lable.Size = new Size(0, 25);
            Result_lable.TabIndex = 2;
            Result_lable.TextChanged += Change_lable;
            // 
            // Input_label
            // 
            Input_label.AutoSize = true;
            Input_label.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            Input_label.Location = new Point(147, 61);
            Input_label.Name = "Input_label";
            Input_label.Size = new Size(23, 25);
            Input_label.TabIndex = 1;
            Input_label.Text = "0";
            Input_label.TextChanged += Change_lable;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(744, 660);
            tabControl1.TabIndex = 26;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(744, 660);
            Controls.Add(tabControl1);
            Name = "Form1";
            ShowIcon = false;
            Text = "Калькулятор";
            tabPage2.ResumeLayout(false);
            tableLayoutPanel4.ResumeLayout(false);
            tableLayoutPanel5.ResumeLayout(false);
            tableLayoutPanel6.ResumeLayout(false);
            tableLayoutPanel6.PerformLayout();
            tabPage1.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel3.ResumeLayout(false);
            tableLayoutPanel3.PerformLayout();
            tabControl1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private ToolTip toolTip1;
        private TabPage tabPage2;
        private TableLayoutPanel tableLayoutPanel4;
        private TableLayoutPanel tableLayoutPanel5;
        private Button button58;
        private Button button49;
        private Button button50;
        private Button button51;
        private Button button52;
        private Button button25;
        private Button button41;
        private Button button37;
        private Button button31;
        private Button button29;
        private Button button44;
        private Button button40;
        private Button button35;
        private Button button38;
        private Button button27;
        private Button button32;
        private Button button43;
        private Button button47;
        private Button button39;
        private Button button33;
        private Button button46;
        private Button button42;
        private Button button34;
        private Button button26;
        private Button button28;
        private Button button36;
        private Button button48;
        private Button button45;
        private Button button30;
        private Button button56;
        private Button button57;
        private Button button54;
        private Button button53;
        private Button button55;
        private TableLayoutPanel tableLayoutPanel6;
        private Label OP_label_2;
        private TabPage tabPage1;
        private TableLayoutPanel tableLayoutPanel2;
        private TableLayoutPanel tableLayoutPanel1;
        private Button button20;
        private Button button11;
        private Button button12;
        private Button button10;
        private Button button21;
        private Button button17;
        private Button button22;
        private Button button7;
        private Button button18;
        private Button button8;
        private Button button14;
        private Button button9;
        private Button button23;
        private Button button13;
        private Button button19;
        private Button button15;
        private Button button24;
        private Button button5;
        private Button button4;
        private Button button16;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button6;
        private TableLayoutPanel tableLayoutPanel3;
        private Label OP_label;
        private Label Result_lable;
        private Label Input_label;
        private TabControl tabControl1;
        private Label Result_label_2;
        private Label Input_label_2;
    }
}