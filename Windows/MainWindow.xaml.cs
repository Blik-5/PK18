using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using PK18.HelperClasses;
using PK18.ModelClasses;

namespace PK18
{
    public partial class MainWindow : Window
    {
        private ModelEF model;
        private List<Users> users;
        private List<Auto> autos;

        public MainWindow()
        {
            InitializeComponent();

            model = new ModelEF();
            users = new List<Users>();
            autos = new List<Auto>();
        }

        private void ComboLoadData()  // Для 2-x комбобокса
        {
            comboBoxUsers.Items.Clear();
            users = model.Users.ToList();

            foreach (var item in users)
                comboBoxUsers.Items.Add($"{item.FullName} {item.PSeria} {item.PNumber}");

            comboBoxUsers.SelectedIndex = 0;

            autos = users[comboBoxUsers.SelectedIndex].Auto.ToList();
            comboBoxAutos.Items.Clear();

            foreach (var item in autos)
                comboBoxAutos.Items.Add($"{item.Model} {item.YearOfRelease.Value.Year} {item.VIN} ");

            comboBoxAutos.SelectedIndex = 0;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            ComboLoadData();
        }

        private void comboBoxUsers_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            autos = users[comboBoxUsers.SelectedIndex].Auto.ToList();
            comboBoxAutos.Items.Clear();

            foreach (var item in autos)
                comboBoxAutos.Items.Add($"{item.Model} {item.YearOfRelease.Value.Year} {item.VIN} ");

            comboBoxAutos.SelectedIndex = 0;
        }

        private void SaveDocument_Click(object sender, RoutedEventArgs e)
        {
            FolderBrowserDialog fbd = new FolderBrowserDialog();

            fbd.Description = "Выберете место хранения";

            if (System.Windows.Forms.DialogResult.OK == fbd.ShowDialog())
            {
                Users activeUser = users[comboBoxUsers.SelectedIndex];
                Auto activeAuto = activeUser.Auto.ToList()[comboBoxAutos.SelectedIndex];

                CreateDocument(
                    $@"{fbd.SelectedPath}\Купля-Продажа-Автомобиля-{activeUser.FullName}.docx",
                    activeUser,
                    activeAuto);

                System.Windows.MessageBox.Show("Файл сохранён");
            }
        }

        private void CreateDocument(string directorypath, Users users, Auto auto)
        {
            var today = DateTime.Now.ToShortDateString();

            WordHelper word = new WordHelper("ContractSale.docx");

            var items = new Dictionary<string, string> // Замена
            { 
                {"<Today>", today }, // текущая дата

                {"<FullName>", users.FullName }, // ФИО
                {"<DateOfBirth>", users.DateOfBirth.Value.ToShortDateString() },
                {"<Adress>", users.Adress },
                {"<PSeria>", users.PSeria.ToString() }, // Серия паспорта
                {"<PNumber>", users.PNumber.ToString() }, // Номер паспорта
                {"<PVidan>", users.PVidan },

                {"<ModelV>", auto.Model }, // Модель автомобиля
                {"<CategoryV>", auto.Category }, // Категория автомабиля
                {"<TypeV>", auto.TypeV }, // Тип автомобиля
                {"<RegistrationMark>", auto.RegistrationMark }, // Регистрацияонный номер
                {"<VIN>", auto.VIN }, // Код VIN
                {"<YearV>", auto.YearOfRelease.Value.ToString() }, // Год выпуска
                {"<EngineV>", auto.EngineNumber }, // Номер двигателя
                {"<ChassisV>", auto.Chassis }, // Шасси
                {"<BodyworkV>", auto.Bodywork }, // Кузов
                {"<ColourV>", auto.Color }, 
                {"<SeriaPV>", auto.SeriaPasport }, // Серия ПТС
                {"<NumberPV>", auto.NumbePasport }, // Номер ПТС
                {"<VidanPV>", auto.VidanPasport } // Кем выдан ПТС
            };
        }
    }
}
