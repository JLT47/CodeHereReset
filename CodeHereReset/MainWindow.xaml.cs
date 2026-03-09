
using CodeHereReset.Pages;
using System.Data;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace CodeHereReset
{

    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private string userRole;
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new DashboardPage());
            ButtonFrame.Navigate(new ButtonPage());
            


        }

        private void ConfigureAccess()
        {
            if (userRole == "Nurse")
            {
                // Example: disable reports button
                // btnReports.IsEnabled = false;
            }
        }


        public void Dashboard_Click()
        {
            MainFrame.Navigate(new DashboardPage());
        }
        public void Patients_Click()
        {
            MainFrame.Navigate(new PatientsPage());
        }
        public void Appointments_Click()
        {
            MainFrame.Navigate(new AppointmentsPage());

        }
        public void Visits_Click()
        {
            MainFrame.Navigate(new StaffAppointmentMg());
        }
        public void Reports_Click()
        {
            MainFrame.Navigate(new ReportsPage());
        }
        public void Logout_Click()
        {
            this.Close();
        }
    }
    

    }

