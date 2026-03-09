using CodeHereReset.Models;
using CodeHereReset.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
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
    /// Interaction logic for MedicalRecordWindow.xaml
    /// </summary>
    public partial class MedicalRecordWindow : Window
    {
        private Appointments appointment;
        public MedicalRecordWindow(Appointments appt)
        {
            InitializeComponent();
            appointment = appt;
        }

        private void SaveRecord_Click(object sender, RoutedEventArgs e)
        {
            MedicalVisit visit = new MedicalVisit();
            visit.AppointmentId = appointment.AppointmentId;
            visit.PatientId = appointment.PatientId;
            visit.DoctorId = appointment.DoctorId;

            visit.Diagnosis = DiagnosisBox.Text;
            visit.Notes = NotesBox.Text;
            visit.Prescription = PrescriptionBox.Text;

            visit.VisitDate = DateTime.Now;

            MedicalRecordService service = new MedicalRecordService();
            service.MakeMedicalRecord(visit);


            MessageBox.Show("Medical record saved.");
            Appointment apptService = new Appointment();
            apptService.ChangeStatus(appointment.AppointmentId, "Done");


            this.Close();
        }
    }
}
