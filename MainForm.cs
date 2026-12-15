using System;
using System.Windows.Forms;
using AutoLibrary;

namespace autoWinFormsApp
{
    public partial class MainForm : Form
    {
        // Путь к файлу данных (в папке с программой)
        private const string DataFile = "data.json";

        // Хранилище всех данных. Одно на всё приложение
        private TransportRepository transport;

        // Флаг: были ли изменения с момента последнего сохранения
        private bool isDirty = false;

        public MainForm()
        {
            InitializeComponent();

            // Создаём пустое хранилище
            transport = new TransportRepository();

            // Загружаем данные при старте (если файл есть)
            TryLoad();

            // Обновляем статусную строку
            UpdateStatus();
        }

        //Попытка загрузить данные при старте. Ошибки — в MessageBox.
        private void TryLoad()
        {
            try
            {
                transport.Load(DataFile);
                isDirty = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить данные: " + ex.Message, "Ошибка загрузки", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        //Обновляет статусную строку (файл и количество записей)
        private void UpdateStatus()
        {
            statusLabelFile.Text = "Файл: " + DataFile;
            statusLabelCounts.Text =
                $"Автобусы: {transport.Buses.Count}, " +
                $"Водители: {transport.Drivers.Count}, " +
                $"Маршруты: {transport.Routes.Count}, " +
                $"Рейсы: {transport.Rides.Count}";
        }

        //Помечает данные как изменённые и обновляет статус
        public void MarkDirty()
        {
            isDirty = true;
            UpdateStatus();
        }

        private void btnBuses_Click(object sender, EventArgs e)
        {
            using (BusesForm form = new BusesForm(transport, this))
                form.ShowDialog();
        }

        private void btnDrivers_Click(object sender, EventArgs e)
        {
            using (DriversForm form = new DriversForm(transport, this))
                form.ShowDialog();
        }

        private void btnRoutes_Click(object sender, EventArgs e)
        {
            using (RoutesForm form = new RoutesForm(transport, this))
                form.ShowDialog();
        }

        private void btnRides_Click(object sender, EventArgs e)
        {
            using (RidesForm form = new RidesForm(transport, this))
                form.ShowDialog();
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            using (ReportsForm form = new ReportsForm(transport))
                form.ShowDialog();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                transport.Save(DataFile);
                isDirty = false;
                MessageBox.Show("Данные сохранены в " + DataFile, "Сохранение", MessageBoxButtons.OK, MessageBoxIcon.Information);
                UpdateStatus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось сохранить данные: " + ex.Message, "Ошибка сохранения", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            if (isDirty)
            {
                DialogResult r = MessageBox.Show("Есть несохранённые изменения. Загрузить заново?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (r != DialogResult.Yes)
                    return;
            }

            try
            {
                transport.Load(DataFile);
                isDirty = false;
                UpdateStatus();
                MessageBox.Show("Данные загружены.", "Загрузка", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить данные: " + ex.Message, "Ошибка загрузки", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!isDirty)
                return;

            DialogResult r = MessageBox.Show("Есть несохранённые изменения. Сохранить перед выходом?", "Выход", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

            if (r == DialogResult.Cancel)
            {
                e.Cancel = true;   // отменить закрытие
                return;
            }

            if (r == DialogResult.Yes)
            {
                try
                {
                    transport.Save(DataFile);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Не удалось сохранить: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    e.Cancel = true;
                }
            }
        }

        
    }
}
