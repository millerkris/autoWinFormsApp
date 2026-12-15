namespace autoWinFormsApp
{
    partial class BusEditForm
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
            lblStateNumber = new Label();
            lblBrandModel = new Label();
            lblCapacity = new Label();
            lblManufactureYear = new Label();
            txtStateNumber = new TextBox();
            txtBrandModel = new TextBox();
            numCapacity = new NumericUpDown();
            numManufactureYear = new NumericUpDown();
            chkHasRepair = new CheckBox();
            numRepairYear = new NumericUpDown();
            lblMileage = new Label();
            numMileage = new NumericUpDown();
            lblPhotoPath = new Label();
            txtPhotoPath = new TextBox();
            btnBrowsePhoto = new Button();
            btnOk = new Button();
            btnCancel = new Button();
            picPhoto = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)numCapacity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numManufactureYear).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numRepairYear).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numMileage).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picPhoto).BeginInit();
            SuspendLayout();
            // 
            // lblStateNumber
            // 
            lblStateNumber.AutoSize = true;
            lblStateNumber.Location = new Point(12, 25);
            lblStateNumber.Name = "lblStateNumber";
            lblStateNumber.Size = new Size(65, 15);
            lblStateNumber.TabIndex = 0;
            lblStateNumber.Text = "Госномер:";
            // 
            // lblBrandModel
            // 
            lblBrandModel.AutoSize = true;
            lblBrandModel.Location = new Point(12, 66);
            lblBrandModel.Name = "lblBrandModel";
            lblBrandModel.Size = new Size(92, 15);
            lblBrandModel.TabIndex = 1;
            lblBrandModel.Text = "Марка/модель:";
            // 
            // lblCapacity
            // 
            lblCapacity.AutoSize = true;
            lblCapacity.Location = new Point(12, 105);
            lblCapacity.Name = "lblCapacity";
            lblCapacity.Size = new Size(38, 15);
            lblCapacity.TabIndex = 2;
            lblCapacity.Text = "Мест:";
            // 
            // lblManufactureYear
            // 
            lblManufactureYear.AutoSize = true;
            lblManufactureYear.Location = new Point(12, 146);
            lblManufactureYear.Name = "lblManufactureYear";
            lblManufactureYear.Size = new Size(78, 15);
            lblManufactureYear.TabIndex = 3;
            lblManufactureYear.Text = "Год выпуска:";
            // 
            // txtStateNumber
            // 
            txtStateNumber.Location = new Point(106, 17);
            txtStateNumber.Name = "txtStateNumber";
            txtStateNumber.Size = new Size(200, 23);
            txtStateNumber.TabIndex = 4;
            // 
            // txtBrandModel
            // 
            txtBrandModel.Location = new Point(106, 58);
            txtBrandModel.Name = "txtBrandModel";
            txtBrandModel.Size = new Size(200, 23);
            txtBrandModel.TabIndex = 5;
            // 
            // numCapacity
            // 
            numCapacity.Location = new Point(106, 97);
            numCapacity.Maximum = new decimal(new int[] { 150, 0, 0, 0 });
            numCapacity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numCapacity.Name = "numCapacity";
            numCapacity.Size = new Size(200, 23);
            numCapacity.TabIndex = 6;
            numCapacity.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // numManufactureYear
            // 
            numManufactureYear.Location = new Point(106, 138);
            numManufactureYear.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            numManufactureYear.Minimum = new decimal(new int[] { 1950, 0, 0, 0 });
            numManufactureYear.Name = "numManufactureYear";
            numManufactureYear.Size = new Size(200, 23);
            numManufactureYear.TabIndex = 7;
            numManufactureYear.Value = new decimal(new int[] { 1950, 0, 0, 0 });
            // 
            // chkHasRepair
            // 
            chkHasRepair.AutoSize = true;
            chkHasRepair.Location = new Point(12, 177);
            chkHasRepair.Name = "chkHasRepair";
            chkHasRepair.Size = new Size(112, 19);
            chkHasRepair.TabIndex = 8;
            chkHasRepair.Text = "Был капремонт";
            chkHasRepair.UseVisualStyleBackColor = true;
            chkHasRepair.CheckedChanged += chkHasRepair_CheckedChanged;
            // 
            // numRepairYear
            // 
            numRepairYear.Enabled = false;
            numRepairYear.Location = new Point(140, 173);
            numRepairYear.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            numRepairYear.Minimum = new decimal(new int[] { 1950, 0, 0, 0 });
            numRepairYear.Name = "numRepairYear";
            numRepairYear.Size = new Size(120, 23);
            numRepairYear.TabIndex = 9;
            numRepairYear.Value = new decimal(new int[] { 1950, 0, 0, 0 });
            // 
            // lblMileage
            // 
            lblMileage.AutoSize = true;
            lblMileage.Location = new Point(12, 214);
            lblMileage.Name = "lblMileage";
            lblMileage.Size = new Size(72, 15);
            lblMileage.TabIndex = 10;
            lblMileage.Text = "Пробег, км:";
            // 
            // numMileage
            // 
            numMileage.Location = new Point(106, 206);
            numMileage.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numMileage.Name = "numMileage";
            numMileage.Size = new Size(200, 23);
            numMileage.TabIndex = 11;
            // 
            // lblPhotoPath
            // 
            lblPhotoPath.AutoSize = true;
            lblPhotoPath.Location = new Point(16, 247);
            lblPhotoPath.Name = "lblPhotoPath";
            lblPhotoPath.Size = new Size(38, 15);
            lblPhotoPath.TabIndex = 12;
            lblPhotoPath.Text = "Фото:";
            // 
            // txtPhotoPath
            // 
            txtPhotoPath.Location = new Point(106, 239);
            txtPhotoPath.Name = "txtPhotoPath";
            txtPhotoPath.Size = new Size(150, 23);
            txtPhotoPath.TabIndex = 13;
            // 
            // btnBrowsePhoto
            // 
            btnBrowsePhoto.Location = new Point(262, 239);
            btnBrowsePhoto.Name = "btnBrowsePhoto";
            btnBrowsePhoto.Size = new Size(45, 25);
            btnBrowsePhoto.TabIndex = 14;
            btnBrowsePhoto.Text = "...";
            btnBrowsePhoto.UseVisualStyleBackColor = true;
            btnBrowsePhoto.Click += btnBrowsePhoto_Click;
            // 
            // btnOk
            // 
            btnOk.BackColor = SystemColors.ActiveCaption;
            btnOk.DialogResult = DialogResult.OK;
            btnOk.Location = new Point(12, 279);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(75, 23);
            btnOk.TabIndex = 15;
            btnOk.Text = "ОК";
            btnOk.UseVisualStyleBackColor = false;
            btnOk.Click += btnOk_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.LightCoral;
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(106, 279);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(75, 23);
            btnCancel.TabIndex = 16;
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // picPhoto
            // 
            picPhoto.Location = new Point(335, 12);
            picPhoto.Name = "picPhoto";
            picPhoto.Size = new Size(100, 150);
            picPhoto.SizeMode = PictureBoxSizeMode.Zoom;
            picPhoto.TabIndex = 17;
            picPhoto.TabStop = false;
            // 
            // BusEditForm
            // 
            AcceptButton = btnOk;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancel;
            ClientSize = new Size(447, 314);
            Controls.Add(picPhoto);
            Controls.Add(btnCancel);
            Controls.Add(btnOk);
            Controls.Add(btnBrowsePhoto);
            Controls.Add(txtPhotoPath);
            Controls.Add(lblPhotoPath);
            Controls.Add(numMileage);
            Controls.Add(lblMileage);
            Controls.Add(numRepairYear);
            Controls.Add(chkHasRepair);
            Controls.Add(numManufactureYear);
            Controls.Add(numCapacity);
            Controls.Add(txtBrandModel);
            Controls.Add(txtStateNumber);
            Controls.Add(lblManufactureYear);
            Controls.Add(lblCapacity);
            Controls.Add(lblBrandModel);
            Controls.Add(lblStateNumber);
            Name = "BusEditForm";
            Text = "Редактирование автобуса";
            ((System.ComponentModel.ISupportInitialize)numCapacity).EndInit();
            ((System.ComponentModel.ISupportInitialize)numManufactureYear).EndInit();
            ((System.ComponentModel.ISupportInitialize)numRepairYear).EndInit();
            ((System.ComponentModel.ISupportInitialize)numMileage).EndInit();
            ((System.ComponentModel.ISupportInitialize)picPhoto).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblStateNumber;
        private Label lblBrandModel;
        private Label lblCapacity;
        private Label lblManufactureYear;
        private TextBox txtStateNumber;
        private TextBox txtBrandModel;
        private NumericUpDown numCapacity;
        private NumericUpDown numManufactureYear;
        private CheckBox chkHasRepair;
        private NumericUpDown numRepairYear;
        private Label lblMileage;
        private NumericUpDown numMileage;
        private Label lblPhotoPath;
        private TextBox txtPhotoPath;
        private Button btnBrowsePhoto;
        private Button btnOk;
        private Button btnCancel;
        private PictureBox picPhoto;
    }
}