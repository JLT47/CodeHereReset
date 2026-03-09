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
    public class MedicalRecordService
    {
        public void MakeMedicalRecord(MedicalVisit visit)
        {
            using (SqlConnection conn = new SqlConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();

                using (SqlCommand cmd = new SqlCommand("sp_CreateMedicalVisit", conn))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@AppointmentId", visit.AppointmentId);
                    cmd.Parameters.AddWithValue("@PatientId", visit.PatientId);
                    cmd.Parameters.AddWithValue("@DoctorId", visit.DoctorId);
                    cmd.Parameters.AddWithValue("@Diagnosis", visit.Diagnosis);
                    cmd.Parameters.AddWithValue("@Notes", visit.Notes);
                    cmd.Parameters.AddWithValue("@Prescription", visit.Prescription);

                    cmd.ExecuteNonQuery();
                }
            }
        }
        public MedicalVisit GetLastVisitDefunct(int patientId)
        {
            MedicalVisit visit = null;

            using (SqlConnection conn = new SqlConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();

                string query = @"
        SELECT TOP 1 *
        FROM MedicalVisits
        WHERE PatientId = @patientId
        ORDER BY VisitDate DESC";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@patientId", patientId);

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    visit = new MedicalVisit
                    {
                        VisitId = Convert.ToInt32(reader["VisitId"]),
                        PatientId = Convert.ToInt32(reader["PatientId"]),
                        VisitDate = Convert.ToDateTime(reader["VisitDate"]),
                        Diagnosis = reader["Diagnosis"].ToString(),
                        Prescription = reader["Prescription"].ToString(),
                        Notes = reader["Notes"].ToString()
                    };
                }
            }

            return visit;
        }
        public MedicalVisit GetLastVisit(int patientId)
        {
            MedicalVisit visit = null;

            using (SqlConnection conn = new SqlConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();

                using (SqlCommand cmd = new SqlCommand("sp_GetLastMedicalVisit", conn))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@PatientId", patientId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            visit = new MedicalVisit
                            {
                                VisitId = Convert.ToInt32(reader["VisitId"]),
                                PatientId = Convert.ToInt32(reader["PatientId"]),
                                DoctorId = Convert.ToInt32(reader["DoctorId"]),
                                VisitDate = Convert.ToDateTime(reader["VisitDate"]),
                                DoctorName = reader["DoctorFirst"].ToString() + " " + reader["DoctorLast"].ToString(),
                                Diagnosis = reader["Diagnosis"].ToString(),
                                Prescription = reader["Prescription"].ToString(),
                                Notes = reader["Notes"].ToString()
                            };
                        }
                    }
                }
            }

            if (visit == null)
            {
                visit = new MedicalVisit
                {
                    DoctorName = "No visits yet",
                    Diagnosis = "-",
                    Prescription = "-",
                    Notes = "-"
                };
            }

            return visit;
        }
        public List<MedicalVisit> GetAllVisits(int patientId)
        {
            List<MedicalVisit> visits = new List<MedicalVisit>();

            using (SqlConnection conn = new SqlConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();

                using (SqlCommand cmd = new SqlCommand("sp_GetAllMedicalVisits", conn))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@PatientId", patientId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            MedicalVisit visit = new MedicalVisit
                            {
                                VisitId = Convert.ToInt32(reader["VisitId"]),
                                PatientId = Convert.ToInt32(reader["PatientId"]),
                                DoctorId = Convert.ToInt32(reader["DoctorId"]),
                                VisitDate = Convert.ToDateTime(reader["VisitDate"]),
                                DoctorName = reader["DoctorFirst"].ToString() + " " + reader["DoctorLast"].ToString(),
                                Diagnosis = reader["Diagnosis"].ToString(),
                                Prescription = reader["Prescription"].ToString(),
                                Notes = reader["Notes"].ToString()
                            };

                            visits.Add(visit);
                        }
                    }
                }
            }

            return visits;
        }

    }

}

