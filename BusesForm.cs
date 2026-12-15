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
    /// Форма списка автобусов.
    /// Показывает таблицу автобусов и позволяет добавлять, редактировать, удалять.
    /// </summary>
    public partial class BusesForm : Form
    {
        // Хранилище всех данных (передаётся из MainForm)
        private TransportRepository transport;
        // Ссылка на главную форму
        private MainForm mainForm;

        public BusesForm(TransportRepository transport, MainForm mainForm)
        {
            InitializeComponent();
            this.transport = transport;
            this.mainForm = mainForm;

            // Заполняем таблицу при открытии
            RefreshGrid();
        }

        // Обновляет DataGridView списком автобусов
        private void RefreshGrid()
        {
            // Сбрасываем источник данных (иначе DataGridView может не обновиться)
            dataGridBuses.DataSource = null;

            // Новый список — копия Items (чтобы DataGridView не менял оригинал)
            dataGridBuses.DataSource = new List<Bus>(transport.Buses.Items);

            // Настройка колонок: заголовки на русском, скрытие ненужных
            if (dataGridBuses.Columns.Count > 0)
            {
                dataGridBuses.Columns["StateNumber"].HeaderText = "Госномер";
                dataGridBuses.Columns["BrandModel"].HeaderText = "Марка/модель";
                dataGridBuses.Columns["Capacity"].HeaderText = "Мест";
                dataGridBuses.Columns["ManufactureYear"].HeaderText = "Год выпуска";
                dataGridBuses.Columns["RepairYear"].HeaderText = "Год капремонта";
                dataGridBuses.Columns["Mileage"].HeaderText = "Пробег, км";
                dataGridBuses.Columns["PhotoPath"].HeaderText = "Фото";
                dataGridBuses.Columns["PhotoPath"].Visible = false; // путь к фото скрыть
            }
        }

        // Добавить автобус: открыть диалог, добавить в хранилище
        private void btnAdd_Click(object sender, EventArgs e)
        {
            // Открываем диалог для нового автобуса (null = новый)
            using (BusEditForm form = new BusEditForm(null))
            {
                // Если пользователь нажал «Отмена» — выходим
                if (form.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    // Добавляем в хранилище (проверка уникальности — в Repository.Add)
                    transport.Buses.Add(form.Result);

                    // Помечаем данные как изменённые (для сохранения при выходе)
                    mainForm.MarkDirty();

                    // Обновляем таблицу
                    RefreshGrid();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка",MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Редактировать выбранный автобус
        private void btnEdit_Click(object sender, EventArgs e)
        {
            // Проверка: выбрана ли строка
            if (dataGridBuses.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите автобус.", "Редактирование",MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Получаем выбранный объект Bus из строки
            Bus selected = (Bus)dataGridBuses.SelectedRows[0].DataBoundItem;

            // Открываем диалог с текущими данными
            using (BusEditForm form = new BusEditForm(selected))
            {
                if (form.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    // Обновляем: ключ — старый госномер (мог измениться в форме)
                    transport.Buses.Update(selected.StateNumber, form.Result);

                    mainForm.MarkDirty();
                    RefreshGrid();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка",MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Удалить выбранный автобус (с проверкой CanRemoveBus)
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridBuses.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите автобус.", "Удаление",MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Bus selected = (Bus)dataGridBuses.SelectedRows[0].DataBoundItem;

            // Проверка: есть ли рейсы с этим автобусом
            if (!transport.CanRemoveBus(selected.StateNumber))
            {
                MessageBox.Show("Нельзя удалить автобус: с ним есть рейсы. " + "Сначала удалите рейсы.", "Удаление", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Подтверждение удаления
            DialogResult r = MessageBox.Show($"Удалить автобус {selected.StateNumber}?", "Подтверждение",MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r != DialogResult.Yes)
                return;

            // Удаляем
            transport.Buses.Remove(selected.StateNumber);
            mainForm.MarkDirty();
            RefreshGrid();
        }

        // Обновить таблицу вручную
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        // Двойной клик по строке — редактирование
        private void dataGridBuses_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // e.RowIndex < 0 — клик по заголовку, игнорируем
            if (e.RowIndex >= 0)
                btnEdit_Click(sender, e);
        }
    }
}
