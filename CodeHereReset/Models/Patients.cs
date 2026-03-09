using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodeHereReset.Models
{
    public class Patients
    {
        public int PatientId { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }
        public string Gender { get; set; }
        public string Course { get; set; }
        public string Contact { get; set; }

        public DateTime DOB { get; set; }
        public string Address { get; set; }

        public MedicalVisit LastVisit { get; set; }

        public string FullName
        {
            get { return FirstName + " " + LastName; }
        }

        public int Age
        {
            get
            {
                int age = DateTime.Today.Year - DOB.Year;

                if (DOB.Date > DateTime.Today.AddYears(-age))
                    age--;

                return age;
            }
        }
    }
}
