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
    /// Interaction logic for PatientsPage.xaml
    /// </summary>
    public partial class PatientsPage : Page
    {
        public PatientsPage()
        {
            InitializeComponent();
            searchPatient();
        }
        public void PatientsGrid_SelectionChanged(object sender, RoutedEventArgs e)
        {
            
        }
        public void Patients_Click(object sender, RoutedEventArgs e)
        {

        }
        public void SearchBox_TextChanged(object sender, RoutedEventArgs e)
        {
            searchPatient();
        }
        public void AddPatient_Click(object sender, RoutedEventArgs e)
        {
            searchPatient();
        }
        public void SavePatient_Click(object sender, RoutedEventArgs e)
        {
            if (!dpDOB.SelectedDate.HasValue)
            {
                MessageBox.Show("Please select a date of birth.");
                return;
            }

            DateTime dob = dpDOB.SelectedDate.Value;

            Patients newPatient = new Patients
            {
                FirstName = txtFirstName.Text,
                LastName = txtLastName.Text,
                Gender = txtGender.Text,
                Course = txtCourse.Text,
                Contact = txtContact.Text,
                Address = txtAddress.Text,
                DOB = dob,
            };

            PatientsService service = new PatientsService();
            service.AddPatient(newPatient);

            MessageBox.Show("Patient added successfully!");
        }
        public void Info_Click(object sender, RoutedEventArgs e)
        {
            Patients selectedPatient = (Patients)PatientsGrid.SelectedItem;

            if (selectedPatient == null)
            {
                MessageBox.Show("Please select a patient first.");
                return;
            }

            // Open PatientInfoWindow and pass the PatientId
            PatientWindow infoWindow = new PatientWindow(selectedPatient.PatientId);
            infoWindow.ShowDialog();
        }

        public void searchPatient()
        {
            string keyword = SearchBox.Text.Trim();


            PatientsService service = new PatientsService();
            List<Patients> results = service.SearchPatients(keyword);

            PatientsGrid.ItemsSource = results;
        }
    }
}
