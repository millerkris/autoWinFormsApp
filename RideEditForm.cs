using AutoLibrary;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrackBar;

namespace autoWinFormsApp
{
    /// <summary>
    /// Форма добавления/редактирования рейса
    /// </summary>
    public partial class RideEditForm : Form
    {
        //Результат редактирования — готовый объект Ride
        public Ride Result { get; private set; }

        private TransportRepository transport;
        private Ride existingRide;

        public RideEditForm(TransportRepository transport, Ride existing)
        {
            InitializeComponent();
            this.transport = transport;
            this.existingRide = existing;

            // Ограничения NumericUpDown
            numTicketsSold.Minimum = 0;
            numTicketsSold.Maximum = 150;
            numRevenue.Minimum = 0;
            numRevenue.Maximum = 1000000;
            numRevenue.DecimalPlaces = 2;

            // Дата: не в будущем
            dateTimeDate.MaxDate = DateTime.Today;

            // Заполняем ComboBox
            // Маршруты: показываем Code
            comboRoute.DataSource = new List<Route>(transport.Routes.Items);
            comboRoute.DisplayMember = "Code";

            // Водители: показываем FullName
            comboDriver.DataSource = new List<Driver>(transport.Drivers.Items);
            comboDriver.DisplayMember = "FullName";

            // Автобусы: показываем StateNumber
            comboBus.DataSource = new List<Bus>(transport.Buses.Items);
            comboBus.DisplayMember = "StateNumber";

            if (existing == null)
            {
                // Режим добавления
                Text = "Добавление рейса";
                dateTimeDate.Value = DateTime.Today;
                numTicketsSold.Value = 0;
                numRevenue.Value = 0;
            }
            else
            {
                // Режим редактирования: заполняем поля
                Text = "Редактирование рейса";
                dateTimeDate.Value = existing.Date;
                numTicketsSold.Value = existing.TicketsSold;
                numRevenue.Value = existing.Revenue;

                // Выбираем соответствующие элементы в ComboBox
                comboRoute.SelectedItem = existing.Route;
                comboDriver.SelectedItem = existing.Driver;
                comboBus.SelectedItem = existing.Bus;
            }

            // Обновляем ограничение билетов под выбранный автобус
            UpdateTicketsMaximum();
        }

        //Обновляет максимальное число билетов в зависимости от вместимости выбранного автобуса
        private void UpdateTicketsMaximum()
        {
            Bus bus = comboBus.SelectedItem as Bus;
            if (bus != null)
            {
                numTicketsSold.Maximum = bus.Capacity;

                // Если текущее значение больше вместимости — уменьшаем
                if (numTicketsSold.Value > bus.Capacity)
                    numTicketsSold.Value = bus.Capacity;
            }
            else
            {
                numTicketsSold.Maximum = 150; // значение по умолчанию
            }
        }

        //При смене автобуса — обновить максимум билетов
        private void comboBus_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateTicketsMaximum();
        }

        //Создать объект Ride и закрыть форму с результатом OK
        private void btnOk_Click(object sender, EventArgs e)
        {
            try
            {
                // Проверка: выбраны ли маршрут, водитель, автобус
                if (comboRoute.SelectedItem == null)
                {
                    MessageBox.Show("Выберите маршрут.", "Ошибка ввода",MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (comboDriver.SelectedItem == null)
                {
                    MessageBox.Show("Выберите водителя.", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (comboBus.SelectedItem == null)
                {
                    MessageBox.Show("Выберите автобус.", "Ошибка ввода",MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Route route = (Route)comboRoute.SelectedItem;
                Driver driver = (Driver)comboDriver.SelectedItem;
                Bus bus = (Bus)comboBus.SelectedItem;

                // Берём значения из элементов формы
                DateTime rideDate = dateTimeDate.Value.Date;
                int rideTickets = (int)numTicketsSold.Value;
                decimal rideRevenue = numRevenue.Value;

                Ride ride;
                if (existingRide == null)
                {
                    // Новый рейс — Id генерируется
                    ride = new Ride(rideDate, route, driver, rideTickets, rideRevenue, bus);
                }
                else
                {
                    // Редактирование — сохраняем старый Id
                    ride = new Ride(existingRide.Id, rideDate, route, driver,
                                    rideTickets, rideRevenue, bus);
                }

                Result = ride;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                // Показываем сообщение из сеттера Ride
                MessageBox.Show(ex.Message, "Ошибка ввода",MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        //Отмена — закрыть без результата
        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
