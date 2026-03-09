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
using System.Windows.Shapes;

namespace CodeHereReset.Pages
{
    /// <summary>
    /// Interaction logic for AddSpecialtyWindow.xaml
    /// </summary>

    public partial class AddSpecialtyWindow : Window
    {
        SpecialtyService service = new SpecialtyService();

        public AddSpecialtyWindow()
        {
            InitializeComponent();
        }

        private void AddSpecialty_Click(object sender, RoutedEventArgs e)
        {
            Specialty specialty = new Specialty
            {
                Name = txtSpecialtyName.Text
            };

            service.AddSpecialty(specialty);

            MessageBox.Show("Specialty added successfully");

            txtSpecialtyName.Clear();
        }
    }
}
