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
    /// Форма добавления/редактирования автобуса.
    /// Если в конструктор передан null — режим добавления.
    /// Если передан Bus — режим редактирования (поля заполняются).
    /// </summary>
    public partial class BusEditForm : Form
    {
        // Результат редактирования — готовый объект Bus
        // Заполняется при нажатии «OK». При «Отмена» остаётся null
        public Bus Result { get; private set; }

        public BusEditForm(Bus existing)
        {
            InitializeComponent();

            // Ограничения NumericUpDown
            numCapacity.Minimum = 1;
            numCapacity.Maximum = 150;
            numManufactureYear.Minimum = 1950;
            numManufactureYear.Maximum = DateTime.Now.Year;
            numRepairYear.Minimum = 1950;
            numRepairYear.Maximum = DateTime.Now.Year;
            numMileage.Minimum = 0;
            numMileage.Maximum = 1000000;

            if (existing == null)
            {
                // Режим добавления: значения по умолчанию
                Text = "Добавление автобуса";
                numManufactureYear.Value = DateTime.Now.Year;
                numRepairYear.Value = DateTime.Now.Year;
                numCapacity.Value = 30;
                chkHasRepair.Checked = false;
                numRepairYear.Enabled = false;
                txtPhotoPath.Text = "";
            }
            else
            {
                // Режим редактирования: заполняем поля текущими значениями
                Text = "Редактирование автобуса";
                txtStateNumber.Text = existing.StateNumber;
                txtBrandModel.Text = existing.BrandModel;
                numCapacity.Value = existing.Capacity;
                numManufactureYear.Value = existing.ManufactureYear;

                // Год капремонта может отсутствовать (null)
                chkHasRepair.Checked = existing.RepairYear.HasValue;
                if (existing.RepairYear.HasValue)
                    numRepairYear.Value = existing.RepairYear.Value;
                else
                    numRepairYear.Value = DateTime.Now.Year;
                numRepairYear.Enabled = chkHasRepair.Checked;

                numMileage.Value = (decimal)existing.Mileage;
                txtPhotoPath.Text = existing.PhotoPath;

                // Показываем фото, если путь задан и файл существует
                LoadPhoto(existing.PhotoPath);
            }
        }

        // Загружает фото в PictureBox. Если файла нет — очищает PictureBox
        private void LoadPhoto(string path)
        {
            // Сначала освобождаем предыдущее изображение (иначе файл будет заблокирован)
            if (picPhoto.Image != null)
            {
                picPhoto.Image.Dispose();
                picPhoto.Image = null;
            }

            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
                return;

            try
            {
                // Загружаем копию, чтобы не блокировать файл на диске
                using (Image img = Image.FromFile(path))
                {
                    picPhoto.Image = new Bitmap(img);
                }
            }
            catch
            {
                // Если файл повреждён или не картинка — просто не показываем
                picPhoto.Image = null;
            }
        }

        //Включить/выключить поле года капремонта
        private void chkHasRepair_CheckedChanged(object sender, EventArgs e)
        {
            numRepairYear.Enabled = chkHasRepair.Checked;
        }

        //Выбор файла фото через диалог.
        private void btnBrowsePhoto_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp|Все файлы|*.*";
                dlg.Title = "Выбор фотографии автобуса";

                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    txtPhotoPath.Text = dlg.FileName;
                    LoadPhoto(dlg.FileName);
                }
            }
        }

        //Создать объект Bus и закрыть форму с результатом OK
        private void btnOk_Click(object sender, EventArgs e)
        {
            try
            {
                // Создаём Bus
                Bus bus = new Bus(
                    txtStateNumber.Text,
                    txtBrandModel.Text,
                    (int)numCapacity.Value,
                    (int)numManufactureYear.Value,
                    chkHasRepair.Checked ? (int?)numRepairYear.Value : null,
                    (double)numMileage.Value,
                    txtPhotoPath.Text);

                Result = bus;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                // Показываем сообщение из сеттера Bus (например, «Госномер не может быть пустым»)
                MessageBox.Show(ex.Message, "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        //Отмена — закрыть без результата
        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        //Освобождаем изображение при закрытии формы
        private void BusEditForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (picPhoto.Image != null)
            {
                picPhoto.Image.Dispose();
                picPhoto.Image = null;
            }
        }
    }
}
