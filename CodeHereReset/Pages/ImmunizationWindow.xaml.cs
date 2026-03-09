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
using System.Collections.Generic;

namespace CodeHereReset.Pages
{
    public partial class ImmunizationWindow : Window
    {
        private int patientId;
        private ImmunizationService service = new ImmunizationService();

        public ImmunizationWindow(int patientId)
        {
            InitializeComponent();
            this.patientId = patientId;

            LoadImmunizations();
        }

        private void LoadImmunizations()
        {
            List<ImmunizationRecord> records =
                service.GetImmunizationsByPatient(patientId);

            dgImmunizations.ItemsSource = records;
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            AddImmunizationWindow win =
                new AddImmunizationWindow(patientId);

            win.ShowDialog();

            LoadImmunizations();
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadImmunizations();
        }
    }
}
