using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodeHereReset.Models
{
    public class Doctor
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int SpecialtyId { get; set; }
        public int DoctorId { get; set; }
        public int UserId { get; set; }
        public string FullName
        {
            get { return FirstName + " " + LastName; }
        }

    }
}
