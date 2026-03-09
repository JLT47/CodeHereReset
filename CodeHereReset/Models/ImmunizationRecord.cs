using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodeHereReset.Models
{
    public class ImmunizationRecord
    {
        public int ImmunizationId { get; set; }

        public int PatientId { get; set; }

        public string VaccineName { get; set; }

        public DateTime? DateAdministered { get; set; }

        public DateTime? NextDueDate { get; set; }

        public string Notes { get; set; }
    }
}
