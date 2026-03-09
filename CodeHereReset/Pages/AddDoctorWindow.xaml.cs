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
using CodeHereReset.Services;


namespace CodeHereReset.Pages
{
    /// <summary>
    /// Interaction logic for AddDoctorWindow.xaml
    /// </summary>
    

    public partial class AddDoctorWindow : Window
    {
        DoctorService service = new DoctorService();
        List<DoctorAvailability> availabilities = new List<DoctorAvailability>();
        AvailabilityService availabilityService = new AvailabilityService();
        SpecialtiesList spec = new SpecialtiesList();

        public AddDoctorWindow()
        {
            InitializeComponent();
            cbSpecialty.DisplayMemberPath = "Title";
            cbSpecialty.SelectedValuePath = "ID";
            cbSpecialty.ItemsSource = spec.getSpecialtyList();


        }

        private void AddDoctor_Click(object sender, RoutedEventArgs e)
        {
            Doctor doctor = new Doctor
            {
                FirstName = txtFirstName.Text,
                LastName = txtLastName.Text,
                SpecialtyId = (int)cbSpecialty.SelectedValue
            };

            int doctorId = service.AddDoctor(doctor);
            foreach (var a in availabilities)
            {
                availabilityService.AddAvailability(
                    doctorId,
                    a.DayOfWeek,
                    a.StartTime,
                    a.EndTime
                );
            }

            MessageBox.Show("Doctor added successfully. ID: " + doctorId);
        }
        private void AddAvailability_Click(object sender, RoutedEventArgs e)
        {
            string day = ((ComboBoxItem)cbDay.SelectedItem).Content.ToString();

            TimeSpan start = TimeSpan.Parse(txtStartTime.Text);
            TimeSpan end = TimeSpan.Parse(txtEndTime.Text);

            DoctorAvailability availability = new DoctorAvailability
            {
                DayOfWeek = day,
                StartTime = start,
                EndTime = end
            };

            availabilities.Add(availability);

            availabilityList.Items.Add($"{day} {start} - {end}");

            txtStartTime.Clear();
            txtEndTime.Clear();
        }

    }
}
