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
    /// Форма списка маршрутов
    /// Показывает таблицу маршрутов и позволяет добавлять, редактировать, удалять
    /// </summary>
    public partial class RoutesForm : Form
    {
        private TransportRepository transport;
        private MainForm mainForm;

        public RoutesForm(TransportRepository transport, MainForm mainForm)
        {
            InitializeComponent();
            this.transport = transport;
            this.mainForm = mainForm;

            RefreshGrid();
        }

        //Обновляет DataGridView списком маршрутов
        private void RefreshGrid()
        {
            // Сбрасываем источник данных
            dataGridRoutes.DataSource = null;

            // Новый список — копия Items
            dataGridRoutes.DataSource = new List<Route>(transport.Routes.Items);

            // Настройка колонок
            if (dataGridRoutes.Columns.Count > 0)
            {
                dataGridRoutes.Columns["Code"].HeaderText = "Шифр";
                dataGridRoutes.Columns["StartPoint"].HeaderText = "Начальный пункт";
                dataGridRoutes.Columns["EndPoint"].HeaderText = "Конечный пункт";
                dataGridRoutes.Columns["DepartureTime"].HeaderText = "Время отправления";
                dataGridRoutes.Columns["TravelTime"].HeaderText = "Время в пути";
            }

            //скрыть колонки промежуточных точек и дней отправления
            if (dataGridRoutes.Columns.Contains("IntermediatePoints"))
                dataGridRoutes.Columns["IntermediatePoints"].Visible = false;
            if (dataGridRoutes.Columns.Contains("DepartureDays"))
                dataGridRoutes.Columns["DepartureDays"].Visible = false;
        }

        //Добавить маршрут
        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (RouteEditForm form = new RouteEditForm(null))
            {
                if (form.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    transport.Routes.Add(form.Result);
                    mainForm.MarkDirty();
                    RefreshGrid();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка",MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        //Редактировать выбранный маршрут
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridRoutes.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите маршрут.", "Редактирование",MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Route selected = (Route)dataGridRoutes.SelectedRows[0].DataBoundItem;

            using (RouteEditForm form = new RouteEditForm(selected))
            {
                if (form.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    // Ключ — старый шифр (мог измениться в форме)
                    transport.Routes.Update(selected.Code, form.Result);
                    mainForm.MarkDirty();
                    RefreshGrid();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка",MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        //Удалить выбранный маршрут
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridRoutes.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите маршрут.", "Удаление",MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Route selected = (Route)dataGridRoutes.SelectedRows[0].DataBoundItem;

            // Проверка: есть ли рейсы с этим маршрутом.
            if (!transport.CanRemoveRoute(selected.Code))
            {
                MessageBox.Show("Нельзя удалить маршрут: с ним есть рейсы. " +"Сначала удалите рейсы.", "Удаление", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult r = MessageBox.Show( $"Удалить маршрут {selected.Code}?", "Подтверждение",MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r != DialogResult.Yes)
                return;

            transport.Routes.Remove(selected.Code);
            mainForm.MarkDirty();
            RefreshGrid();
        }

        //Обновить таблицу вручную
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        //Двойной клик по строке — редактирование
        private void dataGridRoutes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                btnEdit_Click(sender, e);
        }
    }
}
