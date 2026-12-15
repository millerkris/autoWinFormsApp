using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AutoLibrary;

namespace autoWinFormsApp
{
    /// <summary>
    /// Форма списка водителей
    /// Показывает таблицу водителей и позволяет добавлять, редактировать, удалять
    /// </summary>
    public partial class DriversForm : Form
    {
        // Хранилище всех данных (передаётся из MainForm)
        private TransportRepository transport;
        // Ссылка на главную форму (для MarkDirty)
        private MainForm mainForm;

        public DriversForm(TransportRepository transport, MainForm mainForm)
        {
            InitializeComponent();
            this.transport = transport;
            this.mainForm = mainForm;

            RefreshGrid();
        }

        //Обновляет DataGridView списком водителей
        private void RefreshGrid()
        {
            // Сбрасываем источник данных (иначе DataGridView может не обновиться)
            dataGridDrivers.DataSource = null;

            // Новый список — копия Items
            dataGridDrivers.DataSource = new List<Driver>(transport.Drivers.Items);

            // Настройка колонок
            if (dataGridDrivers.Columns.Count > 0)
            {
                dataGridDrivers.Columns["EmployeeNumber"].HeaderText = "Табельный номер";
                dataGridDrivers.Columns["FullName"].HeaderText = "ФИО";
                dataGridDrivers.Columns["BirthYear"].HeaderText = "Год рождения";
                dataGridDrivers.Columns["Experience"].HeaderText = "Стаж, лет";
                dataGridDrivers.Columns["Category"].HeaderText = "Категория";
                dataGridDrivers.Columns["ClassLevel"].HeaderText = "Классность";
            }
        }

        //Добавить водителя
        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (DriverEditForm form = new DriverEditForm(null))
            {
                if (form.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    transport.Drivers.Add(form.Result);
                    mainForm.MarkDirty();
                    RefreshGrid();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка",MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        //Редактировать выбранного водителя
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridDrivers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите водителя.", "Редактирование",MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Driver selected = (Driver)dataGridDrivers.SelectedRows[0].DataBoundItem;

            using (DriverEditForm form = new DriverEditForm(selected))
            {
                if (form.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    // Ключ — старый табельный номер (мог измениться в форме)
                    transport.Drivers.Update(selected.EmployeeNumber, form.Result);
                    mainForm.MarkDirty();
                    RefreshGrid();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        //Удалить выбранного водителя
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridDrivers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите водителя.", "Удаление",MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Driver selected = (Driver)dataGridDrivers.SelectedRows[0].DataBoundItem;

            // Проверка: есть ли рейсы с этим водителем
            if (!transport.CanRemoveDriver(selected.EmployeeNumber))
            {
                MessageBox.Show("Нельзя удалить водителя: с ним есть рейсы. " +"Сначала удалите рейсы.", "Удаление",MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult r = MessageBox.Show( $"Удалить водителя {selected.FullName}?", "Подтверждение",MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r != DialogResult.Yes)
                return;

            transport.Drivers.Remove(selected.EmployeeNumber);
            mainForm.MarkDirty();
            RefreshGrid();
        }

        //Обновить таблицу вручную
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        //Двойной клик по строке — редактирование
        private void dataGridDrivers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                btnEdit_Click(sender, e);
        }
    }
}
