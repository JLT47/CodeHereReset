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

namespace CodeHereReset.Pages
{
    /// <summary>
    /// Interaction logic for ReportsPage.xaml
    /// </summary>
    public partial class ReportsPage : Page
    {
        public ReportsPage()
        {
            InitializeComponent();
            rbFilterDate.IsChecked = true;
        }
        private void GenerateReport_Click(object sender, RoutedEventArgs e)
        {
            ReportService reportService = new ReportService();
            List<MedicalVisit> reportData = new List<MedicalVisit>();

            if (rbFilterPatient.IsChecked == true && cmbPatients.SelectedItem != null)
            {
                int patientId = ((Patients)cmbPatients.SelectedItem).PatientId;
                reportData = reportService.GetVisitsByPatient(patientId);
            }
            else if (rbFilterDate.IsChecked == true)
            {
                DateTime start = dpStartDate.SelectedDate ?? DateTime.Today.AddDays(-7);
                DateTime end = dpEndDate.SelectedDate ?? DateTime.Today;
                reportData = reportService.GetVisitsByDateRange(start, end);
            }
            else if (rbFilterDoctor.IsChecked == true)
            {
                int doctorId = ((Doctor)cmbDoctors.SelectedItem).DoctorId;
                reportData = reportService.GetVisitsByDoctor(doctorId);
            }

            dgReports.ItemsSource = reportData;
        }
        private void FilterTypeChanged(object sender, RoutedEventArgs e)
        {
            PatientsService Patient = new PatientsService();
            List<Patients> PL = new List<Patients>();
            List<Doctor> DL = new List<Doctor>();
            DoctorService doctorService = new DoctorService();
            if (rbFilterPatient.IsChecked == true)
            {
                cmbPatients.IsEnabled = true;
                cmbDoctors.IsEnabled = false;
                dpStartDate.IsEnabled = false;
                dpEndDate.IsEnabled = false;
                PL = Patient.AllPatients();
                cmbPatients.ItemsSource = PL;
            }
            else if (rbFilterDoctor.IsChecked == true)
            {
                cmbPatients.IsEnabled = false;
                cmbDoctors.IsEnabled = true;
                dpStartDate.IsEnabled = false;
                dpEndDate.IsEnabled = false;
                cmbDoctors.ItemsSource = doctorService.GetDoctorsA();
            }
            else if (rbFilterDate.IsChecked == true)
            {
                cmbPatients.IsEnabled = false;
                cmbDoctors.IsEnabled = false;
                dpStartDate.IsEnabled = true;
                dpEndDate.IsEnabled = true;
            }
        }
        private void PrintReport_Click(object sender, RoutedEventArgs e)
        {
            PrintDialog printDialog = new PrintDialog();

            if (printDialog.ShowDialog() == true)
            {
                printDialog.PrintVisual(dgReports, "Hospital Appointment Report");
            }
        }
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            cmbPatients.IsEnabled = true;
            cmbDoctors.IsEnabled = false;
        }
    }
}
