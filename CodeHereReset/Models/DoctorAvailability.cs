using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodeHereReset.Models
{
    public class DoctorAvailability
    {
        public int AvailabilityId { get; set; }

        public int DoctorId { get; set; }

        public string DayOfWeek { get; set; }

        public TimeSpan StartTime { get; set; }

        public TimeSpan EndTime { get; set; }
    }
}
