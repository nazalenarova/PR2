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

namespace UP1PR2
{
    /// <summary>
    /// Логика взаимодействия для AppointmentsListWindow.xaml
    /// </summary>
    public partial class AppointmentsListWindow : Window
    {
        private Client SelectedClient;
        public AppointmentsListWindow(Client client)
        {
            InitializeComponent();

            SelectedClient = client;

            ClientText.Text = $"{client.LastName} {client.FirstName} {client.MiddleName}";

            LoadAppointments();
        }

        private void LoadAppointments()
        {
            var list = MainWindow.appointments.Where(a => a.Client == SelectedClient).ToList();

            AppointmentsList.ItemsSource = list;
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (AppointmentsList.SelectedItem is Appointment selected)
            {
                MainWindow.appointments.Remove(selected);
                LoadAppointments();
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
