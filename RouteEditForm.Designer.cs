namespace autoWinFormsApp
{
    partial class RouteEditForm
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
            lblCode = new Label();
            txtCode = new TextBox();
            lblStartPoint = new Label();
            txtStartPoint = new TextBox();
            lblEndPoint = new Label();
            txtEndPoint = new TextBox();
            lblDepartureTime = new Label();
            dateTimeDeparture = new DateTimePicker();
            lblTravelTime = new Label();
            txtTravelTime = new TextBox();
            lblIntermediatePoints = new Label();
            listIntermediatePoints = new ListBox();
            txtNewPoint = new TextBox();
            btnAddPoint = new Button();
            btnRemovePoint = new Button();
            lblDepartureDays = new Label();
            listDepartureDays = new ListBox();
            numNewDay = new NumericUpDown();
            btnAddDay = new Button();
            btnRemoveDay = new Button();
            btnOk = new Button();
            btnCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)numNewDay).BeginInit();
            SuspendLayout();
            // 
            // lblCode
            // 
            lblCode.AutoSize = true;
            lblCode.Location = new Point(12, 23);
            lblCode.Name = "lblCode";
            lblCode.Size = new Size(44, 15);
            lblCode.TabIndex = 0;
            lblCode.Text = "Шифр:";
            // 
            // txtCode
            // 
            txtCode.Location = new Point(181, 15);
            txtCode.Name = "txtCode";
            txtCode.Size = new Size(200, 23);
            txtCode.TabIndex = 1;
            // 
            // lblStartPoint
            // 
            lblStartPoint.AutoSize = true;
            lblStartPoint.Location = new Point(12, 62);
            lblStartPoint.Name = "lblStartPoint";
            lblStartPoint.Size = new Size(108, 15);
            lblStartPoint.TabIndex = 2;
            lblStartPoint.Text = "Начальный пункт:";
            // 
            // txtStartPoint
            // 
            txtStartPoint.Location = new Point(181, 54);
            txtStartPoint.Name = "txtStartPoint";
            txtStartPoint.Size = new Size(200, 23);
            txtStartPoint.TabIndex = 3;
            // 
            // lblEndPoint
            // 
            lblEndPoint.AutoSize = true;
            lblEndPoint.Location = new Point(12, 101);
            lblEndPoint.Name = "lblEndPoint";
            lblEndPoint.Size = new Size(101, 15);
            lblEndPoint.TabIndex = 4;
            lblEndPoint.Text = "Конечный пункт:";
            // 
            // txtEndPoint
            // 
            txtEndPoint.Location = new Point(181, 93);
            txtEndPoint.Name = "txtEndPoint";
            txtEndPoint.Size = new Size(200, 23);
            txtEndPoint.TabIndex = 5;
            // 
            // lblDepartureTime
            // 
            lblDepartureTime.AutoSize = true;
            lblDepartureTime.Location = new Point(12, 139);
            lblDepartureTime.Name = "lblDepartureTime";
            lblDepartureTime.Size = new Size(119, 15);
            lblDepartureTime.TabIndex = 6;
            lblDepartureTime.Text = "Время отправления:";
            // 
            // dateTimeDeparture
            // 
            dateTimeDeparture.CustomFormat = "HH:mm";
            dateTimeDeparture.Format = DateTimePickerFormat.Custom;
            dateTimeDeparture.Location = new Point(181, 133);
            dateTimeDeparture.Name = "dateTimeDeparture";
            dateTimeDeparture.ShowUpDown = true;
            dateTimeDeparture.Size = new Size(200, 23);
            dateTimeDeparture.TabIndex = 7;
            // 
            // lblTravelTime
            // 
            lblTravelTime.AutoSize = true;
            lblTravelTime.Location = new Point(12, 184);
            lblTravelTime.Name = "lblTravelTime";
            lblTravelTime.Size = new Size(128, 15);
            lblTravelTime.TabIndex = 8;
            lblTravelTime.Text = "Время в пути (чч:мм):";
            // 
            // txtTravelTime
            // 
            txtTravelTime.Location = new Point(181, 176);
            txtTravelTime.Name = "txtTravelTime";
            txtTravelTime.Size = new Size(200, 23);
            txtTravelTime.TabIndex = 9;
            txtTravelTime.Text = "01:30";
            // 
            // lblIntermediatePoints
            // 
            lblIntermediatePoints.AutoSize = true;
            lblIntermediatePoints.Location = new Point(12, 223);
            lblIntermediatePoints.Name = "lblIntermediatePoints";
            lblIntermediatePoints.Size = new Size(147, 15);
            lblIntermediatePoints.TabIndex = 10;
            lblIntermediatePoints.Text = "Промежуточные пункты:";
            // 
            // listIntermediatePoints
            // 
            listIntermediatePoints.FormattingEnabled = true;
            listIntermediatePoints.ItemHeight = 15;
            listIntermediatePoints.Location = new Point(181, 222);
            listIntermediatePoints.Name = "listIntermediatePoints";
            listIntermediatePoints.Size = new Size(200, 94);
            listIntermediatePoints.TabIndex = 11;
            // 
            // txtNewPoint
            // 
            txtNewPoint.Location = new Point(181, 338);
            txtNewPoint.Name = "txtNewPoint";
            txtNewPoint.Size = new Size(150, 23);
            txtNewPoint.TabIndex = 12;
            // 
            // btnAddPoint
            // 
            btnAddPoint.Location = new Point(337, 338);
            btnAddPoint.Name = "btnAddPoint";
            btnAddPoint.Size = new Size(30, 25);
            btnAddPoint.TabIndex = 13;
            btnAddPoint.Text = "+";
            btnAddPoint.UseVisualStyleBackColor = true;
            btnAddPoint.Click += btnAddPoint_Click;
            // 
            // btnRemovePoint
            // 
            btnRemovePoint.Location = new Point(373, 338);
            btnRemovePoint.Name = "btnRemovePoint";
            btnRemovePoint.Size = new Size(30, 25);
            btnRemovePoint.TabIndex = 14;
            btnRemovePoint.Text = "-";
            btnRemovePoint.UseVisualStyleBackColor = true;
            btnRemovePoint.Click += btnRemovePoint_Click;
            // 
            // lblDepartureDays
            // 
            lblDepartureDays.AutoSize = true;
            lblDepartureDays.Location = new Point(12, 376);
            lblDepartureDays.Name = "lblDepartureDays";
            lblDepartureDays.Size = new Size(138, 15);
            lblDepartureDays.TabIndex = 15;
            lblDepartureDays.Text = "Дни отправления (1–31)";
            // 
            // listDepartureDays
            // 
            listDepartureDays.FormattingEnabled = true;
            listDepartureDays.ItemHeight = 15;
            listDepartureDays.Location = new Point(182, 378);
            listDepartureDays.Name = "listDepartureDays";
            listDepartureDays.Size = new Size(200, 94);
            listDepartureDays.TabIndex = 16;
            // 
            // numNewDay
            // 
            numNewDay.Location = new Point(182, 478);
            numNewDay.Maximum = new decimal(new int[] { 31, 0, 0, 0 });
            numNewDay.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numNewDay.Name = "numNewDay";
            numNewDay.Size = new Size(60, 23);
            numNewDay.TabIndex = 17;
            numNewDay.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnAddDay
            // 
            btnAddDay.Location = new Point(248, 478);
            btnAddDay.Name = "btnAddDay";
            btnAddDay.Size = new Size(30, 25);
            btnAddDay.TabIndex = 18;
            btnAddDay.Text = "+";
            btnAddDay.UseVisualStyleBackColor = true;
            btnAddDay.Click += btnAddDay_Click;
            // 
            // btnRemoveDay
            // 
            btnRemoveDay.Location = new Point(284, 478);
            btnRemoveDay.Name = "btnRemoveDay";
            btnRemoveDay.Size = new Size(30, 25);
            btnRemoveDay.TabIndex = 19;
            btnRemoveDay.Text = "-";
            btnRemoveDay.UseVisualStyleBackColor = true;
            btnRemoveDay.Click += btnRemoveDay_Click;
            // 
            // btnOk
            // 
            btnOk.BackColor = SystemColors.ActiveCaption;
            btnOk.DialogResult = DialogResult.OK;
            btnOk.Location = new Point(27, 521);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(75, 23);
            btnOk.TabIndex = 20;
            btnOk.Text = "ОК";
            btnOk.UseVisualStyleBackColor = false;
            btnOk.Click += btnOk_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.LightCoral;
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(119, 521);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(75, 23);
            btnCancel.TabIndex = 21;
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // RouteEditForm
            // 
            AcceptButton = btnOk;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancel;
            ClientSize = new Size(428, 554);
            Controls.Add(btnCancel);
            Controls.Add(btnOk);
            Controls.Add(btnRemoveDay);
            Controls.Add(btnAddDay);
            Controls.Add(numNewDay);
            Controls.Add(listDepartureDays);
            Controls.Add(lblDepartureDays);
            Controls.Add(btnRemovePoint);
            Controls.Add(btnAddPoint);
            Controls.Add(txtNewPoint);
            Controls.Add(listIntermediatePoints);
            Controls.Add(lblIntermediatePoints);
            Controls.Add(txtTravelTime);
            Controls.Add(lblTravelTime);
            Controls.Add(dateTimeDeparture);
            Controls.Add(lblDepartureTime);
            Controls.Add(txtEndPoint);
            Controls.Add(lblEndPoint);
            Controls.Add(txtStartPoint);
            Controls.Add(lblStartPoint);
            Controls.Add(txtCode);
            Controls.Add(lblCode);
            Name = "RouteEditForm";
            Text = "Редактирование маршрута";
            ((System.ComponentModel.ISupportInitialize)numNewDay).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCode;
        private TextBox txtCode;
        private Label lblStartPoint;
        private TextBox txtStartPoint;
        private Label lblEndPoint;
        private TextBox txtEndPoint;
        private Label lblDepartureTime;
        private DateTimePicker dateTimeDeparture;
        private Label lblTravelTime;
        private TextBox txtTravelTime;
        private Label lblIntermediatePoints;
        private ListBox listIntermediatePoints;
        private TextBox txtNewPoint;
        private Button btnAddPoint;
        private Button btnRemovePoint;
        private Label lblDepartureDays;
        private ListBox listDepartureDays;
        private NumericUpDown numNewDay;
        private Button btnAddDay;
        private Button btnRemoveDay;
        private Button btnOk;
        private Button btnCancel;
    }
}