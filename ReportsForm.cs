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
    /// Форма отчётов
    /// </summary>
    public partial class ReportsForm : Form
    {
        // Хранилище данных 
        private TransportRepository transport;
        // Список всех отчётов 
        private List<Report> reports;

        public ReportsForm(TransportRepository transport)
        {
            InitializeComponent();
            this.transport = transport;

            // Создаём список отчётов
            reports = new List<Report>();
            reports.Add(new TotalRevenueReport());
            reports.Add(new RevenueByRouteReport());
            reports.Add(new RevenueByDriverReport());
            reports.Add(new BusLoadReport());

            // Заполняем ComboBox названиями отчётов
            comboReports.Items.Clear();
            foreach (Report report in reports)
                comboReports.Items.Add(report.Title);

            // Выбираем первый отчёт по умолчанию
            if (comboReports.Items.Count > 0)
                comboReports.SelectedIndex = 0;

            // Период по умолчанию — текущий месяц
            DateTime today = DateTime.Today;
            dateStart.Value = new DateTime(today.Year, today.Month, 1);
            dateEnd.Value = today;

            // Ограничения: не раньше 2000 года, не позже сегодня
            dateStart.MinDate = new DateTime(2000, 1, 1);
            dateStart.MaxDate = DateTime.Today;
            dateEnd.MinDate = new DateTime(2000, 1, 1);
            dateEnd.MaxDate = DateTime.Today;
        }

        // Сформировать выбранный отчёт за выбранный период
        private void btnGenerate_Click(object sender, EventArgs e)
        {
            // Проверка: выбран ли отчёт
            if (comboReports.SelectedIndex < 0)
            {
                MessageBox.Show("Выберите отчёт.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Берём период из DateTimePicker
            DateTime start = dateStart.Value.Date;
            DateTime end = dateEnd.Value.Date;

            // Проверка: начало не позже конца
            if (start > end)
            {
                MessageBox.Show("Дата начала не может быть позже даты конца.","Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Полиморфизм: вызываем Generate у Report, не зная конкретного типа
                Report selected = reports[comboReports.SelectedIndex];
                string text = selected.Generate(transport, start, end);

                // Выводим в TextBox
                textBoxReport.Text = text;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при формировании отчёта: " + ex.Message,"Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        
        }
    }
}
