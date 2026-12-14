namespace WinFormHoroscope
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Series series3 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.labelCurrentFull = new System.Windows.Forms.Label();
            this.labelCurrentShort = new System.Windows.Forms.Label();
            this.labelWeekDay = new System.Windows.Forms.Label();
            this.labelLeapYear = new System.Windows.Forms.Label();
            this.labelDaysLived = new System.Windows.Forms.Label();
            this.labelBirthday = new System.Windows.Forms.Label();
            this.labelAge = new System.Windows.Forms.Label();
            this.labelZodiac = new System.Windows.Forms.Label();
            this.labelChineseAnimal = new System.Windows.Forms.Label();
            this.labelChineseDescription = new System.Windows.Forms.Label();
            this.labelElement = new System.Windows.Forms.Label();
            this.labelElementDescription = new System.Windows.Forms.Label();
            this.labelNumerologyDay = new System.Windows.Forms.Label();
            this.labelNumerologyMonth = new System.Windows.Forms.Label();
            this.labelNumerologyYear = new System.Windows.Forms.Label();
            this.pictureBoxZodiac = new System.Windows.Forms.PictureBox();
            this.textBoxDescription = new System.Windows.Forms.TextBox();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.label1 = new System.Windows.Forms.Label();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.dateTimePickerBirth = new System.Windows.Forms.DateTimePicker();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPageHoroscope = new System.Windows.Forms.TabPage();
            this.tabPageBiorhythm = new System.Windows.Forms.TabPage();
            this.tableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel5 = new System.Windows.Forms.TableLayoutPanel();
            this.dateTimePickerBirth2 = new System.Windows.Forms.DateTimePicker();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel6 = new System.Windows.Forms.TableLayoutPanel();
            this.label4 = new System.Windows.Forms.Label();
            this.radioButtonCustomPeriod = new System.Windows.Forms.RadioButton();
            this.radioButtonMonthPeriod = new System.Windows.Forms.RadioButton();
            this.radioButtonWeekPeriod = new System.Windows.Forms.RadioButton();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.dateTimePickerFrom = new System.Windows.Forms.DateTimePicker();
            this.dateTimePickerTo = new System.Windows.Forms.DateTimePicker();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel8 = new System.Windows.Forms.TableLayoutPanel();
            this.checkBoxPhysChar = new System.Windows.Forms.CheckBox();
            this.checkBoxEmoteChar = new System.Windows.Forms.CheckBox();
            this.checkBoxIntellegenceChar = new System.Windows.Forms.CheckBox();
            this.button1 = new System.Windows.Forms.Button();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel7 = new System.Windows.Forms.TableLayoutPanel();
            this.checkBox3DChart = new System.Windows.Forms.CheckBox();
            this.checkBoxShowLegend = new System.Windows.Forms.CheckBox();
            this.chartBiorythm = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.webBrowser1 = new System.Windows.Forms.WebBrowser();
            this.pageSetupDialog1 = new System.Windows.Forms.PageSetupDialog();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxZodiac)).BeginInit();
            this.tableLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabPageHoroscope.SuspendLayout();
            this.tabPageBiorhythm.SuspendLayout();
            this.tableLayoutPanel4.SuspendLayout();
            this.tableLayoutPanel5.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.tableLayoutPanel6.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.tableLayoutPanel8.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.tableLayoutPanel7.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartBiorythm)).BeginInit();
            this.SuspendLayout();
            // 
            // labelCurrentFull
            // 
            this.labelCurrentFull.AutoSize = true;
            this.labelCurrentFull.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelCurrentFull.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelCurrentFull.Location = new System.Drawing.Point(3, 79);
            this.labelCurrentFull.Name = "labelCurrentFull";
            this.labelCurrentFull.Size = new System.Drawing.Size(609, 61);
            this.labelCurrentFull.TabIndex = 1;
            this.labelCurrentFull.Text = "labelCurrentFull";
            this.labelCurrentFull.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelCurrentShort
            // 
            this.labelCurrentShort.AutoSize = true;
            this.labelCurrentShort.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelCurrentShort.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelCurrentShort.Location = new System.Drawing.Point(3, 140);
            this.labelCurrentShort.Name = "labelCurrentShort";
            this.labelCurrentShort.Size = new System.Drawing.Size(609, 85);
            this.labelCurrentShort.TabIndex = 2;
            this.labelCurrentShort.Text = "labelCurrentShort";
            this.labelCurrentShort.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelWeekDay
            // 
            this.labelWeekDay.AutoSize = true;
            this.labelWeekDay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelWeekDay.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelWeekDay.Location = new System.Drawing.Point(3, 51);
            this.labelWeekDay.Name = "labelWeekDay";
            this.labelWeekDay.Size = new System.Drawing.Size(341, 51);
            this.labelWeekDay.TabIndex = 3;
            this.labelWeekDay.Text = "labelWeekDay";
            this.labelWeekDay.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelLeapYear
            // 
            this.labelLeapYear.AutoSize = true;
            this.labelLeapYear.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelLeapYear.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelLeapYear.Location = new System.Drawing.Point(3, 102);
            this.labelLeapYear.Name = "labelLeapYear";
            this.labelLeapYear.Size = new System.Drawing.Size(341, 51);
            this.labelLeapYear.TabIndex = 4;
            this.labelLeapYear.Text = "labelLeapYear";
            this.labelLeapYear.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelDaysLived
            // 
            this.labelDaysLived.AutoSize = true;
            this.labelDaysLived.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelDaysLived.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelDaysLived.Location = new System.Drawing.Point(3, 204);
            this.labelDaysLived.Name = "labelDaysLived";
            this.labelDaysLived.Size = new System.Drawing.Size(341, 51);
            this.labelDaysLived.TabIndex = 5;
            this.labelDaysLived.Text = "labelDaysLived";
            this.labelDaysLived.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelBirthday
            // 
            this.labelBirthday.AutoSize = true;
            this.labelBirthday.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelBirthday.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelBirthday.Location = new System.Drawing.Point(3, 153);
            this.labelBirthday.Name = "labelBirthday";
            this.labelBirthday.Size = new System.Drawing.Size(341, 51);
            this.labelBirthday.TabIndex = 6;
            this.labelBirthday.Text = "labelBirthday";
            this.labelBirthday.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelAge
            // 
            this.labelAge.AutoSize = true;
            this.labelAge.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelAge.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelAge.Location = new System.Drawing.Point(3, 255);
            this.labelAge.Name = "labelAge";
            this.labelAge.Size = new System.Drawing.Size(341, 51);
            this.labelAge.TabIndex = 7;
            this.labelAge.Text = "labelAge";
            this.labelAge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelZodiac
            // 
            this.labelZodiac.AutoSize = true;
            this.labelZodiac.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelZodiac.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelZodiac.Location = new System.Drawing.Point(3, 0);
            this.labelZodiac.Name = "labelZodiac";
            this.labelZodiac.Size = new System.Drawing.Size(331, 187);
            this.labelZodiac.TabIndex = 9;
            this.labelZodiac.Text = "labelZodiac";
            this.labelZodiac.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelChineseAnimal
            // 
            this.labelChineseAnimal.AutoSize = true;
            this.labelChineseAnimal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelChineseAnimal.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelChineseAnimal.Location = new System.Drawing.Point(3, 306);
            this.labelChineseAnimal.Name = "labelChineseAnimal";
            this.labelChineseAnimal.Size = new System.Drawing.Size(341, 51);
            this.labelChineseAnimal.TabIndex = 11;
            this.labelChineseAnimal.Text = "labelChineseAnimal";
            this.labelChineseAnimal.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelChineseDescription
            // 
            this.labelChineseDescription.AutoSize = true;
            this.labelChineseDescription.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelChineseDescription.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelChineseDescription.Location = new System.Drawing.Point(3, 357);
            this.labelChineseDescription.Name = "labelChineseDescription";
            this.labelChineseDescription.Size = new System.Drawing.Size(341, 51);
            this.labelChineseDescription.TabIndex = 13;
            this.labelChineseDescription.Text = "labelChineseDescription";
            this.labelChineseDescription.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelElement
            // 
            this.labelElement.AutoSize = true;
            this.labelElement.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelElement.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelElement.Location = new System.Drawing.Point(3, 408);
            this.labelElement.Name = "labelElement";
            this.labelElement.Size = new System.Drawing.Size(341, 51);
            this.labelElement.TabIndex = 15;
            this.labelElement.Text = "labelElement";
            this.labelElement.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelElementDescription
            // 
            this.labelElementDescription.AutoSize = true;
            this.labelElementDescription.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelElementDescription.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelElementDescription.Location = new System.Drawing.Point(3, 459);
            this.labelElementDescription.Name = "labelElementDescription";
            this.labelElementDescription.Size = new System.Drawing.Size(341, 51);
            this.labelElementDescription.TabIndex = 17;
            this.labelElementDescription.Text = "labelElementDescription";
            this.labelElementDescription.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelNumerologyDay
            // 
            this.labelNumerologyDay.AutoSize = true;
            this.labelNumerologyDay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelNumerologyDay.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelNumerologyDay.Location = new System.Drawing.Point(3, 510);
            this.labelNumerologyDay.Name = "labelNumerologyDay";
            this.labelNumerologyDay.Size = new System.Drawing.Size(341, 51);
            this.labelNumerologyDay.TabIndex = 19;
            this.labelNumerologyDay.Text = "labelNumerologyDay";
            this.labelNumerologyDay.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelNumerologyMonth
            // 
            this.labelNumerologyMonth.AutoSize = true;
            this.labelNumerologyMonth.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelNumerologyMonth.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelNumerologyMonth.Location = new System.Drawing.Point(3, 561);
            this.labelNumerologyMonth.Name = "labelNumerologyMonth";
            this.labelNumerologyMonth.Size = new System.Drawing.Size(341, 51);
            this.labelNumerologyMonth.TabIndex = 21;
            this.labelNumerologyMonth.Text = "labelNumerologyMonth";
            this.labelNumerologyMonth.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelNumerologyYear
            // 
            this.labelNumerologyYear.AutoSize = true;
            this.labelNumerologyYear.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelNumerologyYear.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelNumerologyYear.Location = new System.Drawing.Point(3, 612);
            this.labelNumerologyYear.Name = "labelNumerologyYear";
            this.labelNumerologyYear.Size = new System.Drawing.Size(341, 57);
            this.labelNumerologyYear.TabIndex = 23;
            this.labelNumerologyYear.Text = "labelNumerologyYear";
            this.labelNumerologyYear.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pictureBoxZodiac
            // 
            this.pictureBoxZodiac.Image = ((System.Drawing.Image)(resources.GetObject("pictureBoxZodiac.Image")));
            this.pictureBoxZodiac.Location = new System.Drawing.Point(3, 190);
            this.pictureBoxZodiac.Name = "pictureBoxZodiac";
            this.pictureBoxZodiac.Size = new System.Drawing.Size(331, 416);
            this.pictureBoxZodiac.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxZodiac.TabIndex = 24;
            this.pictureBoxZodiac.TabStop = false;
            // 
            // textBoxDescription
            // 
            this.textBoxDescription.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBoxDescription.Location = new System.Drawing.Point(20, 284);
            this.textBoxDescription.Margin = new System.Windows.Forms.Padding(20, 10, 20, 10);
            this.textBoxDescription.Multiline = true;
            this.textBoxDescription.Name = "textBoxDescription";
            this.textBoxDescription.ReadOnly = true;
            this.textBoxDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBoxDescription.Size = new System.Drawing.Size(575, 375);
            this.textBoxDescription.TabIndex = 25;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 3;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 337F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 621F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 353F));
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel2, 2, 0);
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel3, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.pictureBoxZodiac, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.labelZodiac, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 27.80488F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 72.19512F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1297, 675);
            this.tableLayoutPanel1.TabIndex = 27;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 1;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Controls.Add(this.labelNumerologyYear, 0, 12);
            this.tableLayoutPanel2.Controls.Add(this.labelNumerologyMonth, 0, 11);
            this.tableLayoutPanel2.Controls.Add(this.labelNumerologyDay, 0, 10);
            this.tableLayoutPanel2.Controls.Add(this.labelElementDescription, 0, 9);
            this.tableLayoutPanel2.Controls.Add(this.labelDaysLived, 0, 4);
            this.tableLayoutPanel2.Controls.Add(this.labelElement, 0, 8);
            this.tableLayoutPanel2.Controls.Add(this.labelAge, 0, 5);
            this.tableLayoutPanel2.Controls.Add(this.labelChineseDescription, 0, 7);
            this.tableLayoutPanel2.Controls.Add(this.labelChineseAnimal, 0, 6);
            this.tableLayoutPanel2.Controls.Add(this.labelBirthday, 0, 3);
            this.tableLayoutPanel2.Controls.Add(this.labelLeapYear, 0, 2);
            this.tableLayoutPanel2.Controls.Add(this.labelWeekDay, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.label1, 0, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(961, 3);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 13;
            this.tableLayoutPanel1.SetRowSpan(this.tableLayoutPanel2, 2);
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 7.142857F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 7.142857F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 7.142857F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 7.142857F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 7.142857F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 7.142857F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 7.142857F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 7.142857F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 7.142857F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 7.142857F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 7.142857F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 7.142857F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 7.142857F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(347, 669);
            this.tableLayoutPanel2.TabIndex = 27;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(3, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(341, 51);
            this.label1.TabIndex = 24;
            this.label1.Text = "Информация";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.ColumnCount = 1;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel3.Controls.Add(this.labelCurrentFull, 0, 1);
            this.tableLayoutPanel3.Controls.Add(this.dateTimePickerBirth, 0, 0);
            this.tableLayoutPanel3.Controls.Add(this.labelCurrentShort, 0, 2);
            this.tableLayoutPanel3.Controls.Add(this.textBoxDescription, 0, 4);
            this.tableLayoutPanel3.Controls.Add(this.textBox1, 0, 3);
            this.tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel3.Location = new System.Drawing.Point(340, 3);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 5;
            this.tableLayoutPanel1.SetRowSpan(this.tableLayoutPanel3, 2);
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 79F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 61F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 85F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 49F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 176F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(615, 669);
            this.tableLayoutPanel3.TabIndex = 28;
            // 
            // dateTimePickerBirth
            // 
            this.dateTimePickerBirth.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dateTimePickerBirth.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.dateTimePickerBirth.Location = new System.Drawing.Point(20, 20);
            this.dateTimePickerBirth.Margin = new System.Windows.Forms.Padding(20);
            this.dateTimePickerBirth.Name = "dateTimePickerBirth";
            this.dateTimePickerBirth.Size = new System.Drawing.Size(575, 38);
            this.dateTimePickerBirth.TabIndex = 0;
            this.dateTimePickerBirth.Value = new System.DateTime(2026, 12, 10, 9, 12, 5, 0);
            this.dateTimePickerBirth.ValueChanged += new System.EventHandler(this.dateTimePickerBirth_ValueChanged);
            // 
            // textBox1
            // 
            this.textBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBox1.Location = new System.Drawing.Point(3, 228);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.ReadOnly = true;
            this.textBox1.Size = new System.Drawing.Size(609, 43);
            this.textBox1.TabIndex = 3;
            this.textBox1.Text = " Ваш гороскоп";
            this.textBox1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPageHoroscope);
            this.tabControl1.Controls.Add(this.tabPageBiorhythm);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1311, 707);
            this.tabControl1.TabIndex = 28;
            // 
            // tabPageHoroscope
            // 
            this.tabPageHoroscope.Controls.Add(this.tableLayoutPanel1);
            this.tabPageHoroscope.Location = new System.Drawing.Point(4, 22);
            this.tabPageHoroscope.Name = "tabPageHoroscope";
            this.tabPageHoroscope.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageHoroscope.Size = new System.Drawing.Size(1303, 681);
            this.tabPageHoroscope.TabIndex = 0;
            this.tabPageHoroscope.Text = "Гороскоп";
            this.tabPageHoroscope.UseVisualStyleBackColor = true;
            // 
            // tabPageBiorhythm
            // 
            this.tabPageBiorhythm.Controls.Add(this.tableLayoutPanel4);
            this.tabPageBiorhythm.Controls.Add(this.webBrowser1);
            this.tabPageBiorhythm.Location = new System.Drawing.Point(4, 22);
            this.tabPageBiorhythm.Name = "tabPageBiorhythm";
            this.tabPageBiorhythm.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageBiorhythm.Size = new System.Drawing.Size(1303, 681);
            this.tabPageBiorhythm.TabIndex = 1;
            this.tabPageBiorhythm.Text = "Биоритмы";
            this.tabPageBiorhythm.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel4
            // 
            this.tableLayoutPanel4.ColumnCount = 2;
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 72.70625F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 27.29375F));
            this.tableLayoutPanel4.Controls.Add(this.tableLayoutPanel5, 1, 0);
            this.tableLayoutPanel4.Controls.Add(this.chartBiorythm, 0, 0);
            this.tableLayoutPanel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel4.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel4.Name = "tableLayoutPanel4";
            this.tableLayoutPanel4.RowCount = 1;
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel4.Size = new System.Drawing.Size(1297, 675);
            this.tableLayoutPanel4.TabIndex = 1;
            // 
            // tableLayoutPanel5
            // 
            this.tableLayoutPanel5.ColumnCount = 1;
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel5.Controls.Add(this.dateTimePickerBirth2, 0, 0);
            this.tableLayoutPanel5.Controls.Add(this.groupBox1, 0, 1);
            this.tableLayoutPanel5.Controls.Add(this.groupBox2, 0, 3);
            this.tableLayoutPanel5.Controls.Add(this.button1, 0, 4);
            this.tableLayoutPanel5.Controls.Add(this.groupBox3, 0, 2);
            this.tableLayoutPanel5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel5.Location = new System.Drawing.Point(946, 3);
            this.tableLayoutPanel5.Name = "tableLayoutPanel5";
            this.tableLayoutPanel5.RowCount = 5;
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.06129F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 41.2556F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 7.174888F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 30.9417F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 9.417041F));
            this.tableLayoutPanel5.Size = new System.Drawing.Size(348, 669);
            this.tableLayoutPanel5.TabIndex = 0;
            // 
            // dateTimePickerBirth2
            // 
            this.dateTimePickerBirth2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dateTimePickerBirth2.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.dateTimePickerBirth2.Location = new System.Drawing.Point(20, 20);
            this.dateTimePickerBirth2.Margin = new System.Windows.Forms.Padding(20);
            this.dateTimePickerBirth2.Name = "dateTimePickerBirth2";
            this.dateTimePickerBirth2.Size = new System.Drawing.Size(308, 38);
            this.dateTimePickerBirth2.TabIndex = 1;
            this.dateTimePickerBirth2.Value = new System.DateTime(2026, 12, 10, 9, 12, 5, 0);
            this.dateTimePickerBirth2.ValueChanged += new System.EventHandler(this.dateTimePicker1_ValueChanged);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.tableLayoutPanel6);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Location = new System.Drawing.Point(3, 77);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(342, 270);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Период";
            // 
            // tableLayoutPanel6
            // 
            this.tableLayoutPanel6.ColumnCount = 2;
            this.tableLayoutPanel6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 275F));
            this.tableLayoutPanel6.Controls.Add(this.label4, 0, 5);
            this.tableLayoutPanel6.Controls.Add(this.radioButtonCustomPeriod, 0, 2);
            this.tableLayoutPanel6.Controls.Add(this.radioButtonMonthPeriod, 0, 1);
            this.tableLayoutPanel6.Controls.Add(this.radioButtonWeekPeriod, 0, 0);
            this.tableLayoutPanel6.Controls.Add(this.label2, 0, 3);
            this.tableLayoutPanel6.Controls.Add(this.label3, 0, 4);
            this.tableLayoutPanel6.Controls.Add(this.dateTimePickerFrom, 1, 4);
            this.tableLayoutPanel6.Controls.Add(this.dateTimePickerTo, 1, 5);
            this.tableLayoutPanel6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel6.Location = new System.Drawing.Point(3, 16);
            this.tableLayoutPanel6.Name = "tableLayoutPanel6";
            this.tableLayoutPanel6.RowCount = 6;
            this.tableLayoutPanel6.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tableLayoutPanel6.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tableLayoutPanel6.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tableLayoutPanel6.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tableLayoutPanel6.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tableLayoutPanel6.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tableLayoutPanel6.Size = new System.Drawing.Size(336, 251);
            this.tableLayoutPanel6.TabIndex = 0;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label4.Location = new System.Drawing.Point(3, 205);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(55, 46);
            this.label4.TabIndex = 5;
            this.label4.Text = "До";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // radioButtonCustomPeriod
            // 
            this.radioButtonCustomPeriod.AutoSize = true;
            this.tableLayoutPanel6.SetColumnSpan(this.radioButtonCustomPeriod, 2);
            this.radioButtonCustomPeriod.Dock = System.Windows.Forms.DockStyle.Fill;
            this.radioButtonCustomPeriod.Location = new System.Drawing.Point(3, 85);
            this.radioButtonCustomPeriod.Name = "radioButtonCustomPeriod";
            this.radioButtonCustomPeriod.Size = new System.Drawing.Size(330, 35);
            this.radioButtonCustomPeriod.TabIndex = 2;
            this.radioButtonCustomPeriod.TabStop = true;
            this.radioButtonCustomPeriod.Text = "Выбрать свой период";
            this.radioButtonCustomPeriod.UseVisualStyleBackColor = true;
            this.radioButtonCustomPeriod.CheckedChanged += new System.EventHandler(this.radioButton3_CheckedChanged);
            // 
            // radioButtonMonthPeriod
            // 
            this.radioButtonMonthPeriod.AutoSize = true;
            this.tableLayoutPanel6.SetColumnSpan(this.radioButtonMonthPeriod, 2);
            this.radioButtonMonthPeriod.Dock = System.Windows.Forms.DockStyle.Fill;
            this.radioButtonMonthPeriod.Location = new System.Drawing.Point(3, 44);
            this.radioButtonMonthPeriod.Name = "radioButtonMonthPeriod";
            this.radioButtonMonthPeriod.Size = new System.Drawing.Size(330, 35);
            this.radioButtonMonthPeriod.TabIndex = 1;
            this.radioButtonMonthPeriod.TabStop = true;
            this.radioButtonMonthPeriod.Text = "Месяц";
            this.radioButtonMonthPeriod.UseVisualStyleBackColor = true;
            this.radioButtonMonthPeriod.CheckedChanged += new System.EventHandler(this.radioButton2_CheckedChanged);
            // 
            // radioButtonWeekPeriod
            // 
            this.radioButtonWeekPeriod.AutoSize = true;
            this.tableLayoutPanel6.SetColumnSpan(this.radioButtonWeekPeriod, 2);
            this.radioButtonWeekPeriod.Dock = System.Windows.Forms.DockStyle.Fill;
            this.radioButtonWeekPeriod.Location = new System.Drawing.Point(3, 3);
            this.radioButtonWeekPeriod.Name = "radioButtonWeekPeriod";
            this.radioButtonWeekPeriod.Size = new System.Drawing.Size(330, 35);
            this.radioButtonWeekPeriod.TabIndex = 0;
            this.radioButtonWeekPeriod.TabStop = true;
            this.radioButtonWeekPeriod.Text = "Неделя";
            this.radioButtonWeekPeriod.UseVisualStyleBackColor = true;
            this.radioButtonWeekPeriod.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.tableLayoutPanel6.SetColumnSpan(this.label2, 2);
            this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label2.Location = new System.Drawing.Point(3, 123);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(330, 41);
            this.label2.TabIndex = 3;
            this.label2.Text = "Свой период";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label3.Location = new System.Drawing.Point(3, 164);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(55, 41);
            this.label3.TabIndex = 4;
            this.label3.Text = "От";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // dateTimePickerFrom
            // 
            this.dateTimePickerFrom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dateTimePickerFrom.Location = new System.Drawing.Point(64, 167);
            this.dateTimePickerFrom.Name = "dateTimePickerFrom";
            this.dateTimePickerFrom.Size = new System.Drawing.Size(269, 20);
            this.dateTimePickerFrom.TabIndex = 6;
            this.dateTimePickerFrom.ValueChanged += new System.EventHandler(this.dateTimePicker2_ValueChanged);
            // 
            // dateTimePickerTo
            // 
            this.dateTimePickerTo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dateTimePickerTo.Location = new System.Drawing.Point(64, 208);
            this.dateTimePickerTo.Name = "dateTimePickerTo";
            this.dateTimePickerTo.Size = new System.Drawing.Size(269, 20);
            this.dateTimePickerTo.TabIndex = 7;
            this.dateTimePickerTo.ValueChanged += new System.EventHandler(this.dateTimePicker3_ValueChanged);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.tableLayoutPanel8);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox2.Location = new System.Drawing.Point(3, 401);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(342, 201);
            this.groupBox2.TabIndex = 3;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Характеристика";
            // 
            // tableLayoutPanel8
            // 
            this.tableLayoutPanel8.ColumnCount = 1;
            this.tableLayoutPanel8.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel8.Controls.Add(this.checkBoxPhysChar, 0, 0);
            this.tableLayoutPanel8.Controls.Add(this.checkBoxEmoteChar, 0, 1);
            this.tableLayoutPanel8.Controls.Add(this.checkBoxIntellegenceChar, 0, 2);
            this.tableLayoutPanel8.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel8.Location = new System.Drawing.Point(3, 16);
            this.tableLayoutPanel8.Name = "tableLayoutPanel8";
            this.tableLayoutPanel8.RowCount = 3;
            this.tableLayoutPanel8.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel8.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel8.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel8.Size = new System.Drawing.Size(336, 182);
            this.tableLayoutPanel8.TabIndex = 0;
            // 
            // checkBoxPhysChar
            // 
            this.checkBoxPhysChar.AutoSize = true;
            this.checkBoxPhysChar.Location = new System.Drawing.Point(3, 3);
            this.checkBoxPhysChar.Name = "checkBoxPhysChar";
            this.checkBoxPhysChar.Size = new System.Drawing.Size(89, 17);
            this.checkBoxPhysChar.TabIndex = 0;
            this.checkBoxPhysChar.Text = "Физичечкие";
            this.checkBoxPhysChar.UseVisualStyleBackColor = true;
            this.checkBoxPhysChar.CheckedChanged += new System.EventHandler(this.checkBox3_CheckedChanged);
            // 
            // checkBoxEmoteChar
            // 
            this.checkBoxEmoteChar.AutoSize = true;
            this.checkBoxEmoteChar.Location = new System.Drawing.Point(3, 63);
            this.checkBoxEmoteChar.Name = "checkBoxEmoteChar";
            this.checkBoxEmoteChar.Size = new System.Drawing.Size(109, 17);
            this.checkBoxEmoteChar.TabIndex = 1;
            this.checkBoxEmoteChar.Text = "Эмоциональные";
            this.checkBoxEmoteChar.UseVisualStyleBackColor = true;
            this.checkBoxEmoteChar.CheckedChanged += new System.EventHandler(this.checkBox4_CheckedChanged);
            // 
            // checkBoxIntellegenceChar
            // 
            this.checkBoxIntellegenceChar.AutoSize = true;
            this.checkBoxIntellegenceChar.Location = new System.Drawing.Point(3, 123);
            this.checkBoxIntellegenceChar.Name = "checkBoxIntellegenceChar";
            this.checkBoxIntellegenceChar.Size = new System.Drawing.Size(117, 17);
            this.checkBoxIntellegenceChar.TabIndex = 2;
            this.checkBoxIntellegenceChar.Text = "Интелектуальные";
            this.checkBoxIntellegenceChar.UseVisualStyleBackColor = true;
            this.checkBoxIntellegenceChar.CheckedChanged += new System.EventHandler(this.checkBox5_CheckedChanged);
            // 
            // button1
            // 
            this.button1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.button1.Location = new System.Drawing.Point(3, 608);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(342, 58);
            this.button1.TabIndex = 5;
            this.button1.Text = "Сохранить анализ";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.tableLayoutPanel7);
            this.groupBox3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox3.Location = new System.Drawing.Point(3, 353);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(342, 42);
            this.groupBox3.TabIndex = 6;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Параметры отображения";
            // 
            // tableLayoutPanel7
            // 
            this.tableLayoutPanel7.ColumnCount = 2;
            this.tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel7.Controls.Add(this.checkBox3DChart, 0, 0);
            this.tableLayoutPanel7.Controls.Add(this.checkBoxShowLegend, 1, 0);
            this.tableLayoutPanel7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel7.Location = new System.Drawing.Point(3, 16);
            this.tableLayoutPanel7.Name = "tableLayoutPanel7";
            this.tableLayoutPanel7.RowCount = 1;
            this.tableLayoutPanel7.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel7.Size = new System.Drawing.Size(336, 23);
            this.tableLayoutPanel7.TabIndex = 0;
            // 
            // checkBox3DChart
            // 
            this.checkBox3DChart.AutoSize = true;
            this.checkBox3DChart.Location = new System.Drawing.Point(3, 3);
            this.checkBox3DChart.Name = "checkBox3DChart";
            this.checkBox3DChart.Size = new System.Drawing.Size(81, 17);
            this.checkBox3DChart.TabIndex = 0;
            this.checkBox3DChart.Text = "3D График";
            this.checkBox3DChart.UseVisualStyleBackColor = true;
            this.checkBox3DChart.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // checkBoxShowLegend
            // 
            this.checkBoxShowLegend.AutoSize = true;
            this.checkBoxShowLegend.Location = new System.Drawing.Point(171, 3);
            this.checkBoxShowLegend.Name = "checkBoxShowLegend";
            this.checkBoxShowLegend.Size = new System.Drawing.Size(129, 17);
            this.checkBoxShowLegend.TabIndex = 1;
            this.checkBoxShowLegend.Text = "Отобразить легенду";
            this.checkBoxShowLegend.UseVisualStyleBackColor = true;
            this.checkBoxShowLegend.CheckedChanged += new System.EventHandler(this.checkBox2_CheckedChanged);
            // 
            // chartBiorythm
            // 
            chartArea1.AxisX.IsMarginVisible = false;
            chartArea1.Name = "ChartArea1";
            this.chartBiorythm.ChartAreas.Add(chartArea1);
            this.chartBiorythm.Dock = System.Windows.Forms.DockStyle.Fill;
            legend1.Name = "Legend1";
            this.chartBiorythm.Legends.Add(legend1);
            this.chartBiorythm.Location = new System.Drawing.Point(3, 3);
            this.chartBiorythm.Name = "chartBiorythm";
            series1.BorderWidth = 3;
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Spline;
            series1.Legend = "Legend1";
            series1.Name = "Физическое состояние";
            series1.YValuesPerPoint = 2;
            series2.BorderWidth = 3;
            series2.ChartArea = "ChartArea1";
            series2.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Spline;
            series2.Legend = "Legend1";
            series2.Name = "Эмоциональоне состояние";
            series3.BorderWidth = 3;
            series3.ChartArea = "ChartArea1";
            series3.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Spline;
            series3.Legend = "Legend1";
            series3.Name = "Интелектуальное состояние";
            this.chartBiorythm.Series.Add(series1);
            this.chartBiorythm.Series.Add(series2);
            this.chartBiorythm.Series.Add(series3);
            this.chartBiorythm.Size = new System.Drawing.Size(937, 669);
            this.chartBiorythm.TabIndex = 1;
            this.chartBiorythm.Text = "chart1";
            // 
            // webBrowser1
            // 
            this.webBrowser1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.webBrowser1.Location = new System.Drawing.Point(3, 3);
            this.webBrowser1.MinimumSize = new System.Drawing.Size(20, 20);
            this.webBrowser1.Name = "webBrowser1";
            this.webBrowser1.Size = new System.Drawing.Size(1297, 675);
            this.webBrowser1.TabIndex = 0;
            this.webBrowser1.Url = new System.Uri("https://ru.wikipedia.org/wiki/%D0%91%D0%B8%D0%BE%D1%80%D0%B8%D1%82%D0%BC#%D0%A2%D" +
        "0%B5%D0%BE%D1%80%D0%B8%D1%8F_%C2%AB%D1%82%D1%80%D1%91%D1%85_%D1%80%D0%B8%D1%82%D" +
        "0%BC%D0%BE%D0%B2%C2%BB", System.UriKind.Absolute);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1311, 707);
            this.Controls.Add(this.tabControl1);
            this.Name = "Form1";
            this.Text = "Гороскоп";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxZodiac)).EndInit();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            this.tableLayoutPanel3.ResumeLayout(false);
            this.tableLayoutPanel3.PerformLayout();
            this.tabControl1.ResumeLayout(false);
            this.tabPageHoroscope.ResumeLayout(false);
            this.tabPageBiorhythm.ResumeLayout(false);
            this.tableLayoutPanel4.ResumeLayout(false);
            this.tableLayoutPanel5.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.tableLayoutPanel6.ResumeLayout(false);
            this.tableLayoutPanel6.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.tableLayoutPanel8.ResumeLayout(false);
            this.tableLayoutPanel8.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.tableLayoutPanel7.ResumeLayout(false);
            this.tableLayoutPanel7.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartBiorythm)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label labelCurrentFull;
        private System.Windows.Forms.Label labelCurrentShort;
        private System.Windows.Forms.Label labelWeekDay;
        private System.Windows.Forms.Label labelLeapYear;
        private System.Windows.Forms.Label labelDaysLived;
        private System.Windows.Forms.Label labelBirthday;
        private System.Windows.Forms.Label labelAge;
        private System.Windows.Forms.Label labelZodiac;
        private System.Windows.Forms.Label labelChineseAnimal;
        private System.Windows.Forms.Label labelChineseDescription;
        private System.Windows.Forms.Label labelElement;
        private System.Windows.Forms.Label labelElementDescription;
        private System.Windows.Forms.Label labelNumerologyDay;
        private System.Windows.Forms.Label labelNumerologyMonth;
        private System.Windows.Forms.Label labelNumerologyYear;
        private System.Windows.Forms.PictureBox pictureBoxZodiac;
        private System.Windows.Forms.TextBox textBoxDescription;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.DateTimePicker dateTimePickerBirth;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPageHoroscope;
        private System.Windows.Forms.TabPage tabPageBiorhythm;
        private System.Windows.Forms.WebBrowser webBrowser1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel4;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel5;
        private System.Windows.Forms.DateTimePicker dateTimePickerBirth2;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartBiorythm;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel6;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.RadioButton radioButtonCustomPeriod;
        private System.Windows.Forms.RadioButton radioButtonMonthPeriod;
        private System.Windows.Forms.RadioButton radioButtonWeekPeriod;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker dateTimePickerFrom;
        private System.Windows.Forms.DateTimePicker dateTimePickerTo;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel8;
        private System.Windows.Forms.CheckBox checkBoxPhysChar;
        private System.Windows.Forms.CheckBox checkBoxEmoteChar;
        private System.Windows.Forms.CheckBox checkBoxIntellegenceChar;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel7;
        private System.Windows.Forms.CheckBox checkBox3DChart;
        private System.Windows.Forms.CheckBox checkBoxShowLegend;
        private System.Windows.Forms.PageSetupDialog pageSetupDialog1;
    }
}

