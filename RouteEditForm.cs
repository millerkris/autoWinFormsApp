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
    /// Форма добавления/редактирования маршрута
    /// Промежуточные пункты и дни отправления редактируются через ListBox + кнопки
    /// </summary>
    public partial class RouteEditForm : Form
    {
        //Результат редактирования — готовый объект Route
        public Route Result { get; private set; }

        public RouteEditForm(Route existing)
        {
            InitializeComponent();

            // Ограничения NumericUpDown
            numNewDay.Minimum = 1;
            numNewDay.Maximum = 31;

            if (existing == null)
            {
                // Режим добавления
                Text = "Добавление маршрута";
                dateTimeDeparture.Value = DateTime.Today.AddHours(8); // 08:00
                txtTravelTime.Text = "01:30";
            }
            else
            {
                // Режим редактирования: заполняем поля
                Text = "Редактирование маршрута";
                txtCode.Text = existing.Code;
                txtStartPoint.Text = existing.StartPoint;
                txtEndPoint.Text = existing.EndPoint;

                // Время отправления: DateTimePicker хранит дату+время,
                // нам нужно только время — берём сегодняшнюю дату + время
                dateTimeDeparture.Value = DateTime.Today.Add(existing.DepartureTime.ToTimeSpan());

                // Время в пути: формат чч:мм
                txtTravelTime.Text = existing.TravelTime.ToString(@"hh\:mm");

                // Заполняем ListBox промежуточными пунктами
                listIntermediatePoints.Items.Clear();
                foreach (string point in existing.IntermediatePoints)
                    listIntermediatePoints.Items.Add(point);

                // Заполняем ListBox днями
                listDepartureDays.Items.Clear();
                foreach (int day in existing.DepartureDays)
                    listDepartureDays.Items.Add(day);
            }
        }

        //Добавить промежуточный пункт из txtNewPoint в listIntermediatePoints
        private void btnAddPoint_Click(object sender, EventArgs e)
        {
            string point = txtNewPoint.Text.Trim();

            // Проверка: не пустой
            if (string.IsNullOrWhiteSpace(point))
            {
                MessageBox.Show("Введите название пункта.", "Ошибка",MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Проверка: нет ли уже такого (без учёта регистра)
            foreach (object item in listIntermediatePoints.Items)
            {
                if (string.Equals(item.ToString(), point, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("Такой пункт уже есть.", "Ошибка",MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            // Добавляем и очищаем поле ввода
            listIntermediatePoints.Items.Add(point);
            txtNewPoint.Clear();
            txtNewPoint.Focus();
        }

        //Удалить выбранный промежуточный пункт
        private void btnRemovePoint_Click(object sender, EventArgs e)
        {
            if (listIntermediatePoints.SelectedIndex < 0)
            {
                MessageBox.Show("Выберите пункт для удаления.", "Ошибка",MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            listIntermediatePoints.Items.RemoveAt(listIntermediatePoints.SelectedIndex);
        }

        //Добавить день отправления из numNewDay в listDepartureDays
        private void btnAddDay_Click(object sender, EventArgs e)
        {
            int day = (int)numNewDay.Value;

            // Проверка: нет ли уже такого дня
            foreach (object item in listDepartureDays.Items)
            {
                if ((int)item == day)
                {
                    MessageBox.Show("Такой день уже есть.", "Ошибка",MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            // Добавляем и сортируем
            listDepartureDays.Items.Add(day);
            SortDayList();
        }

        //Удалить выбранный день отправления
        private void btnRemoveDay_Click(object sender, EventArgs e)
        {
            if (listDepartureDays.SelectedIndex < 0)
            {
                MessageBox.Show("Выберите день для удаления.", "Ошибка",MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            listDepartureDays.Items.RemoveAt(listDepartureDays.SelectedIndex);
        }

        //Сортирует дни в listDepartureDays по возрастанию
        private void SortDayList()
        {
            // Собираем все дни в List<int>
            List<int> days = new List<int>();
            foreach (object item in listDepartureDays.Items)
                days.Add((int)item);

            // Сортируем
            days.Sort();

            // Очищаем и заполняем заново
            listDepartureDays.Items.Clear();
            foreach (int d in days)
                listDepartureDays.Items.Add(d);
        }

        //Создать объект Route и закрыть форму с результатом OK
        private void btnOk_Click(object sender, EventArgs e)
        {
            try
            {
                // Парсим время в пути из строки "01:30"
                TimeSpan travelTime;
                if (!TimeSpan.TryParse(txtTravelTime.Text, out travelTime))
                {
                    MessageBox.Show("Время в пути должно быть в формате чч:мм (например, 01:30).", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Создаём маршрут
                Route route = new Route(
                    txtCode.Text,
                    txtStartPoint.Text,
                    txtEndPoint.Text,
                    TimeOnly.FromDateTime(dateTimeDeparture.Value),
                    travelTime);

                // Добавляем промежуточные пункты из ListBox
                foreach (object item in listIntermediatePoints.Items)
                    route.AddIntermediatePoint(item.ToString());

                // Добавляем дни отправления из ListBox
                foreach (object item in listDepartureDays.Items)
                    route.AddDepartureDay((int)item);

                Result = route;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                // Показываем сообщение из сеттера Route
                MessageBox.Show(ex.Message, "Ошибка ввода",MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
