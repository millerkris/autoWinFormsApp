namespace autoWinFormsApp
{
    partial class MainForm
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
            btnBuses = new Button();
            btnDrivers = new Button();
            btnRoutes = new Button();
            btnRides = new Button();
            btnReports = new Button();
            btnSave = new Button();
            btnLoad = new Button();
            statusStrip1 = new StatusStrip();
            statusLabelFile = new ToolStripStatusLabel();
            statusLabelCounts = new ToolStripStatusLabel();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // btnBuses
            // 
            btnBuses.Location = new Point(22, 12);
            btnBuses.Name = "btnBuses";
            btnBuses.Size = new Size(160, 45);
            btnBuses.TabIndex = 0;
            btnBuses.Text = "Автобусы";
            btnBuses.UseVisualStyleBackColor = true;
            btnBuses.Click += btnBuses_Click;
            // 
            // btnDrivers
            // 
            btnDrivers.Location = new Point(192, 12);
            btnDrivers.Name = "btnDrivers";
            btnDrivers.Size = new Size(160, 45);
            btnDrivers.TabIndex = 1;
            btnDrivers.Text = "Водители";
            btnDrivers.UseVisualStyleBackColor = true;
            btnDrivers.Click += btnDrivers_Click;
            // 
            // btnRoutes
            // 
            btnRoutes.Location = new Point(22, 67);
            btnRoutes.Name = "btnRoutes";
            btnRoutes.Size = new Size(160, 45);
            btnRoutes.TabIndex = 2;
            btnRoutes.Text = "Маршруты";
            btnRoutes.UseVisualStyleBackColor = true;
            btnRoutes.Click += btnRoutes_Click;
            // 
            // btnRides
            // 
            btnRides.Location = new Point(192, 67);
            btnRides.Name = "btnRides";
            btnRides.Size = new Size(160, 45);
            btnRides.TabIndex = 3;
            btnRides.Text = "Рейсы";
            btnRides.UseVisualStyleBackColor = true;
            btnRides.Click += btnRides_Click;
            // 
            // btnReports
            // 
            btnReports.Location = new Point(22, 122);
            btnReports.Name = "btnReports";
            btnReports.Size = new Size(160, 45);
            btnReports.TabIndex = 4;
            btnReports.Text = "Отчёты";
            btnReports.UseVisualStyleBackColor = true;
            btnReports.Click += btnReports_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = SystemColors.ActiveCaption;
            btnSave.Location = new Point(22, 187);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(160, 35);
            btnSave.TabIndex = 5;
            btnSave.Text = "Сохранить";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnLoad
            // 
            btnLoad.BackColor = SystemColors.ActiveCaption;
            btnLoad.ForeColor = SystemColors.ControlText;
            btnLoad.Location = new Point(192, 187);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(160, 35);
            btnLoad.TabIndex = 6;
            btnLoad.Text = "Загрузить";
            btnLoad.UseVisualStyleBackColor = false;
            btnLoad.Click += btnLoad_Click;
            // 
            // statusStrip1
            // 
            statusStrip1.Items.AddRange(new ToolStripItem[] { statusLabelFile, statusLabelCounts });
            statusStrip1.Location = new Point(0, 251);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(417, 22);
            statusStrip1.TabIndex = 7;
            statusStrip1.Text = "statusStrip1";
            // 
            // statusLabelFile
            // 
            statusLabelFile.Name = "statusLabelFile";
            statusLabelFile.Size = new Size(90, 17);
            statusLabelFile.Text = "Файл: data.json";
            // 
            // statusLabelCounts
            // 
            statusLabelCounts.Name = "statusLabelCounts";
            statusLabelCounts.Size = new Size(276, 17);
            statusLabelCounts.Text = "Автобусы: 0, Водители: 0, Маршруты: 0, Рейсы: 0";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(417, 273);
            Controls.Add(statusStrip1);
            Controls.Add(btnLoad);
            Controls.Add(btnSave);
            Controls.Add(btnReports);
            Controls.Add(btnRides);
            Controls.Add(btnRoutes);
            Controls.Add(btnDrivers);
            Controls.Add(btnBuses);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Учёт пассажирских автоперевозок";
            FormClosing += MainForm_FormClosing;
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnBuses;
        private Button btnDrivers;
        private Button btnRoutes;
        private Button btnRides;
        private Button btnReports;
        private Button btnSave;
        private Button btnLoad;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel statusLabelFile;
        private ToolStripStatusLabel statusLabelCounts;
    }
}
