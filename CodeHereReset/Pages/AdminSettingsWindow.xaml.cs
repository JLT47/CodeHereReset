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

namespace CodeHereReset.Pages
{
    /// <summary>
    /// Interaction logic for AdminSettingsWindow.xaml
    /// </summary>
    public partial class AdminSettingsWindow : Window
    {
        public AdminSettingsWindow()
        {
            InitializeComponent();
        }

        private void AddDoctor_Click(object sender, RoutedEventArgs e)
        {
            AddDoctorWindow window = new AddDoctorWindow();
            window.ShowDialog();
        }

        private void AddSpecialty_Click(object sender, RoutedEventArgs e)
        {
            AddSpecialtyWindow window = new AddSpecialtyWindow();
            window.ShowDialog();
        }
    }
}
