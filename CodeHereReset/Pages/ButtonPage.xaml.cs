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
    /// Interaction logic for ButtonPage.xaml
    /// </summary>
    public partial class ButtonPage : Page
    {
        public ButtonPage()
        {
            InitializeComponent();
        }

        private void Dashboard_Click(object sender, RoutedEventArgs e)
        {
            var activeWindow = System.Windows.Application.Current.Windows
            .OfType<MainWindow>()
            .FirstOrDefault();
            if (activeWindow != null)
            {
                activeWindow.Dashboard_Click();
            }
            else
            {
               
                MessageBox.Show("NULL");
            }
        }
        private void Patients_Click(object sender, RoutedEventArgs e)
        {
            var activeWindow = System.Windows.Application.Current.Windows
            .OfType<MainWindow>()
            .FirstOrDefault();
            if (activeWindow != null)
            {
                activeWindow.Patients_Click();
            }
            else
            {
                
                MessageBox.Show("NULL");
            }
        }
        private void Appointments_Click(object sender, RoutedEventArgs e)
        {
            var activeWindow = System.Windows.Application.Current.Windows
            .OfType<MainWindow>()
            .FirstOrDefault();
            if (activeWindow != null)
            {
                activeWindow.Appointments_Click();
            }
            else
            {
               
                MessageBox.Show("NULL");
            }
        }

        private void Visits_Click(object sender, RoutedEventArgs e)
        {
            var activeWindow = System.Windows.Application.Current.Windows
            .OfType<MainWindow>()
            .FirstOrDefault();
            if (activeWindow != null)
            {
                activeWindow.Visits_Click();
            }
            else
            {
                
                MessageBox.Show("NULL");
            }

        }
        private void Reports_Click(object sender, RoutedEventArgs e)
        {
            var activeWindow = System.Windows.Application.Current.Windows
            .OfType<MainWindow>()
            .FirstOrDefault();
            if (activeWindow != null)
            {
                activeWindow.Reports_Click();
            }
            else
            {
               
                MessageBox.Show("NULL");
            }
        }
        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            
            var activeWindow = System.Windows.Application.Current.Windows
            .OfType<MainWindow>()
            .FirstOrDefault();
            if (activeWindow != null)
            {
                LoginWindow win = new LoginWindow();
                win.Show();
                activeWindow.Logout_Click();
                
                
            }
            else
            {

            }

        }
        private void AdminS_Click(object sender, RoutedEventArgs e)
        {

            AdminSettingsWindow Window = new AdminSettingsWindow();
            Window.ShowDialog();

        }
    }
}
