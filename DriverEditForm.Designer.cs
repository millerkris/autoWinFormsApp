namespace autoWinFormsApp
{
    partial class DriverEditForm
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
            lblEmployeeNumber = new Label();
            lblFullName = new Label();
            lblBirthYear = new Label();
            lblExperience = new Label();
            lblCategory = new Label();
            lblClassLevel = new Label();
            txtEmployeeNumber = new TextBox();
            txtFullName = new TextBox();
            numBirthYear = new NumericUpDown();
            numExperience = new NumericUpDown();
            comboCategory = new ComboBox();
            numClassLevel = new NumericUpDown();
            btnOk = new Button();
            btnCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)numBirthYear).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numExperience).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numClassLevel).BeginInit();
            SuspendLayout();
            // 
            // lblEmployeeNumber
            // 
            lblEmployeeNumber.AutoSize = true;
            lblEmployeeNumber.Location = new Point(11, 20);
            lblEmployeeNumber.Name = "lblEmployeeNumber";
            lblEmployeeNumber.Size = new Size(111, 15);
            lblEmployeeNumber.TabIndex = 0;
            lblEmployeeNumber.Text = "Табельный номер:";
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Location = new Point(11, 54);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(37, 15);
            lblFullName.TabIndex = 1;
            lblFullName.Text = "ФИО:";
            // 
            // lblBirthYear
            // 
            lblBirthYear.AutoSize = true;
            lblBirthYear.Location = new Point(11, 88);
            lblBirthYear.Name = "lblBirthYear";
            lblBirthYear.Size = new Size(87, 15);
            lblBirthYear.TabIndex = 2;
            lblBirthYear.Text = "Год рождения:";
            // 
            // lblExperience
            // 
            lblExperience.AutoSize = true;
            lblExperience.Location = new Point(11, 123);
            lblExperience.Name = "lblExperience";
            lblExperience.Size = new Size(62, 15);
            lblExperience.TabIndex = 3;
            lblExperience.Text = "Стаж, лет:";
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Location = new Point(11, 164);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(66, 15);
            lblCategory.TabIndex = 4;
            lblCategory.Text = "Категория:";
            // 
            // lblClassLevel
            // 
            lblClassLevel.AutoSize = true;
            lblClassLevel.Location = new Point(11, 201);
            lblClassLevel.Name = "lblClassLevel";
            lblClassLevel.Size = new Size(73, 15);
            lblClassLevel.TabIndex = 5;
            lblClassLevel.Text = "Классность:";
            // 
            // txtEmployeeNumber
            // 
            txtEmployeeNumber.Location = new Point(147, 12);
            txtEmployeeNumber.Name = "txtEmployeeNumber";
            txtEmployeeNumber.Size = new Size(200, 23);
            txtEmployeeNumber.TabIndex = 6;
            // 
            // txtFullName
            // 
            txtFullName.Location = new Point(147, 46);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(200, 23);
            txtFullName.TabIndex = 7;
            // 
            // numBirthYear
            // 
            numBirthYear.Location = new Point(147, 80);
            numBirthYear.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            numBirthYear.Minimum = new decimal(new int[] { 1940, 0, 0, 0 });
            numBirthYear.Name = "numBirthYear";
            numBirthYear.Size = new Size(120, 23);
            numBirthYear.TabIndex = 8;
            numBirthYear.Value = new decimal(new int[] { 1940, 0, 0, 0 });
            // 
            // numExperience
            // 
            numExperience.Location = new Point(147, 115);
            numExperience.Maximum = new decimal(new int[] { 60, 0, 0, 0 });
            numExperience.Name = "numExperience";
            numExperience.Size = new Size(120, 23);
            numExperience.TabIndex = 9;
            // 
            // comboCategory
            // 
            comboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            comboCategory.FormattingEnabled = true;
            comboCategory.Location = new Point(146, 156);
            comboCategory.Name = "comboCategory";
            comboCategory.Size = new Size(121, 23);
            comboCategory.TabIndex = 10;
            // 
            // numClassLevel
            // 
            numClassLevel.Location = new Point(147, 193);
            numClassLevel.Maximum = new decimal(new int[] { 3, 0, 0, 0 });
            numClassLevel.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numClassLevel.Name = "numClassLevel";
            numClassLevel.Size = new Size(120, 23);
            numClassLevel.TabIndex = 11;
            numClassLevel.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnOk
            // 
            btnOk.BackColor = SystemColors.ActiveCaption;
            btnOk.DialogResult = DialogResult.OK;
            btnOk.Location = new Point(12, 231);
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
            btnCancel.Location = new Point(107, 231);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(75, 23);
            btnCancel.TabIndex = 13;
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // DriverEditForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(384, 261);
            Controls.Add(btnCancel);
            Controls.Add(btnOk);
            Controls.Add(numClassLevel);
            Controls.Add(comboCategory);
            Controls.Add(numExperience);
            Controls.Add(numBirthYear);
            Controls.Add(txtFullName);
            Controls.Add(txtEmployeeNumber);
            Controls.Add(lblClassLevel);
            Controls.Add(lblCategory);
            Controls.Add(lblExperience);
            Controls.Add(lblBirthYear);
            Controls.Add(lblFullName);
            Controls.Add(lblEmployeeNumber);
            Name = "DriverEditForm";
            Text = "Редактирование водителя";
            ((System.ComponentModel.ISupportInitialize)numBirthYear).EndInit();
            ((System.ComponentModel.ISupportInitialize)numExperience).EndInit();
            ((System.ComponentModel.ISupportInitialize)numClassLevel).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblEmployeeNumber;
        private Label lblFullName;
        private Label lblBirthYear;
        private Label lblExperience;
        private Label lblCategory;
        private Label lblClassLevel;
        private TextBox txtEmployeeNumber;
        private TextBox txtFullName;
        private NumericUpDown numBirthYear;
        private NumericUpDown numExperience;
        private ComboBox comboCategory;
        private NumericUpDown numClassLevel;
        private Button btnOk;
        private Button btnCancel;
    }
}