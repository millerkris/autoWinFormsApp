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
    /// Форма списка рейсов.
    /// Показывает таблицу рейсов и позволяет добавлять, редактировать, удалять.
    /// </summary>
    public partial class RidesForm : Form
    {
        private TransportRepository transport;
        private MainForm mainForm;

        public RidesForm(TransportRepository transport, MainForm mainForm)
        {
            InitializeComponent();
            this.transport = transport;
            this.mainForm = mainForm;

            RefreshGrid();
        }

        //Обновляет DataGridView списком рейсов
        private void RefreshGrid()
        {
            dataGridRides.DataSource = null;
            dataGridRides.DataSource = new List<Ride>(transport.Rides.Items);

            if (dataGridRides.Columns.Count > 0)
            {
                dataGridRides.Columns["Id"].HeaderText = "№";
                dataGridRides.Columns["Date"].HeaderText = "Дата";
                dataGridRides.Columns["TicketsSold"].HeaderText = "Билетов";
                dataGridRides.Columns["Revenue"].HeaderText = "Выручка";

                // Ссылочные свойства (Route, Driver, Bus) — скрываем
                if (dataGridRides.Columns.Contains("Route"))
                    dataGridRides.Columns["Route"].Visible = false;
                if (dataGridRides.Columns.Contains("Driver"))
                    dataGridRides.Columns["Driver"].Visible = false;
                if (dataGridRides.Columns.Contains("Bus"))
                    dataGridRides.Columns["Bus"].Visible = false;
            }
        }

        //Добавить рейс
        private void btnAdd_Click(object sender, EventArgs e)
        {
            // Проверка: есть ли данные для выбора
            if (transport.Routes.Count == 0 || transport.Drivers.Count == 0 || transport.Buses.Count == 0)
            {
                MessageBox.Show("Сначала добавьте хотя бы один маршрут, одного водителя и один автобус.","Невозможно добавить рейс", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (RideEditForm form = new RideEditForm(transport, null))
            {
                if (form.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    transport.Rides.Add(form.Result);
                    mainForm.MarkDirty();
                    RefreshGrid();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка",MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        //Редактировать выбранный рейс
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridRides.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите рейс.", "Редактирование",MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Ride selected = (Ride)dataGridRides.SelectedRows[0].DataBoundItem;

            using (RideEditForm form = new RideEditForm(transport, selected))
            {
                if (form.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    // Ключ — Id рейса (он не меняется).
                    transport.Rides.Update(selected.Id.ToString(), form.Result);
                    mainForm.MarkDirty();
                    RefreshGrid();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        //Удалить выбранный рейс
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridRides.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите рейс.", "Удаление", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Ride selected = (Ride)dataGridRides.SelectedRows[0].DataBoundItem;

            DialogResult r = MessageBox.Show( $"Удалить рейс #{selected.Id} от {selected.Date:dd.MM.yyyy}?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r != DialogResult.Yes)
                return;

            transport.Rides.Remove(selected.Id.ToString());
            mainForm.MarkDirty();
            RefreshGrid();
        }

        //Обновить таблицу вручную
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        //Двойной клик по строке — редактирование
        private void dataGridRides_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                btnEdit_Click(sender, e);
        }
    }
}
