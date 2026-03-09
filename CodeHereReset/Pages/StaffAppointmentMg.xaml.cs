using CodeHereReset.Models;
using CodeHereReset.Services;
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
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CodeHereReset.Pages
{
    /// <summary>
    /// Interaction logic for StaffAppointmentMg.xaml
    /// </summary>
    public partial class StaffAppointmentMg : Page
    {
        public StaffAppointmentMg()
        {
            InitializeComponent();
            rbDoctor.Checked += FilterTypeChanged;
            rbStatus.Checked += FilterTypeChanged;
            LoadDoctors();
            cmbbox.SelectedIndex = 0;
        }

        private void FilterTypeChanged(object sender, RoutedEventArgs e)
        {
            if (rbDoctor.IsChecked == true)
            {
                LoadDoctors();
                cmbbox.SelectedIndex = 0;
            }
            else if (rbStatus.IsChecked == true)
            {
                LoadStatuses();
                cmbbox.SelectedIndex = 0;
            }
        }
        private void Search_Click(object sender, RoutedEventArgs e)
        {
            LoadAppointments();
        }
        private void MarkOngoing_Click(object sender, RoutedEventArgs e)
        {
            var appointment = (sender as Button).DataContext as Appointments;
            Appointment appt = new Appointment();
            appt.ChangeStatus(appointment.AppointmentId, "Ongoing");
            LoadAppointments();
        }
        private void MarkDone_Click(object sender, RoutedEventArgs e)
        {

            var appointment = (sender as Button).DataContext as Appointments;

            MedicalRecordWindow window = new MedicalRecordWindow(appointment);

            window.ShowDialog();
            LoadAppointments();
        }
        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            var appointment = (sender as Button).DataContext as Appointments;
            Appointment appt = new Appointment();
            appt.ChangeStatus(appointment.AppointmentId, "Cancelled");
            LoadAppointments();
        }
        private void MarkReview_Click(object sender, RoutedEventArgs e)
        {
            var appointment = (sender as Button).DataContext as Appointments;
            Appointment appt = new Appointment();
            appt.ChangeStatus(appointment.AppointmentId, "For Review");
            LoadAppointments();
        }
        private void LoadStatuses()
        {
            List<string> statuses = new List<string>()
            {
                "Booked",
                "Ongoing",
                "Done",
                "Cancelled",
                "Review",
                "Unknown"
            };

                    cmbbox.ItemsSource = statuses;
            cmbbox.DisplayMemberPath = "";
        }
        private void LoadDoctors()
        {
            DoctorService service = new DoctorService();
            List<Doctor> DocOck = new List<Doctor>();
            DocOck = service.GetDoctorsA();
            cmbbox.ItemsSource = DocOck;
            cmbbox.DisplayMemberPath = "FirstName";
            cmbbox.SelectedValuePath = "DoctorId";
        }
        private void LoadAppointments()
        {
            Appointment appointment = new Appointment();
            List<Appointments> appointlist = new List<Appointments>();

            if (rbDoctor.IsChecked == true)
            {
                if (cmbbox.SelectedValue == null)
                {
                    MessageBox.Show("No Doctor Picked");
                    return;
                }
                int doctorId = (int)cmbbox.SelectedValue;
                appointlist = appointment.GetWithTheTimesDoctor(doctorId);

                dgAppointments.ItemsSource = appointlist;
            }
            else if (rbDate.IsChecked == true)
            {
                if (dpFilterDate.SelectedDate == null)
                {
                    MessageBox.Show("No Date Picked");
                    return;
                }
                DateTime date = dpFilterDate.SelectedDate.Value;
                dgAppointments.ItemsSource = appointment.GetWithTheTimesDate(date);
            }
            else if (rbStatus.IsChecked == true)
            {

                string status = cmbbox.SelectedItem.ToString();

                dgAppointments.ItemsSource = appointment.GetWithTheTimesStatus(status);
            }
        }
    }
}
