namespace WinFormTimer
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TabControl tabs;
        private System.Windows.Forms.TabPage stopwatchPage;
        private System.Windows.Forms.TabPage timerPage;
        private System.Windows.Forms.TabPage alarmPage;

        private System.Windows.Forms.Label stopwatchDisplay;
        private System.Windows.Forms.Button startPauseButton;
        private System.Windows.Forms.Button resetButton;
        private System.Windows.Forms.Button lapButton;
        private System.Windows.Forms.Button clearLapsButton;
        private System.Windows.Forms.ListView lapsList;
        private System.Windows.Forms.ColumnHeader lapNumberColumn;
        private System.Windows.Forms.ColumnHeader lapTimeColumn;

        private System.Windows.Forms.Label timerDisplay;
        private System.Windows.Forms.NumericUpDown timerMinutes;
        private System.Windows.Forms.NumericUpDown timerSeconds;
        private System.Windows.Forms.Label timerMinutesLabel;
        private System.Windows.Forms.Label timerSecondsLabel;
        private System.Windows.Forms.Button timerStartPauseButton;
        private System.Windows.Forms.Button timerResetButton;

        private System.Windows.Forms.DateTimePicker alarmTimePicker;
        private System.Windows.Forms.ComboBox alarmSoundBox;
        private System.Windows.Forms.Label alarmStatusLabel;
        private System.Windows.Forms.Button alarmSetButton;
        private System.Windows.Forms.Button alarmCancelButton;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tabs = new System.Windows.Forms.TabControl();
            this.stopwatchPage = new System.Windows.Forms.TabPage();
            this.stopwatchDisplay = new System.Windows.Forms.Label();
            this.startPauseButton = new System.Windows.Forms.Button();
            this.resetButton = new System.Windows.Forms.Button();
            this.lapButton = new System.Windows.Forms.Button();
            this.clearLapsButton = new System.Windows.Forms.Button();
            this.lapsList = new System.Windows.Forms.ListView();
            this.lapNumberColumn = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lapTimeColumn = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.timerPage = new System.Windows.Forms.TabPage();
            this.timerDisplay = new System.Windows.Forms.Label();
            this.timerMinutesLabel = new System.Windows.Forms.Label();
            this.timerMinutes = new System.Windows.Forms.NumericUpDown();
            this.timerSecondsLabel = new System.Windows.Forms.Label();
            this.timerSeconds = new System.Windows.Forms.NumericUpDown();
            this.timerStartPauseButton = new System.Windows.Forms.Button();
            this.timerResetButton = new System.Windows.Forms.Button();
            this.alarmPage = new System.Windows.Forms.TabPage();
            this.label1 = new System.Windows.Forms.Label();
            this.alarmTimePicker = new System.Windows.Forms.DateTimePicker();
            this.alarmSoundBox = new System.Windows.Forms.ComboBox();
            this.alarmStatusLabel = new System.Windows.Forms.Label();
            this.alarmSetButton = new System.Windows.Forms.Button();
            this.alarmCancelButton = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.tabs.SuspendLayout();
            this.stopwatchPage.SuspendLayout();
            this.timerPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.timerMinutes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.timerSeconds)).BeginInit();
            this.alarmPage.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabs
            // 
            this.tabs.Controls.Add(this.stopwatchPage);
            this.tabs.Controls.Add(this.timerPage);
            this.tabs.Controls.Add(this.alarmPage);
            this.tabs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabs.Font = new System.Drawing.Font("Impact", 12F);
            this.tabs.ItemSize = new System.Drawing.Size(140, 32);
            this.tabs.Location = new System.Drawing.Point(0, 0);
            this.tabs.Name = "tabs";
            this.tabs.SelectedIndex = 0;
            this.tabs.Size = new System.Drawing.Size(620, 480);
            this.tabs.TabIndex = 0;
            // 
            // stopwatchPage
            // 
            this.stopwatchPage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(248)))));
            this.stopwatchPage.Controls.Add(this.stopwatchDisplay);
            this.stopwatchPage.Controls.Add(this.startPauseButton);
            this.stopwatchPage.Controls.Add(this.resetButton);
            this.stopwatchPage.Controls.Add(this.lapButton);
            this.stopwatchPage.Controls.Add(this.clearLapsButton);
            this.stopwatchPage.Controls.Add(this.lapsList);
            this.stopwatchPage.Location = new System.Drawing.Point(4, 36);
            this.stopwatchPage.Name = "stopwatchPage";
            this.stopwatchPage.Padding = new System.Windows.Forms.Padding(18);
            this.stopwatchPage.Size = new System.Drawing.Size(612, 440);
            this.stopwatchPage.TabIndex = 0;
            this.stopwatchPage.Text = "Секундомер";
            // 
            // stopwatchDisplay
            // 
            this.stopwatchDisplay.Font = new System.Drawing.Font("Impact", 50F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.stopwatchDisplay.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(45)))), ((int)(((byte)(52)))));
            this.stopwatchDisplay.Location = new System.Drawing.Point(25, 0);
            this.stopwatchDisplay.Name = "stopwatchDisplay";
            this.stopwatchDisplay.Size = new System.Drawing.Size(550, 102);
            this.stopwatchDisplay.TabIndex = 0;
            this.stopwatchDisplay.Text = "00:00:00.00";
            this.stopwatchDisplay.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // startPauseButton
            // 
            this.startPauseButton.Font = new System.Drawing.Font("Impact", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.startPauseButton.Location = new System.Drawing.Point(35, 120);
            this.startPauseButton.Name = "startPauseButton";
            this.startPauseButton.Size = new System.Drawing.Size(125, 42);
            this.startPauseButton.TabIndex = 1;
            this.startPauseButton.Text = "Старт";
            this.startPauseButton.UseVisualStyleBackColor = true;
            this.startPauseButton.Click += new System.EventHandler(this.StartPauseButton_Click);
            // 
            // resetButton
            // 
            this.resetButton.Font = new System.Drawing.Font("Impact", 16F);
            this.resetButton.Location = new System.Drawing.Point(175, 120);
            this.resetButton.Name = "resetButton";
            this.resetButton.Size = new System.Drawing.Size(125, 42);
            this.resetButton.TabIndex = 2;
            this.resetButton.Text = "Сброс";
            this.resetButton.UseVisualStyleBackColor = true;
            this.resetButton.Click += new System.EventHandler(this.ResetButton_Click);
            // 
            // lapButton
            // 
            this.lapButton.Font = new System.Drawing.Font("Impact", 16F);
            this.lapButton.Location = new System.Drawing.Point(315, 120);
            this.lapButton.Name = "lapButton";
            this.lapButton.Size = new System.Drawing.Size(125, 42);
            this.lapButton.TabIndex = 3;
            this.lapButton.Text = "Флажок";
            this.lapButton.UseVisualStyleBackColor = true;
            this.lapButton.Click += new System.EventHandler(this.LapButton_Click);
            // 
            // clearLapsButton
            // 
            this.clearLapsButton.Font = new System.Drawing.Font("Impact", 16F);
            this.clearLapsButton.Location = new System.Drawing.Point(455, 120);
            this.clearLapsButton.Name = "clearLapsButton";
            this.clearLapsButton.Size = new System.Drawing.Size(125, 42);
            this.clearLapsButton.TabIndex = 4;
            this.clearLapsButton.Text = "Очистить";
            this.clearLapsButton.UseVisualStyleBackColor = true;
            this.clearLapsButton.Click += new System.EventHandler(this.ClearLapsButton_Click);
            // 
            // lapsList
            // 
            this.lapsList.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.lapNumberColumn,
            this.lapTimeColumn});
            this.lapsList.FullRowSelect = true;
            this.lapsList.GridLines = true;
            this.lapsList.HideSelection = false;
            this.lapsList.Location = new System.Drawing.Point(35, 190);
            this.lapsList.Name = "lapsList";
            this.lapsList.Size = new System.Drawing.Size(545, 205);
            this.lapsList.TabIndex = 5;
            this.lapsList.UseCompatibleStateImageBehavior = false;
            this.lapsList.View = System.Windows.Forms.View.Details;
            // 
            // lapNumberColumn
            // 
            this.lapNumberColumn.Text = "№";
            this.lapNumberColumn.Width = 80;
            // 
            // lapTimeColumn
            // 
            this.lapTimeColumn.Text = "Время";
            this.lapTimeColumn.Width = 440;
            // 
            // timerPage
            // 
            this.timerPage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(248)))));
            this.timerPage.Controls.Add(this.timerDisplay);
            this.timerPage.Controls.Add(this.timerMinutesLabel);
            this.timerPage.Controls.Add(this.timerMinutes);
            this.timerPage.Controls.Add(this.timerSecondsLabel);
            this.timerPage.Controls.Add(this.timerSeconds);
            this.timerPage.Controls.Add(this.timerStartPauseButton);
            this.timerPage.Controls.Add(this.timerResetButton);
            this.timerPage.Location = new System.Drawing.Point(4, 36);
            this.timerPage.Name = "timerPage";
            this.timerPage.Padding = new System.Windows.Forms.Padding(18);
            this.timerPage.Size = new System.Drawing.Size(612, 440);
            this.timerPage.TabIndex = 1;
            this.timerPage.Text = "Таймер";
            // 
            // timerDisplay
            // 
            this.timerDisplay.Font = new System.Drawing.Font("Impact", 60F);
            this.timerDisplay.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(45)))), ((int)(((byte)(52)))));
            this.timerDisplay.Location = new System.Drawing.Point(21, 18);
            this.timerDisplay.Name = "timerDisplay";
            this.timerDisplay.Size = new System.Drawing.Size(570, 157);
            this.timerDisplay.TabIndex = 0;
            this.timerDisplay.Text = "00:00";
            this.timerDisplay.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // timerMinutesLabel
            // 
            this.timerMinutesLabel.AutoSize = true;
            this.timerMinutesLabel.Font = new System.Drawing.Font("Impact", 20F);
            this.timerMinutesLabel.Location = new System.Drawing.Point(95, 168);
            this.timerMinutesLabel.Name = "timerMinutesLabel";
            this.timerMinutesLabel.Size = new System.Drawing.Size(108, 34);
            this.timerMinutesLabel.TabIndex = 1;
            this.timerMinutesLabel.Text = "Минуты";
            // 
            // timerMinutes
            // 
            this.timerMinutes.Location = new System.Drawing.Point(42, 205);
            this.timerMinutes.Maximum = new decimal(new int[] {
            999,
            0,
            0,
            0});
            this.timerMinutes.Name = "timerMinutes";
            this.timerMinutes.Size = new System.Drawing.Size(219, 27);
            this.timerMinutes.TabIndex = 2;
            // 
            // timerSecondsLabel
            // 
            this.timerSecondsLabel.AutoSize = true;
            this.timerSecondsLabel.Font = new System.Drawing.Font("Impact", 20F);
            this.timerSecondsLabel.Location = new System.Drawing.Point(403, 168);
            this.timerSecondsLabel.Name = "timerSecondsLabel";
            this.timerSecondsLabel.Size = new System.Drawing.Size(122, 34);
            this.timerSecondsLabel.TabIndex = 3;
            this.timerSecondsLabel.Text = "Секунды";
            // 
            // timerSeconds
            // 
            this.timerSeconds.Location = new System.Drawing.Point(357, 205);
            this.timerSeconds.Maximum = new decimal(new int[] {
            59,
            0,
            0,
            0});
            this.timerSeconds.Name = "timerSeconds";
            this.timerSeconds.Size = new System.Drawing.Size(218, 27);
            this.timerSeconds.TabIndex = 4;
            // 
            // timerStartPauseButton
            // 
            this.timerStartPauseButton.Font = new System.Drawing.Font("Impact", 25F);
            this.timerStartPauseButton.Location = new System.Drawing.Point(21, 304);
            this.timerStartPauseButton.Name = "timerStartPauseButton";
            this.timerStartPauseButton.Size = new System.Drawing.Size(274, 115);
            this.timerStartPauseButton.TabIndex = 5;
            this.timerStartPauseButton.Text = "Старт";
            this.timerStartPauseButton.UseVisualStyleBackColor = true;
            this.timerStartPauseButton.Click += new System.EventHandler(this.TimerStartPauseButton_Click);
            // 
            // timerResetButton
            // 
            this.timerResetButton.Font = new System.Drawing.Font("Impact", 25F);
            this.timerResetButton.Location = new System.Drawing.Point(324, 304);
            this.timerResetButton.Name = "timerResetButton";
            this.timerResetButton.Size = new System.Drawing.Size(267, 115);
            this.timerResetButton.TabIndex = 6;
            this.timerResetButton.Text = "Сброс";
            this.timerResetButton.UseVisualStyleBackColor = true;
            this.timerResetButton.Click += new System.EventHandler(this.TimerResetButton_Click);
            // 
            // alarmPage
            // 
            this.alarmPage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(248)))));
            this.alarmPage.Controls.Add(this.label2);
            this.alarmPage.Controls.Add(this.label1);
            this.alarmPage.Controls.Add(this.alarmTimePicker);
            this.alarmPage.Controls.Add(this.alarmSoundBox);
            this.alarmPage.Controls.Add(this.alarmStatusLabel);
            this.alarmPage.Controls.Add(this.alarmSetButton);
            this.alarmPage.Controls.Add(this.alarmCancelButton);
            this.alarmPage.Location = new System.Drawing.Point(4, 36);
            this.alarmPage.Name = "alarmPage";
            this.alarmPage.Padding = new System.Windows.Forms.Padding(18);
            this.alarmPage.Size = new System.Drawing.Size(612, 440);
            this.alarmPage.TabIndex = 2;
            this.alarmPage.Text = "Будильник";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Impact", 25F);
            this.label1.Location = new System.Drawing.Point(182, 26);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(248, 42);
            this.label1.TabIndex = 5;
            this.label1.Text = "Выбрать время";
            // 
            // alarmTimePicker
            // 
            this.alarmTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.alarmTimePicker.Location = new System.Drawing.Point(180, 71);
            this.alarmTimePicker.Name = "alarmTimePicker";
            this.alarmTimePicker.ShowUpDown = true;
            this.alarmTimePicker.Size = new System.Drawing.Size(250, 27);
            this.alarmTimePicker.TabIndex = 0;
            // 
            // alarmSoundBox
            // 
            this.alarmSoundBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.alarmSoundBox.Location = new System.Drawing.Point(180, 165);
            this.alarmSoundBox.Name = "alarmSoundBox";
            this.alarmSoundBox.Size = new System.Drawing.Size(250, 28);
            this.alarmSoundBox.TabIndex = 1;
            // 
            // alarmStatusLabel
            // 
            this.alarmStatusLabel.Font = new System.Drawing.Font("Impact", 20F);
            this.alarmStatusLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(92)))));
            this.alarmStatusLabel.Location = new System.Drawing.Point(75, 214);
            this.alarmStatusLabel.Name = "alarmStatusLabel";
            this.alarmStatusLabel.Size = new System.Drawing.Size(470, 77);
            this.alarmStatusLabel.TabIndex = 2;
            this.alarmStatusLabel.Text = "Будильник не установлен";
            this.alarmStatusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // alarmSetButton
            // 
            this.alarmSetButton.Font = new System.Drawing.Font("Impact", 35F);
            this.alarmSetButton.Location = new System.Drawing.Point(21, 305);
            this.alarmSetButton.Name = "alarmSetButton";
            this.alarmSetButton.Size = new System.Drawing.Size(274, 114);
            this.alarmSetButton.TabIndex = 3;
            this.alarmSetButton.Text = "Установить";
            this.alarmSetButton.UseVisualStyleBackColor = true;
            this.alarmSetButton.Click += new System.EventHandler(this.AlarmSetButton_Click);
            // 
            // alarmCancelButton
            // 
            this.alarmCancelButton.Font = new System.Drawing.Font("Impact", 35F);
            this.alarmCancelButton.Location = new System.Drawing.Point(325, 305);
            this.alarmCancelButton.Name = "alarmCancelButton";
            this.alarmCancelButton.Size = new System.Drawing.Size(266, 114);
            this.alarmCancelButton.TabIndex = 4;
            this.alarmCancelButton.Text = "Отменить";
            this.alarmCancelButton.UseVisualStyleBackColor = true;
            this.alarmCancelButton.Click += new System.EventHandler(this.AlarmCancelButton_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Impact", 25F);
            this.label2.Location = new System.Drawing.Point(194, 120);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(222, 42);
            this.label2.TabIndex = 6;
            this.label2.Text = "Выбрать звук";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(248)))));
            this.ClientSize = new System.Drawing.Size(620, 480);
            this.Controls.Add(this.tabs);
            this.Font = new System.Drawing.Font("Impact", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimumSize = new System.Drawing.Size(636, 519);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Время";
            this.tabs.ResumeLayout(false);
            this.stopwatchPage.ResumeLayout(false);
            this.timerPage.ResumeLayout(false);
            this.timerPage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.timerMinutes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.timerSeconds)).EndInit();
            this.alarmPage.ResumeLayout(false);
            this.alarmPage.PerformLayout();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}
