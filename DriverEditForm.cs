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
    /// Форма добавления/редактирования водителя
    /// Если в конструктор передан null — режим добавления
    /// </summary>
    public partial class DriverEditForm : Form
    {
        //Результат редактирования — готовый объект Driver
        public Driver Result { get; private set; }

        public DriverEditForm(Driver existing)
        {
            InitializeComponent();

            // Ограничения NumericUpDown
            numBirthYear.Minimum = 1940;
            numBirthYear.Maximum = DateTime.Now.Year;
            numExperience.Minimum = 0;
            numExperience.Maximum = 60;
            numClassLevel.Minimum = 1;
            numClassLevel.Maximum = 3;

            // Заполняем ComboBox категориями (D и E)
            comboCategory.Items.Clear();
            comboCategory.Items.Add(DriverCategory.D);
            comboCategory.Items.Add(DriverCategory.E);

            if (existing == null)
            {
                // Режим добавления: значения по умолчанию
                Text = "Добавление водителя";
                numBirthYear.Value = 1980;
                numExperience.Value = 0;
                numClassLevel.Value = 1;
                comboCategory.SelectedIndex = 0;   // D по умолчанию
            }
            else
            {
                // Режим редактирования: заполняем поля
                Text = "Редактирование водителя";
                txtEmployeeNumber.Text = existing.EmployeeNumber;
                txtFullName.Text = existing.FullName;
                numBirthYear.Value = existing.BirthYear;
                numExperience.Value = existing.Experience;
                comboCategory.SelectedItem = existing.Category;
                numClassLevel.Value = existing.ClassLevel;
            }
        }

        //Создать объект Driver и закрыть форму с результатом OK
        private void btnOk_Click(object sender, EventArgs e)
        {
            try
            {
                // Проверка: выбрана ли категория
                if (comboCategory.SelectedItem == null)
                {
                    MessageBox.Show("Выберите категорию (D или E).", "Ошибка ввода",MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Создаём Driver. Все проверки — в сеттерах Driver
                Driver driver = new Driver(
                    txtEmployeeNumber.Text,
                    txtFullName.Text,
                    (int)numBirthYear.Value,
                    (int)numExperience.Value,
                    (DriverCategory)comboCategory.SelectedItem,
                    (int)numClassLevel.Value);

                Result = driver;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                // Показываем сообщение из сеттера Driver
                MessageBox.Show(ex.Message, "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
