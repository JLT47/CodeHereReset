using CodeHereReset.Models;
using CodeHereReset.Services;
using Microsoft.Data.SqlClient;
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
using CodeHereReset.Data;

namespace CodeHereReset.Pages
{
    /// <summary>
    /// Interaction logic for DashboardPage.xaml
    /// </summary>
    public partial class DashboardPage : Page
    {
        public DashboardPage()
        {
            InitializeComponent();
            LoadDashboardStats();
            Appointment appt = new Appointment();
            List<Appointments> appointments = appt.GetWithTheTimesDateA(DateTime.Today);
            dgRecentAppointments.ItemsSource = appointments;
        }
        private void LoadDashboardStats()
        {
            using (SqlConnection conn = new SqlConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();

                
                SqlCommand cmd1 = new SqlCommand(
                    "SELECT COUNT(*) FROM Appointments WHERE Status='For Review'", conn);
                txtForReview.Text = cmd1.ExecuteScalar().ToString();

                
                SqlCommand cmd2 = new SqlCommand(
                    "SELECT COUNT(*) FROM Appointments WHERE AppointmentDate = @today", conn);
                cmd2.Parameters.AddWithValue("@today", DateTime.Today);
                txtTodayAppointments.Text = cmd2.ExecuteScalar().ToString();

               
                SqlCommand cmd3 = new SqlCommand("SELECT COUNT(*) FROM Patients", conn);
                txtTotalPatients.Text = cmd3.ExecuteScalar().ToString();

                
                SqlCommand cmd4 = new SqlCommand("SELECT COUNT(*) FROM Doctors", conn);
                txtTotalDoctors.Text = cmd4.ExecuteScalar().ToString();
            }
        }
    }
}
