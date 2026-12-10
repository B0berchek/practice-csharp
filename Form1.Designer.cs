namespace WinFormPizza
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.radioButtonPurplePizza = new System.Windows.Forms.RadioButton();
            this.radioButtonRemnantPizza = new System.Windows.Forms.RadioButton();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.radioButtonAllegory = new System.Windows.Forms.RadioButton();
            this.radioButtonNPizza = new System.Windows.Forms.RadioButton();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.radioButtonHuge = new System.Windows.Forms.RadioButton();
            this.radioButtonBig = new System.Windows.Forms.RadioButton();
            this.radioButtonMiddle = new System.Windows.Forms.RadioButton();
            this.radioButtonSmall = new System.Windows.Forms.RadioButton();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.checkBoxKIDS = new System.Windows.Forms.CheckBox();
            this.checkBoxCockroaches = new System.Windows.Forms.CheckBox();
            this.checkBoxFriedNails = new System.Windows.Forms.CheckBox();
            this.checkBoxFrontalLobe = new System.Windows.Forms.CheckBox();
            this.buttonCalc = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.labelPrice = new System.Windows.Forms.Label();
            this.tableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
            this.label2 = new System.Windows.Forms.Label();
            this.textBoxDiscount = new System.Windows.Forms.TextBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.groupBox1.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            this.tableLayoutPanel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.groupBox4.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.SuspendLayout();
            // 
            // radioButtonPurplePizza
            // 
            this.radioButtonPurplePizza.AutoSize = true;
            this.radioButtonPurplePizza.Location = new System.Drawing.Point(3, 3);
            this.radioButtonPurplePizza.Name = "radioButtonPurplePizza";
            this.radioButtonPurplePizza.Size = new System.Drawing.Size(158, 17);
            this.radioButtonPurplePizza.TabIndex = 0;
            this.radioButtonPurplePizza.TabStop = true;
            this.radioButtonPurplePizza.Text = "Фиолетовая пицца (300р.)";
            this.radioButtonPurplePizza.UseVisualStyleBackColor = true;
            // 
            // radioButtonRemnantPizza
            // 
            this.radioButtonRemnantPizza.AutoSize = true;
            this.radioButtonRemnantPizza.Dock = System.Windows.Forms.DockStyle.Fill;
            this.radioButtonRemnantPizza.Location = new System.Drawing.Point(3, 48);
            this.radioButtonRemnantPizza.Name = "radioButtonRemnantPizza";
            this.radioButtonRemnantPizza.Size = new System.Drawing.Size(188, 39);
            this.radioButtonRemnantPizza.TabIndex = 1;
            this.radioButtonRemnantPizza.TabStop = true;
            this.radioButtonRemnantPizza.Text = "Пицца со вкусом ремнанта (1983р.)";
            this.radioButtonRemnantPizza.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.tableLayoutPanel1);
            this.groupBox1.ForeColor = System.Drawing.Color.Gold;
            this.groupBox1.Location = new System.Drawing.Point(3, 338);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(200, 201);
            this.groupBox1.TabIndex = 4;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Пицца";
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.radioButtonAllegory, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.radioButtonNPizza, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.radioButtonRemnantPizza, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.radioButtonPurplePizza, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(3, 16);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 4;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(194, 182);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // radioButtonAllegory
            // 
            this.radioButtonAllegory.AutoSize = true;
            this.radioButtonAllegory.Location = new System.Drawing.Point(3, 93);
            this.radioButtonAllegory.Name = "radioButtonAllegory";
            this.radioButtonAllegory.Size = new System.Drawing.Size(168, 17);
            this.radioButtonAllegory.TabIndex = 5;
            this.radioButtonAllegory.TabStop = true;
            this.radioButtonAllegory.Text = "Аллегория на пиццу (1987р.)";
            this.radioButtonAllegory.UseVisualStyleBackColor = true;
            // 
            // radioButtonNPizza
            // 
            this.radioButtonNPizza.AutoSize = true;
            this.radioButtonNPizza.Location = new System.Drawing.Point(3, 138);
            this.radioButtonNPizza.Name = "radioButtonNPizza";
            this.radioButtonNPizza.Size = new System.Drawing.Size(104, 17);
            this.radioButtonNPizza.TabIndex = 6;
            this.radioButtonNPizza.TabStop = true;
            this.radioButtonNPizza.Text = "N-Пицца (451р.)";
            this.radioButtonNPizza.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.tableLayoutPanel2);
            this.groupBox2.ForeColor = System.Drawing.Color.Gold;
            this.groupBox2.Location = new System.Drawing.Point(223, 338);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(323, 201);
            this.groupBox2.TabIndex = 5;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Размер";
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 1;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Controls.Add(this.radioButtonHuge, 0, 3);
            this.tableLayoutPanel2.Controls.Add(this.radioButtonBig, 0, 2);
            this.tableLayoutPanel2.Controls.Add(this.radioButtonMiddle, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.radioButtonSmall, 0, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(3, 16);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 4;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(317, 182);
            this.tableLayoutPanel2.TabIndex = 0;
            // 
            // radioButtonHuge
            // 
            this.radioButtonHuge.AutoSize = true;
            this.radioButtonHuge.Font = new System.Drawing.Font("Microsoft Sans Serif", 19F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.radioButtonHuge.ForeColor = System.Drawing.Color.Gold;
            this.radioButtonHuge.Location = new System.Drawing.Point(3, 138);
            this.radioButtonHuge.Name = "radioButtonHuge";
            this.radioButtonHuge.Size = new System.Drawing.Size(305, 34);
            this.radioButtonHuge.TabIndex = 6;
            this.radioButtonHuge.TabStop = true;
            this.radioButtonHuge.Text = "ОГРОМНАЯ 42 см (x2)";
            this.radioButtonHuge.UseVisualStyleBackColor = true;
            // 
            // radioButtonBig
            // 
            this.radioButtonBig.AutoSize = true;
            this.radioButtonBig.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.radioButtonBig.ForeColor = System.Drawing.Color.Gold;
            this.radioButtonBig.Location = new System.Drawing.Point(3, 93);
            this.radioButtonBig.Name = "radioButtonBig";
            this.radioButtonBig.Size = new System.Drawing.Size(238, 29);
            this.radioButtonBig.TabIndex = 5;
            this.radioButtonBig.TabStop = true;
            this.radioButtonBig.Text = "Большая 36 см (x1,75)";
            this.radioButtonBig.UseVisualStyleBackColor = true;
            // 
            // radioButtonMiddle
            // 
            this.radioButtonMiddle.AutoSize = true;
            this.radioButtonMiddle.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.radioButtonMiddle.ForeColor = System.Drawing.Color.Gold;
            this.radioButtonMiddle.Location = new System.Drawing.Point(3, 48);
            this.radioButtonMiddle.Name = "radioButtonMiddle";
            this.radioButtonMiddle.Size = new System.Drawing.Size(171, 21);
            this.radioButtonMiddle.TabIndex = 1;
            this.radioButtonMiddle.TabStop = true;
            this.radioButtonMiddle.Text = "Средняя 31 см (x1,25)";
            this.radioButtonMiddle.UseVisualStyleBackColor = true;
            // 
            // radioButtonSmall
            // 
            this.radioButtonSmall.AutoSize = true;
            this.radioButtonSmall.Font = new System.Drawing.Font("Microsoft Sans Serif", 5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.radioButtonSmall.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.radioButtonSmall.Location = new System.Drawing.Point(3, 3);
            this.radioButtonSmall.Name = "radioButtonSmall";
            this.radioButtonSmall.Size = new System.Drawing.Size(85, 13);
            this.radioButtonSmall.TabIndex = 0;
            this.radioButtonSmall.TabStop = true;
            this.radioButtonSmall.Text = "Маленькая (23 см)";
            this.radioButtonSmall.UseVisualStyleBackColor = true;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.tableLayoutPanel3);
            this.groupBox3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox3.ForeColor = System.Drawing.Color.Gold;
            this.groupBox3.Location = new System.Drawing.Point(565, 338);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(216, 201);
            this.groupBox3.TabIndex = 6;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Добавки";
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.ColumnCount = 1;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel3.Controls.Add(this.checkBoxKIDS, 0, 3);
            this.tableLayoutPanel3.Controls.Add(this.checkBoxCockroaches, 0, 2);
            this.tableLayoutPanel3.Controls.Add(this.checkBoxFriedNails, 0, 1);
            this.tableLayoutPanel3.Controls.Add(this.checkBoxFrontalLobe, 0, 0);
            this.tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel3.Location = new System.Drawing.Point(3, 16);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 4;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(210, 182);
            this.tableLayoutPanel3.TabIndex = 0;
            // 
            // checkBoxKIDS
            // 
            this.checkBoxKIDS.AutoSize = true;
            this.checkBoxKIDS.Location = new System.Drawing.Point(3, 138);
            this.checkBoxKIDS.Name = "checkBoxKIDS";
            this.checkBoxKIDS.Size = new System.Drawing.Size(91, 17);
            this.checkBoxKIDS.TabIndex = 3;
            this.checkBoxKIDS.Text = "ДЕТЕЙ  (4р.)";
            this.checkBoxKIDS.UseVisualStyleBackColor = true;
            // 
            // checkBoxCockroaches
            // 
            this.checkBoxCockroaches.AutoSize = true;
            this.checkBoxCockroaches.Location = new System.Drawing.Point(3, 93);
            this.checkBoxCockroaches.Name = "checkBoxCockroaches";
            this.checkBoxCockroaches.Size = new System.Drawing.Size(99, 17);
            this.checkBoxCockroaches.TabIndex = 2;
            this.checkBoxCockroaches.Text = "Таракан (67р.)";
            this.checkBoxCockroaches.UseVisualStyleBackColor = true;
            // 
            // checkBoxFriedNails
            // 
            this.checkBoxFriedNails.AutoSize = true;
            this.checkBoxFriedNails.Location = new System.Drawing.Point(3, 48);
            this.checkBoxFriedNails.Name = "checkBoxFriedNails";
            this.checkBoxFriedNails.Size = new System.Drawing.Size(149, 17);
            this.checkBoxFriedNails.TabIndex = 1;
            this.checkBoxFriedNails.Text = "Жаренные гвозди (15р.)";
            this.checkBoxFriedNails.UseVisualStyleBackColor = true;
            // 
            // checkBoxFrontalLobe
            // 
            this.checkBoxFrontalLobe.AutoSize = true;
            this.checkBoxFrontalLobe.Location = new System.Drawing.Point(3, 3);
            this.checkBoxFrontalLobe.Name = "checkBoxFrontalLobe";
            this.checkBoxFrontalLobe.Size = new System.Drawing.Size(127, 17);
            this.checkBoxFrontalLobe.TabIndex = 0;
            this.checkBoxFrontalLobe.Text = "Лобная доля (300р.)";
            this.checkBoxFrontalLobe.UseVisualStyleBackColor = true;
            // 
            // buttonCalc
            // 
            this.buttonCalc.BackColor = System.Drawing.Color.Brown;
            this.buttonCalc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonCalc.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonCalc.ForeColor = System.Drawing.Color.Gold;
            this.buttonCalc.Location = new System.Drawing.Point(3, 608);
            this.buttonCalc.Name = "buttonCalc";
            this.buttonCalc.Size = new System.Drawing.Size(214, 55);
            this.buttonCalc.TabIndex = 9;
            this.buttonCalc.Text = "Рассчитать";
            this.buttonCalc.UseVisualStyleBackColor = false;
            this.buttonCalc.Click += new System.EventHandler(this.buttonCalc_Click);
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.ForeColor = System.Drawing.Color.Gold;
            this.label1.Location = new System.Drawing.Point(495, 623);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(64, 25);
            this.label1.TabIndex = 10;
            this.label1.Text = "Цена:";
            // 
            // labelPrice
            // 
            this.labelPrice.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.labelPrice.AutoSize = true;
            this.labelPrice.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelPrice.ForeColor = System.Drawing.Color.Gold;
            this.labelPrice.Location = new System.Drawing.Point(565, 623);
            this.labelPrice.Name = "labelPrice";
            this.labelPrice.Size = new System.Drawing.Size(0, 25);
            this.labelPrice.TabIndex = 11;
            // 
            // tableLayoutPanel4
            // 
            this.tableLayoutPanel4.ColumnCount = 3;
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 220F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 342F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 220F));
            this.tableLayoutPanel4.Controls.Add(this.groupBox5, 2, 0);
            this.tableLayoutPanel4.Controls.Add(this.buttonCalc, 0, 3);
            this.tableLayoutPanel4.Controls.Add(this.label1, 1, 3);
            this.tableLayoutPanel4.Controls.Add(this.labelPrice, 2, 3);
            this.tableLayoutPanel4.Controls.Add(this.groupBox3, 2, 1);
            this.tableLayoutPanel4.Controls.Add(this.groupBox2, 1, 1);
            this.tableLayoutPanel4.Controls.Add(this.groupBox1, 0, 1);
            this.tableLayoutPanel4.Controls.Add(this.pictureBox1, 1, 0);
            this.tableLayoutPanel4.Controls.Add(this.groupBox4, 0, 0);
            this.tableLayoutPanel4.Controls.Add(this.label2, 0, 2);
            this.tableLayoutPanel4.Controls.Add(this.textBoxDiscount, 1, 2);
            this.tableLayoutPanel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel4.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel4.Name = "tableLayoutPanel4";
            this.tableLayoutPanel4.RowCount = 4;
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 335F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 207F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 63F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 8F));
            this.tableLayoutPanel4.Size = new System.Drawing.Size(784, 666);
            this.tableLayoutPanel4.TabIndex = 12;
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.ForeColor = System.Drawing.Color.Gold;
            this.label2.Location = new System.Drawing.Point(151, 561);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(66, 25);
            this.label2.TabIndex = 13;
            this.label2.Text = "Купон";
            // 
            // textBoxDiscount
            // 
            this.textBoxDiscount.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.textBoxDiscount.BackColor = System.Drawing.Color.IndianRed;
            this.tableLayoutPanel4.SetColumnSpan(this.textBoxDiscount, 2);
            this.textBoxDiscount.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBoxDiscount.Location = new System.Drawing.Point(270, 558);
            this.textBoxDiscount.Margin = new System.Windows.Forms.Padding(50, 3, 50, 3);
            this.textBoxDiscount.Name = "textBoxDiscount";
            this.textBoxDiscount.Size = new System.Drawing.Size(464, 30);
            this.textBoxDiscount.TabIndex = 12;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(223, 3);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(336, 329);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 14;
            this.pictureBox1.TabStop = false;
            // 
            // groupBox4
            // 
            this.groupBox4.BackColor = System.Drawing.Color.Gold;
            this.groupBox4.Controls.Add(this.textBox2);
            this.groupBox4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox4.Location = new System.Drawing.Point(3, 3);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(214, 329);
            this.groupBox4.TabIndex = 15;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Информация";
            // 
            // groupBox5
            // 
            this.groupBox5.BackColor = System.Drawing.Color.Gold;
            this.groupBox5.Controls.Add(this.textBox1);
            this.groupBox5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox5.Location = new System.Drawing.Point(565, 3);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(216, 329);
            this.groupBox5.TabIndex = 16;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Новости";
            // 
            // textBox1
            // 
            this.textBox1.BackColor = System.Drawing.Color.Orange;
            this.textBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBox1.Location = new System.Drawing.Point(3, 16);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.ReadOnly = true;
            this.textBox1.Size = new System.Drawing.Size(210, 310);
            this.textBox1.TabIndex = 0;
            this.textBox1.Text = resources.GetString("textBox1.Text");
            // 
            // textBox2
            // 
            this.textBox2.BackColor = System.Drawing.Color.Orange;
            this.textBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBox2.Location = new System.Drawing.Point(3, 16);
            this.textBox2.Multiline = true;
            this.textBox2.Name = "textBox2";
            this.textBox2.ReadOnly = true;
            this.textBox2.Size = new System.Drawing.Size(208, 310);
            this.textBox2.TabIndex = 1;
            this.textBox2.Text = resources.GetString("textBox2.Text");
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.ClientSize = new System.Drawing.Size(784, 666);
            this.Controls.Add(this.tableLayoutPanel4);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.ShowIcon = false;
            this.Text = "Пиццерия «У Фредди Фазбера»";
            this.groupBox1.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.tableLayoutPanel3.ResumeLayout(false);
            this.tableLayoutPanel3.PerformLayout();
            this.tableLayoutPanel4.ResumeLayout(false);
            this.tableLayoutPanel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.RadioButton radioButtonPurplePizza;
        private System.Windows.Forms.RadioButton radioButtonRemnantPizza;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.RadioButton radioButtonAllegory;
        private System.Windows.Forms.RadioButton radioButtonNPizza;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.RadioButton radioButtonHuge;
        private System.Windows.Forms.RadioButton radioButtonBig;
        private System.Windows.Forms.RadioButton radioButtonMiddle;
        private System.Windows.Forms.RadioButton radioButtonSmall;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.CheckBox checkBoxKIDS;
        private System.Windows.Forms.CheckBox checkBoxCockroaches;
        private System.Windows.Forms.CheckBox checkBoxFriedNails;
        private System.Windows.Forms.CheckBox checkBoxFrontalLobe;
        private System.Windows.Forms.Button buttonCalc;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label labelPrice;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBoxDiscount;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.TextBox textBox2;
    }
}

