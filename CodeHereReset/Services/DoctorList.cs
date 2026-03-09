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
    public class DoctorService
    {
        
        public List<Doctor> GetDoctors(int index)
        {
            List<Doctor> doctors = new List<Doctor>();
            using (SqlConnection conn = new SqlConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();

                string query = "SELECT * FROM Doctors Where SpecialtyId=@Id ";


                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", index);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            // Access columns by name or index
                            string name1 = reader["FirstName"].ToString();
                            string name2 = reader["LastName"].ToString();
                            doctors.Add(new Doctor()
                            {
                                FirstName = name1,
                                LastName = name2,
                                DoctorId = Convert.ToInt32(reader["DoctorId"]),
                                SpecialtyId = Convert.ToInt32(reader["SpecialtyId"])

                            });



                        }

                        return doctors;
                    }
                }
            }
        }

            public List<Doctor> GetDoctorsA()
            { 
            List<Doctor> doctors = new List<Doctor>();
            using (SqlConnection conn = new SqlConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();

                string query = "SELECT * FROM Doctors";


                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            // Access columns by name or index
                            string name1 = reader["FirstName"].ToString();
                            string name2 = reader["LastName"].ToString();
                            doctors.Add(new Doctor()
                            {
                                FirstName = name1,
                                LastName = name2,
                                DoctorId = Convert.ToInt32(reader["DoctorId"]),
                                SpecialtyId = Convert.ToInt32(reader["SpecialtyId"])

                            });



                        }

                        return doctors;
                    }
                }
            }

            }
        public int AddDoctor(Doctor doctor)
        {
            using (SqlConnection conn = new SqlConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand("sp_AddDoctor", conn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@UserId", DBNull.Value);
                cmd.Parameters.AddWithValue("@FirstName", doctor.FirstName);
                cmd.Parameters.AddWithValue("@LastName", doctor.LastName);
                cmd.Parameters.AddWithValue("@SpecialtyId", doctor.SpecialtyId);

                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public void AddAvailability(DoctorAvailability availability)
        {
            using (SqlConnection conn = new SqlConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand("sp_AddDoctorAvailability", conn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@DoctorId", availability.DoctorId);
                cmd.Parameters.AddWithValue("@DayOfWeek", availability.DayOfWeek);
                cmd.Parameters.AddWithValue("@StartTime", availability.StartTime);
                cmd.Parameters.AddWithValue("@EndTime", availability.EndTime);

                cmd.ExecuteNonQuery();
            }
        }
    }
    
}



