using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace UP1PR2
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private List<Client> clients = new List<Client>();

        public static List<Appointment> appointments = new List<Appointment>();

        private List<Trainer> trainers = new List<Trainer>()
        {
            new Trainer { LastName="Платонова", FirstName="Ева", MiddleName="Артёмовна", Specialty="Пилатес"},
            new Trainer { LastName="Кочетова", FirstName="Виктория", MiddleName="Макаровна", Specialty="Кроссфит"},
            new Trainer { LastName="Филиппова", FirstName="Ангелина", MiddleName="Антоновна", Specialty="Фитнес-ЙОГА"},
            new Trainer { LastName="Карасев", FirstName="Данил", MiddleName="Викторович", Specialty="Кроссфит"},
            new Trainer { LastName="Романова", FirstName="Александра", MiddleName="Евгеньевна", Specialty="Растяжка"},
            new Trainer { LastName="Смирнов", FirstName="Егор", MiddleName="Янович", Specialty="Силовая тренировка"},
            new Trainer { LastName="Андреева", FirstName="Светлана", MiddleName="Данииловна", Specialty="Аквааэробика"},
            new Trainer { LastName="Антонов", FirstName="Евгений", MiddleName="Евгеньевич", Specialty="Аквааэробика"},
            new Trainer { LastName="Романова", FirstName="Тамара", MiddleName="Дмитриевна", Specialty="Растяжка"},
            new Trainer { LastName="Фирсова", FirstName="Варвара", MiddleName="Антоновна", Specialty="Фитнес-ЙОГА"},
            new Trainer { LastName="Захаров", FirstName="Платон", MiddleName="Ярославович", Specialty="Зумба"},
            new Trainer { LastName="Смирнов", FirstName="Максим", MiddleName="Максимович", Specialty="Силовая тренировка"},
            new Trainer { LastName="Золотова", FirstName="Александра", MiddleName="Григорьевна", Specialty="Зумба"},
        };
        public MainWindow()
        {
            InitializeComponent();

            clients = JsonHelper.LoadClients();
            ClientList.ItemsSource = clients;
            AddButton.IsEnabled = true;
        }

        private void ClearFields()
        {
            LastNameBox.Text = "";
            FirstNameBox.Text = "";
            MiddleNameBox.Text = "";
            MaleRadio.IsChecked = false;
            FemaleRadio.IsChecked = false;
            BirthDatePicker.SelectedDate = null;
            AddressBox.Text = "";
            PhoneBox.Text = "";
            MembershipBox.Text = "";
        }
        private void NewClient_Click(object sender, RoutedEventArgs e)
        {
            ClientList.SelectedItem = null; // снимаем выбор
            ClearFields();                  // очищаем поля
            SetEditMode(false);             // разблокируем всё
            AddButton.IsEnabled = true;
        }

        private void SetEditMode(bool isEdit)
        {
            LastNameBox.IsEnabled = !isEdit;
            FirstNameBox.IsEnabled = !isEdit;
            MiddleNameBox.IsEnabled = !isEdit;
            MaleRadio.IsEnabled = !isEdit;
            FemaleRadio.IsEnabled = !isEdit;
            BirthDatePicker.IsEnabled = !isEdit;
            MembershipBox.IsEnabled = !isEdit;
        }

        // ДОБАВЛЕНИЕ
        private void AddClient_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateClient())
                return;

            Client client = new Client
            {
                LastName = LastNameBox.Text,
                FirstName = FirstNameBox.Text,
                MiddleName = MiddleNameBox.Text,
                Gender = MaleRadio.IsChecked == true ? "М" : "Ж",
                BirthDate = BirthDatePicker.SelectedDate.Value,
                Address = AddressBox.Text,
                Phone = PhoneBox.Text,
                MembershipNumber = MembershipBox.Text
            };

            clients.Add(client);
            RefreshList();

            JsonHelper.SaveClients(clients);
        }

        // ВЫБОР КЛИЕНТА
        private void ClientList_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (ClientList.SelectedItem is Client selected)
            {
                LastNameBox.Text = selected.LastName;
                FirstNameBox.Text = selected.FirstName;
                MiddleNameBox.Text = selected.MiddleName;
                if (selected.Gender == "М")
                    MaleRadio.IsChecked = true;
                else
                    FemaleRadio.IsChecked = true;
                BirthDatePicker.SelectedDate = selected.BirthDate;
                AddressBox.Text = selected.Address;
                PhoneBox.Text = selected.Phone;
                MembershipBox.Text = selected.MembershipNumber;
            }
            SetEditMode(true);
            AddButton.IsEnabled = false;
        }

        // РЕДАКТИРОВАНИЕ
        private void EditClient_Click(object sender, RoutedEventArgs e)
        {
            if (ClientList.SelectedItem is Client selected)
            {
                selected.Address = AddressBox.Text;
                selected.Phone = PhoneBox.Text;

                RefreshList();
                JsonHelper.SaveClients(clients);

                MessageBox.Show("Данные обновлены");
            }
            else
            {
                MessageBox.Show("Выберите клиента");
            }
        }

        // ОБНОВЛЕНИЕ СПИСКА
        private void RefreshList()
        {
            ClientList.ItemsSource = null;
            ClientList.ItemsSource = clients;
        }

        // ВАЛИДАЦИЯ
        private bool ValidateClient()
        {
            if (string.IsNullOrWhiteSpace(LastNameBox.Text) ||
                string.IsNullOrWhiteSpace(FirstNameBox.Text) ||
                string.IsNullOrWhiteSpace(MiddleNameBox.Text) ||
                string.IsNullOrWhiteSpace(AddressBox.Text) ||
                string.IsNullOrWhiteSpace(PhoneBox.Text) ||
                string.IsNullOrWhiteSpace(MembershipBox.Text))
            {
                MessageBox.Show("Заполните все поля!");
                return false;
            }

            if (!char.IsUpper(LastNameBox.Text[0]) ||
                !char.IsUpper(FirstNameBox.Text[0]) ||
                !char.IsUpper(MiddleNameBox.Text[0]))
            {
                MessageBox.Show("ФИО должно начинаться с заглавной буквы!");
                return false;
            }

            if (MaleRadio.IsChecked == false && FemaleRadio.IsChecked == false)
            {
                MessageBox.Show("Выберите пол!");
                return false;
            }

            if (BirthDatePicker.SelectedDate == null || BirthDatePicker.SelectedDate >= DateTime.Today)
            {
                MessageBox.Show("Дата рождения должна быть меньше сегодняшней!");
                return false;
            }

            if (PhoneBox.Text.Length != 11 || !PhoneBox.Text.All(char.IsDigit))
            {
                MessageBox.Show("Телефон должен содержать 11 цифр и только цифры!");
                return false;
            }

            if (MembershipBox.Text.Length != 8 || !MembershipBox.Text.All(char.IsDigit))
            {
                MessageBox.Show("Абонемент должен содержать 8 цифр!");
                return false;
            }

            return true;
        }

        private void AddAppointment_Click(object sender, RoutedEventArgs e)
        {
            if (ClientList.SelectedItem is Client selected)
            {
                AppointmentWindow window = new AppointmentWindow(selected, trainers);
                window.ShowDialog();
            }
            else
            {
                MessageBox.Show("Выберите клиента");
            }
        }

        private void ViewAppointments_Click(object sender, RoutedEventArgs e)
        {
            if (ClientList.SelectedItem is Client selected)
            {
                AppointmentsListWindow window = new AppointmentsListWindow(selected);
                window.ShowDialog();
            }
            else
            {
                MessageBox.Show("Выберите клиента");
            }
        }

    }
}
