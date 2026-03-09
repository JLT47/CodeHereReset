using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodeHereReset.Models
{
    public class MedicalVisit
    {
        public int AppointmentId { get; set; }

        public int VisitId { get; set; }

        public int PatientId { get; set; }

        public int DoctorId { get; set; }

        public string DoctorName { get; set; }

        public DateTime VisitDate { get; set; }

        public string Diagnosis { get; set; }

        public string Notes { get; set; }

        public string Prescription { get; set; }
        public string PatientName { get; set; }
    }
}
