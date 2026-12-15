namespace autoWinFormsApp
{
    partial class RideEditForm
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
            lblDate = new Label();
            dateTimeDate = new DateTimePicker();
            lblRoute = new Label();
            comboRoute = new ComboBox();
            lblDriver = new Label();
            comboDriver = new ComboBox();
            lblBus = new Label();
            comboBus = new ComboBox();
            lblTicketsSold = new Label();
            numTicketsSold = new NumericUpDown();
            lblRevenue = new Label();
            numRevenue = new NumericUpDown();
            btnOk = new Button();
            btnCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)numTicketsSold).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numRevenue).BeginInit();
            SuspendLayout();
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Location = new Point(10, 10);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(35, 15);
            lblDate.TabIndex = 0;
            lblDate.Text = "Дата:";
            // 
            // dateTimeDate
            // 
            dateTimeDate.Format = DateTimePickerFormat.Short;
            dateTimeDate.Location = new Point(89, 10);
            dateTimeDate.MaxDate = new DateTime(2026, 12, 12, 0, 0, 0, 0);
            dateTimeDate.Name = "dateTimeDate";
            dateTimeDate.Size = new Size(200, 23);
            dateTimeDate.TabIndex = 1;
            dateTimeDate.Value = new DateTime(2026, 12, 12, 0, 0, 0, 0);
            // 
            // lblRoute
            // 
            lblRoute.AutoSize = true;
            lblRoute.Location = new Point(10, 45);
            lblRoute.Name = "lblRoute";
            lblRoute.Size = new Size(63, 15);
            lblRoute.TabIndex = 2;
            lblRoute.Text = "Маршрут:";
            // 
            // comboRoute
            // 
            comboRoute.DropDownStyle = ComboBoxStyle.DropDownList;
            comboRoute.FormattingEnabled = true;
            comboRoute.Location = new Point(89, 42);
            comboRoute.Name = "comboRoute";
            comboRoute.Size = new Size(300, 23);
            comboRoute.TabIndex = 3;
            // 
            // lblDriver
            // 
            lblDriver.AutoSize = true;
            lblDriver.Location = new Point(10, 85);
            lblDriver.Name = "lblDriver";
            lblDriver.Size = new Size(61, 15);
            lblDriver.TabIndex = 4;
            lblDriver.Text = "Водитель:";
            // 
            // comboDriver
            // 
            comboDriver.DropDownStyle = ComboBoxStyle.DropDownList;
            comboDriver.FormattingEnabled = true;
            comboDriver.Location = new Point(89, 77);
            comboDriver.Name = "comboDriver";
            comboDriver.Size = new Size(300, 23);
            comboDriver.TabIndex = 5;
            // 
            // lblBus
            // 
            lblBus.AutoSize = true;
            lblBus.Location = new Point(10, 121);
            lblBus.Name = "lblBus";
            lblBus.Size = new Size(55, 15);
            lblBus.TabIndex = 6;
            lblBus.Text = "Автобус:";
            // 
            // comboBus
            // 
            comboBus.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBus.FormattingEnabled = true;
            comboBus.Location = new Point(89, 113);
            comboBus.Name = "comboBus";
            comboBus.Size = new Size(300, 23);
            comboBus.TabIndex = 7;
            comboBus.SelectedIndexChanged += comboBus_SelectedIndexChanged;
            // 
            // lblTicketsSold
            // 
            lblTicketsSold.AutoSize = true;
            lblTicketsSold.Location = new Point(10, 156);
            lblTicketsSold.Name = "lblTicketsSold";
            lblTicketsSold.Size = new Size(55, 15);
            lblTicketsSold.TabIndex = 8;
            lblTicketsSold.Text = "Билетов:";
            // 
            // numTicketsSold
            // 
            numTicketsSold.Location = new Point(89, 148);
            numTicketsSold.Maximum = new decimal(new int[] { 150, 0, 0, 0 });
            numTicketsSold.Name = "numTicketsSold";
            numTicketsSold.Size = new Size(120, 23);
            numTicketsSold.TabIndex = 9;
            // 
            // lblRevenue
            // 
            lblRevenue.AutoSize = true;
            lblRevenue.Location = new Point(10, 191);
            lblRevenue.Name = "lblRevenue";
            lblRevenue.Size = new Size(58, 15);
            lblRevenue.TabIndex = 10;
            lblRevenue.Text = "Выручка:";
            // 
            // numRevenue
            // 
            numRevenue.DecimalPlaces = 2;
            numRevenue.Location = new Point(89, 183);
            numRevenue.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numRevenue.Name = "numRevenue";
            numRevenue.Size = new Size(120, 23);
            numRevenue.TabIndex = 11;
            // 
            // btnOk
            // 
            btnOk.BackColor = SystemColors.ActiveCaption;
            btnOk.DialogResult = DialogResult.OK;
            btnOk.Location = new Point(14, 276);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(75, 23);
            btnOk.TabIndex = 12;
            btnOk.Text = "ОК";
            btnOk.UseVisualStyleBackColor = false;
            btnOk.Click += btnOk_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.LightCoral;
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(111, 276);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(75, 23);
            btnCancel.TabIndex = 13;
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // RideEditForm
            // 
            AcceptButton = btnOk;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancel;
            ClientSize = new Size(484, 311);
            Controls.Add(btnCancel);
            Controls.Add(btnOk);
            Controls.Add(numRevenue);
            Controls.Add(lblRevenue);
            Controls.Add(numTicketsSold);
            Controls.Add(lblTicketsSold);
            Controls.Add(comboBus);
            Controls.Add(lblBus);
            Controls.Add(comboDriver);
            Controls.Add(lblDriver);
            Controls.Add(comboRoute);
            Controls.Add(lblRoute);
            Controls.Add(dateTimeDate);
            Controls.Add(lblDate);
            Name = "RideEditForm";
            Text = "Редактирование рейса";
            ((System.ComponentModel.ISupportInitialize)numTicketsSold).EndInit();
            ((System.ComponentModel.ISupportInitialize)numRevenue).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblDate;
        private DateTimePicker dateTimeDate;
        private Label lblRoute;
        private ComboBox comboRoute;
        private Label lblDriver;
        private ComboBox comboDriver;
        private Label lblBus;
        private ComboBox comboBus;
        private Label lblTicketsSold;
        private NumericUpDown numTicketsSold;
        private Label lblRevenue;
        private NumericUpDown numRevenue;
        private Button btnOk;
        private Button btnCancel;
    }
}