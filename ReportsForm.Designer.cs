namespace autoWinFormsApp
{
    partial class ReportsForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblReport = new Label();
            comboReports = new ComboBox();
            lblStart = new Label();
            dateStart = new DateTimePicker();
            lblEnd = new Label();
            dateEnd = new DateTimePicker();
            textBoxReport = new TextBox();
            btnGenerate = new Button();
            SuspendLayout();
            // 
            // lblReport
            // 
            lblReport.AutoSize = true;
            lblReport.Location = new Point(12, 9);
            lblReport.Name = "lblReport";
            lblReport.Size = new Size(42, 15);
            lblReport.TabIndex = 0;
            lblReport.Text = "Отчёт:";
            // 
            // comboReports
            // 
            comboReports.DropDownStyle = ComboBoxStyle.DropDownList;
            comboReports.DropDownWidth = 250;
            comboReports.FormattingEnabled = true;
            comboReports.Location = new Point(75, 6);
            comboReports.Name = "comboReports";
            comboReports.Size = new Size(121, 23);
            comboReports.TabIndex = 1;
            // 
            // lblStart
            // 
            lblStart.AutoSize = true;
            lblStart.Location = new Point(230, 12);
            lblStart.Name = "lblStart";
            lblStart.Size = new Size(18, 15);
            lblStart.TabIndex = 2;
            lblStart.Text = "С:";
            // 
            // dateStart
            // 
            dateStart.Format = DateTimePickerFormat.Short;
            dateStart.Location = new Point(264, 6);
            dateStart.Name = "dateStart";
            dateStart.Size = new Size(200, 23);
            dateStart.TabIndex = 3;
            // 
            // lblEnd
            // 
            lblEnd.AutoSize = true;
            lblEnd.Location = new Point(483, 12);
            lblEnd.Name = "lblEnd";
            lblEnd.Size = new Size(26, 15);
            lblEnd.TabIndex = 4;
            lblEnd.Text = "По:";
            // 
            // dateEnd
            // 
            dateEnd.Format = DateTimePickerFormat.Short;
            dateEnd.Location = new Point(527, 6);
            dateEnd.Name = "dateEnd";
            dateEnd.Size = new Size(200, 23);
            dateEnd.TabIndex = 5;
            // 
            // textBoxReport
            // 
            textBoxReport.Dock = DockStyle.Bottom;
            textBoxReport.Location = new Point(0, 111);
            textBoxReport.Multiline = true;
            textBoxReport.Name = "textBoxReport";
            textBoxReport.ReadOnly = true;
            textBoxReport.ScrollBars = ScrollBars.Vertical;
            textBoxReport.Size = new Size(784, 350);
            textBoxReport.TabIndex = 6;
            // 
            // btnGenerate
            // 
            btnGenerate.BackColor = SystemColors.ActiveCaption;
            btnGenerate.Location = new Point(74, 52);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(120, 30);
            btnGenerate.TabIndex = 7;
            btnGenerate.Text = "Сформировать";
            btnGenerate.UseVisualStyleBackColor = false;
            btnGenerate.Click += btnGenerate_Click;
            // 
            // ReportsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 461);
            Controls.Add(btnGenerate);
            Controls.Add(textBoxReport);
            Controls.Add(dateEnd);
            Controls.Add(lblEnd);
            Controls.Add(dateStart);
            Controls.Add(lblStart);
            Controls.Add(comboReports);
            Controls.Add(lblReport);
            Name = "ReportsForm";
            Text = "Отчёты";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblReport;
        private ComboBox comboReports;
        private Label lblStart;
        private DateTimePicker dateStart;
        private Label lblEnd;
        private DateTimePicker dateEnd;
        private TextBox textBoxReport;
        private Button btnGenerate;
    }
}