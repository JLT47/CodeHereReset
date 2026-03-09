using CodeHereReset.Data;
using CodeHereReset.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodeHereReset.Services
{
    public class AvailabilityService
    {
        

        public AvailabilityM GetAvailability(int doctorId, int dayOfWeek)
        {
            using (SqlConnection conn = new SqlConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();

                string query =
                @"SELECT StartTime, EndTime
              FROM DoctorAvailability
              WHERE DoctorId = @DoctorId AND DayOfWeek = @Day";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@DoctorId", doctorId);
                cmd.Parameters.AddWithValue("@Day", dayOfWeek);

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    return new AvailabilityM
                    {
                        StartTime = (TimeSpan)reader["StartTime"],
                        EndTime = (TimeSpan)reader["EndTime"]
                    };
                }
            }

            return null;
        }
        public List<TimeSpan> GetBookedTimes(int doctorId, DateTime date)
        {

            List<TimeSpan> booked = new List<TimeSpan>();

            using (SqlConnection conn = new SqlConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();

                string query =
                @"SELECT AppointmentTime
                FROM Appointments
                WHERE DoctorId = @DoctorId
                  AND AppointmentDate = @Date
                  AND Status != @status1";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@DoctorId", doctorId);
                cmd.Parameters.AddWithValue("@Date", date);
                cmd.Parameters.AddWithValue("@status1", "Cancelled");;

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    booked.Add((TimeSpan)reader["AppointmentTime"]);
                }
            }

            return booked;
        }
        public List<TimeSpan> GenerateSlots(TimeSpan start, TimeSpan end)
        {
            List<TimeSpan> slots = new List<TimeSpan>();

            TimeSpan current = start;

            while (current < end)
            {
                slots.Add(current);
                current = current.Add(TimeSpan.FromMinutes(30));
            }

            return slots;
        }
        public List<TimeSpan> GetAvailableSlots(
            TimeSpan start,
            TimeSpan end,
            List<TimeSpan> booked)
        {
            var slots = GenerateSlots(start, end);

            return slots.Where(s => !booked.Contains(s)).ToList();
        }
        public void AddAvailability(int doctorId, string day, TimeSpan start, TimeSpan end)
        {
            using (SqlConnection conn = new SqlConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();
                int dayValue = (int)Enum.Parse(typeof(DayOfWeek), day);
                SqlCommand cmd = new SqlCommand("sp_AddDoctorAvailability", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@DoctorId", doctorId);
                cmd.Parameters.AddWithValue("@DayOfWeek", dayValue);
                cmd.Parameters.AddWithValue("@StartTime", start);
                cmd.Parameters.AddWithValue("@EndTime", end);

                cmd.ExecuteNonQuery();
            }
        }
    }
    
}
