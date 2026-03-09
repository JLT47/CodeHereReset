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
using CodeHereReset.Data;

namespace CodeHereReset.Pages
{
    public partial class AddImmunizationWindow : Window
    {
        private int patientId;
        private ImmunizationService service = new ImmunizationService();

        public AddImmunizationWindow(int patientId)
        {
            InitializeComponent();
            this.patientId = patientId;
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            ImmunizationRecord record = new ImmunizationRecord
            {
                PatientId = patientId,
                VaccineName = txtVaccine.Text,
                DateAdministered = dpDateAdministered.SelectedDate,
                NextDueDate = dpNextDue.SelectedDate,
                Notes = txtNotes.Text
            };

            service.AddImmunization(record);

            MessageBox.Show("Immunization record added.");

            this.Close();
        }
    }
}
