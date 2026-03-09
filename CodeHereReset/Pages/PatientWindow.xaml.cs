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
using System.Windows.Shapes;
using CodeHereReset.Models;

namespace CodeHereReset.Pages
{
    /// <summary>
    /// Interaction logic for PatientWindow.xaml
    /// </summary>
    public partial class PatientWindow : Window
    {
        private int patientId;
        public PatientWindow(int PatientId)
        {
            InitializeComponent();
            PatientsService pasyente = new PatientsService();
            Patients patent = new Patients();
            patent = pasyente.SearchPatientSpec(PatientId);
            MedicalRecordService visitService = new MedicalRecordService();
            patent.LastVisit = visitService.GetLastVisit(patent.PatientId);
            DataContext = patent;
            var allVisits = visitService.GetAllVisits(patent.PatientId);
            dgVisitHistory.ItemsSource = allVisits;
            this.patientId = PatientId;
        }
        public void ViewFullVisit_Click(object sender, RoutedEventArgs e)
        {

        }
        public void Close_Click(object sender, RoutedEventArgs e)
        {

        }
        public void Vaccine_Click(object sender, RoutedEventArgs e)
        {
            ImmunizationWindow win =
                new ImmunizationWindow(patientId);
            win.ShowDialog();
        }
    }
    
}
