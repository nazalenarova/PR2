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
using System.Windows.Shapes;
using System.Text.RegularExpressions;

namespace UP1PR2
{
    /// <summary>
    /// Логика взаимодействия для AppointmentWindow.xaml
    /// </summary>
    public partial class AppointmentWindow : Window
    {
        public Client SelectedClient;
        private List<Trainer> trainers;
        public AppointmentWindow(Client client, List<Trainer> trainersList)
        {
            InitializeComponent();

            SelectedClient = client;
            trainers = trainersList;

            ClientBox.Text = $"{client.LastName} {client.FirstName} {client.MiddleName}";

            SpecialtyBox.ItemsSource = trainers.Select(t => t.Specialty).Distinct().ToList();
        }

        private void SpecialtyBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (SpecialtyBox.SelectedItem == null)
                return;

            string spec = SpecialtyBox.SelectedItem.ToString();

            TrainerBox.ItemsSource = trainers.Where(t => t.Specialty == spec).ToList();
        }

        private bool IsValidTime(string time)
        {
            return Regex.IsMatch(time, @"^([01]\d|2[0-3]):([0-5]\d)$");
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (TrainerBox.SelectedItem == null ||
                DatePicker.SelectedDate == null ||
                string.IsNullOrWhiteSpace(TimeBox.Text))
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }

            if (!IsValidTime(TimeBox.Text))
            {
                MessageBox.Show("Введите время в формате 00:00");
                return;
            }

            int age = DateTime.Today.Year - SelectedClient.BirthDate.Year;

            if (SelectedClient.BirthDate > DateTime.Today.AddYears(-age))
            {
                age--;
            }

            if (age < 14)
            {
                MessageBox.Show("Клиенту должно быть минимум 14 лет!");
                return;
            }

            if (DatePicker.SelectedDate <= DateTime.Today)
            {
                MessageBox.Show("Можно записаться только на будущую дату!");
                return;
            }

            Appointment appointment = new Appointment
            {
                Client = SelectedClient,
                Trainer = (Trainer)TrainerBox.SelectedItem,
                Date = DatePicker.SelectedDate.Value,
                Time = TimeBox.Text
            };

            MainWindow.appointments.Add(appointment);

            MessageBox.Show("Клиент записан!");

            this.Close();
        }
    }
}
