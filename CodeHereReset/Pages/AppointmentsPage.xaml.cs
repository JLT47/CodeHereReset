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
using CodeHereReset.Models;
using CodeHereReset.Data;

namespace CodeHereReset.Pages
{
    /// <summary>
    /// Interaction logic for AppointmentsPage.xaml
    /// </summary>
    public partial class AppointmentsPage : Page
    {

        public AppointmentsPage()
        {
            InitializeComponent();
            dpDate.SelectedDate = DateTime.Now;
            SpecialtiesDN();
            dpDate.BlackoutDates.AddDatesInPast();
            dpDate.DisplayDateStart = DateTime.Now.AddDays(1);
            dpDate.DisplayDateEnd = DateTime.Now.AddDays(8);





        }



        private void SpecialtiesDN()
        {

            SpecialtiesList listofSpecialties = new SpecialtiesList();
            cmbSpecialty.ItemsSource = listofSpecialties.getSpecialtyList();


        }
        private void CmbSpecialty_Changed(object sender, RoutedEventArgs e)
        {
            int specialtyId = (int)cmbSpecialty.SelectedValue;
            DoctorService listofDoctors = new DoctorService();
            lstDoctors.ItemsSource = listofDoctors.GetDoctors(specialtyId);
        }

        private void Doctor_Changed(object sender, RoutedEventArgs e)
        {

        }

        private void Dashboard_Click(object sender, RoutedEventArgs e)
        {
            Availability_Check();

        }

        private void Availability_Check()
        {
            if (lstDoctors.SelectedValue == null)
            {
                MessageBox.Show("Select a doctor first.");
                return;
            }


            DateTime selectedDate = dpDate.SelectedDate.Value;
            int doctorId = (int)lstDoctors.SelectedValue;

            int dayOfWeek = (int)selectedDate.DayOfWeek;

            AvailabilityService service = new AvailabilityService();

            AvailabilityM availability = service.GetAvailability(doctorId, dayOfWeek);

            if (availability == null)
            {
                MessageBox.Show("No Availability that day");
                return;
            }

            var bookedTimes = service.GetBookedTimes(doctorId, selectedDate);

            var slots = service.GetAvailableSlots(
                availability.StartTime,
                availability.EndTime,
                bookedTimes
            );

            var slotStrings = slots.Select(s => s.ToString(@"hh\:mm")).ToList();
            TimeslotList.ItemsSource = slotStrings;
        }



       
        private void BookA_Click(object sender, RoutedEventArgs e)
        {
            if (lstDoctors.SelectedValue == null)
            {
                MessageBox.Show("Select a doctor first.");
                return;
            }

            int doctorId = (int)lstDoctors.SelectedValue;

            if (!dpDate.SelectedDate.HasValue)
            {
                MessageBox.Show("Select a date first.");
                return;
            }

            DateTime date = dpDate.SelectedDate.Value;

            if (TimeslotList.SelectedItem == null)
            {
                MessageBox.Show("Select a time slot first.");
                return;
            }

            string selectedTime = TimeslotList.SelectedItem.ToString();
            TimeSpan time = TimeSpan.Parse(selectedTime);

            int patientId = 0;

            if (rbPatientID.IsChecked == true)
            {
                if (!int.TryParse(PatientIdBox.Text, out patientId))
                {
                    MessageBox.Show("Enter a valid Patient ID.");
                    return;
                }
                patientId = Convert.ToInt32(PatientIdBox.Text);
            }
            else if (rbPatientName.IsChecked == true)
            {
                if (PatientList.SelectedItem == null)
                {
                    MessageBox.Show("Select a patient from the list.");
                    return;
                }

                Patients selectedPatient = (Patients)PatientList.SelectedItem;
                patientId = selectedPatient.PatientId;
            }

            Appointment service = new Appointment();
            try
            {
                service.CreateAppointment(patientId, doctorId, date, time);
                MessageBox.Show("Appointment booked!");
                Availability_Check();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Booking Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
        private void PatientSearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            PatientsService service = new PatientsService();

            var patients = service.SearchPatients(PatientSearchBox.Text);

            PatientList.ItemsSource = patients;
        }
        private void PatientList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Patients selectedPatient = PatientList.SelectedItem as Patients;

            if (selectedPatient != null)
            {
                PatientIdBox.Text = selectedPatient.PatientId.ToString();
            }
        }


    }
}
