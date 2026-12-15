namespace autoWinFormsApp
{
    partial class RoutesForm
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
            dataGridRoutes = new DataGridView();
            panelButtons = new Panel();
            btnRefresh = new Button();
            btnDelete = new Button();
            btnEdit = new Button();
            btnAdd = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridRoutes).BeginInit();
            panelButtons.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridRoutes
            // 
            dataGridRoutes.AllowUserToAddRows = false;
            dataGridRoutes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridRoutes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridRoutes.Dock = DockStyle.Top;
            dataGridRoutes.Location = new Point(0, 0);
            dataGridRoutes.MultiSelect = false;
            dataGridRoutes.Name = "dataGridRoutes";
            dataGridRoutes.ReadOnly = true;
            dataGridRoutes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridRoutes.Size = new Size(784, 346);
            dataGridRoutes.TabIndex = 0;
            dataGridRoutes.CellContentClick += dataGridRoutes_CellContentClick;
            // 
            // panelButtons
            // 
            panelButtons.Controls.Add(btnRefresh);
            panelButtons.Controls.Add(btnDelete);
            panelButtons.Controls.Add(btnEdit);
            panelButtons.Controls.Add(btnAdd);
            panelButtons.Dock = DockStyle.Bottom;
            panelButtons.Location = new Point(0, 352);
            panelButtons.Name = "panelButtons";
            panelButtons.Size = new Size(784, 59);
            panelButtons.TabIndex = 1;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(347, 10);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(100, 30);
            btnRefresh.TabIndex = 3;
            btnRefresh.Text = "Обновить";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(237, 10);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(100, 30);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Удалить";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(120, 10);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(100, 30);
            btnEdit.TabIndex = 1;
            btnEdit.Text = "Редактировать";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(10, 10);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(100, 30);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "Добавить";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // RoutesForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 411);
            Controls.Add(panelButtons);
            Controls.Add(dataGridRoutes);
            Name = "RoutesForm";
            Text = "Список маршрутов";
            ((System.ComponentModel.ISupportInitialize)dataGridRoutes).EndInit();
            panelButtons.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridRoutes;
        private Panel panelButtons;
        private Button btnRefresh;
        private Button btnDelete;
        private Button btnEdit;
        private Button btnAdd;
    }
}
