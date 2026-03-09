using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CodeHereReset.Models;
using CodeHereReset.Data;

namespace CodeHereReset.Services
{
    public class Appointment
    {
        
        public void CreateAppointmentDefunct(int patientId, int doctorId, DateTime date, TimeSpan time)
        {
            using (SqlConnection conn = new SqlConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();

                string query = @"INSERT INTO Appointments 
                        (PatientId, DoctorId, AppointmentDate, AppointmentTime, Status)
                        VALUES (@patientId, @doctorId, @date, @time, 'Booked')";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@patientId", patientId);
                cmd.Parameters.AddWithValue("@doctorId", doctorId);
                cmd.Parameters.AddWithValue("@date", date);
                cmd.Parameters.AddWithValue("@time", time);

                cmd.ExecuteNonQuery();
            }
        }

        public List<Appointments> GetWithTheTimes()
        {

            List<TimeSpan> booked = new List<TimeSpan>();
            List<Appointments> AppointList = new List<Appointments>();

            using (SqlConnection conn = new SqlConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();

                string query =
                @"SELECT *
          FROM Appointments";

                SqlCommand cmd = new SqlCommand(query, conn);


                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    AppointList.Add(new Appointments()
                    {
                        AppointmentId = Convert.ToInt32(reader["AppointmentId"]),
                        PatientId = Convert.ToInt32(reader["PatientId"]),
                        DoctorId = Convert.ToInt32(reader["DoctorId"]),
                        AppointmentDate = (DateTime)reader["AppointmentDate"],
                        AppointmentTime = (TimeSpan)reader["AppointmentTime"],
                        Status = reader["Status"].ToString()

                    });
                }
            }

            return AppointList;
        }

        public List<Appointments> GetWithTheTimesDate(DateTime date)
        {

            List<Appointments> AppointList = new List<Appointments>();

            using (SqlConnection conn = new SqlConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();

                string query =
                @"SELECT *
          FROM Appointments Where AppointmentDate = @Date";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Date", date);

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    AppointList.Add(new Appointments()
                    {
                        AppointmentId = Convert.ToInt32(reader["AppointmentId"]),
                        PatientId = Convert.ToInt32(reader["PatientId"]),
                        DoctorId = Convert.ToInt32(reader["DoctorId"]),
                        AppointmentDate = (DateTime)reader["AppointmentDate"],
                        AppointmentTime = (TimeSpan)reader["AppointmentTime"],
                        Status = reader["Status"].ToString()

                    });
                }
            }

            return AppointList;
        }

        public List<Appointments> GetWithTheTimesDoctor(int doctorId)
        {

            List<TimeSpan> booked = new List<TimeSpan>();
            List<Appointments> AppointList = new List<Appointments>();

            using (SqlConnection conn = new SqlConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();

                string query =
                @"SELECT *
          FROM Appointments Where DoctorId=@doctorId";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@doctorId", doctorId);

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    AppointList.Add(new Appointments()
                    {
                        AppointmentId = Convert.ToInt32(reader["AppointmentId"]),
                        PatientId = Convert.ToInt32(reader["PatientId"]),
                        DoctorId = Convert.ToInt32(reader["DoctorId"]),
                        AppointmentDate = (DateTime)reader["AppointmentDate"],
                        AppointmentTime = (TimeSpan)reader["AppointmentTime"],
                        Status = reader["Status"].ToString()

                    });
                }
                return AppointList;
            }
        }
        public List<Appointments> GetWithTheTimesStatus(string status)
        {

            List<TimeSpan> booked = new List<TimeSpan>();
            List<Appointments> AppointList = new List<Appointments>();

            using (SqlConnection conn = new SqlConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();

                string query =
                @"SELECT *
          FROM Appointments Where Status=@status";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@status", status);

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    AppointList.Add(new Appointments()
                    {
                        AppointmentId = Convert.ToInt32(reader["AppointmentId"]),
                        PatientId = Convert.ToInt32(reader["PatientId"]),
                        DoctorId = Convert.ToInt32(reader["DoctorId"]),
                        AppointmentDate = (DateTime)reader["AppointmentDate"],
                        AppointmentTime = (TimeSpan)reader["AppointmentTime"],
                        Status = reader["Status"].ToString()

                    });
                }
                return AppointList;
            }


        }
        public void ChangeStatus(int appointmentId, string stat)
        {


            using (SqlConnection conn = new SqlConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();

                string query =
                @"UPDATE Appointments SET Status = @status Where AppointmentId=@apptId";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@status", stat);
                cmd.Parameters.AddWithValue("@apptId", appointmentId);

                cmd.ExecuteNonQuery();

            }
        }
        public void CreateAppointment(int patientId, int doctorId, DateTime date, TimeSpan time)
        {
            using (SqlConnection conn = new SqlConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();

                
                string checkPatient = "SELECT COUNT(*) FROM Patients WHERE PatientId=@patientId";
                using (SqlCommand cmdCheck = new SqlCommand(checkPatient, conn))
                {
                    cmdCheck.Parameters.AddWithValue("@patientId", patientId);
                    int count = (int)cmdCheck.ExecuteScalar();

                    if (count == 0)
                    {
                        throw new ArgumentException($"Patient ID {patientId} does not exist.");
                    }
                }

                
                string checkDoctor = "SELECT COUNT(*) FROM Doctors WHERE DoctorId=@doctorId";
                using (SqlCommand cmdCheckDoctor = new SqlCommand(checkDoctor, conn))
                {
                    cmdCheckDoctor.Parameters.AddWithValue("@doctorId", doctorId);
                    int docCount = (int)cmdCheckDoctor.ExecuteScalar();

                    if (docCount == 0)
                    {
                        throw new ArgumentException($"Doctor ID {doctorId} does not exist.");
                    }
                }

                // 3️⃣ Insert the appointment
                using (SqlCommand cmd = new SqlCommand("sp_CreateAppointment", conn))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;

                    // Add parameters
                    cmd.Parameters.AddWithValue("@PatientId", patientId);
                    cmd.Parameters.AddWithValue("@DoctorId", doctorId);
                    cmd.Parameters.AddWithValue("@AppointmentDate", date);
                    cmd.Parameters.AddWithValue("@AppointmentTime", time);

                    cmd.ExecuteNonQuery();
                }
            }
        }
        public List<Appointments> GetWithTheTimesDateA(DateTime date)
        {
            List<Appointments> AppointList = new List<Appointments>();

            using (SqlConnection conn = new SqlConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("sp_GetAppointmentsByDate", conn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@AppointmentDate", date);

                SqlDataReader reader = cmd.ExecuteReader();
             

                while (reader.Read())
                    {
                        AppointList.Add(new Appointments()
                        {
                            AppointmentId = Convert.ToInt32(reader["AppointmentId"]),
                            PatientId = Convert.ToInt32(reader["PatientId"]),
                            DoctorId = Convert.ToInt32(reader["DoctorId"]),
                            AppointmentDate = (DateTime)reader["AppointmentDate"],
                            AppointmentTime = (TimeSpan)reader["AppointmentTime"],
                            Status = reader["Status"].ToString(),
                            PatientName = reader["PatientFirst"].ToString() + " " + reader["PatientLast"].ToString(),
                            DoctorName = reader["DoctorFirst"].ToString() + " " + reader["DoctorLast"].ToString()
                        });
                    }
                }
            return AppointList;
        }

            
        }
    }


