using CodeHereReset.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CodeHereReset.Data;

namespace CodeHereReset.Services
{
    public class ReportService
    {
       

        // Get all visits for a specific patient
        public List<MedicalVisit> GetVisitsByPatient(int patientId)
        {
            List<MedicalVisit> visits = new List<MedicalVisit>();

            using (SqlConnection conn = new SqlConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("sp_GetVisitsByPatient", conn))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@PatientId", patientId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            visits.Add(new MedicalVisit
                            {
                                VisitId = Convert.ToInt32(reader["VisitId"]),
                                PatientId = Convert.ToInt32(reader["PatientId"]),
                                DoctorId = Convert.ToInt32(reader["DoctorId"]),
                                VisitDate = Convert.ToDateTime(reader["VisitDate"]),
                                PatientName = reader["PatientFirst"].ToString() + " " + reader["PatientLast"].ToString(),
                                DoctorName = reader["DoctorFirst"].ToString() + " " + reader["DoctorLast"].ToString(),
                                Diagnosis = reader["Diagnosis"].ToString(),
                                Prescription = reader["Prescription"].ToString(),
                                Notes = reader["Notes"].ToString()
                            });
                        }
                    }
                }
            }

            return visits;
        }

        public List<MedicalVisit> GetVisitsByDoctor(int doctorId)
        {
            List<MedicalVisit> visits = new List<MedicalVisit>();

            using (SqlConnection conn = new SqlConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("sp_GetVisitsByDoctor", conn))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@DoctorId", doctorId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            visits.Add(new MedicalVisit
                            {
                                VisitId = Convert.ToInt32(reader["VisitId"]),
                                PatientId = Convert.ToInt32(reader["PatientId"]),
                                DoctorId = Convert.ToInt32(reader["DoctorId"]),
                                VisitDate = Convert.ToDateTime(reader["VisitDate"]),
                                PatientName = reader["PatientFirst"].ToString() + " " + reader["PatientLast"].ToString(),
                                DoctorName = reader["DoctorFirst"].ToString() + " " + reader["DoctorLast"].ToString(),
                                Diagnosis = reader["Diagnosis"].ToString(),
                                Prescription = reader["Prescription"].ToString(),
                                Notes = reader["Notes"].ToString()
                            });
                        }
                    }
                }
            }

            return visits;
        }

        public List<MedicalVisit> GetVisitsByDateRange(DateTime startDate, DateTime endDate)
        {
            List<MedicalVisit> visits = new List<MedicalVisit>();

            using (SqlConnection conn = new SqlConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("sp_GetVisitsByDateRange", conn))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@StartDate", startDate);
                    cmd.Parameters.AddWithValue("@EndDate", endDate);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            visits.Add(new MedicalVisit
                            {
                                VisitId = Convert.ToInt32(reader["VisitId"]),
                                PatientId = Convert.ToInt32(reader["PatientId"]),
                                DoctorId = Convert.ToInt32(reader["DoctorId"]),
                                VisitDate = Convert.ToDateTime(reader["VisitDate"]),
                                PatientName = reader["PatientFirst"].ToString() + " " + reader["PatientLast"].ToString(),
                                DoctorName = reader["DoctorFirst"].ToString() + " " + reader["DoctorLast"].ToString(),
                                Diagnosis = reader["Diagnosis"].ToString(),
                                Prescription = reader["Prescription"].ToString(),
                                Notes = reader["Notes"].ToString()
                            });
                        }
                    }
                }
            }

            return visits;
        }
    }
}
