using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CodeHereReset.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using CodeHereReset.Data;

namespace CodeHereReset.Services
{
    public class ImmunizationService
    {
        

        public void AddImmunization(ImmunizationRecord record)
        {
            using (SqlConnection conn = new SqlConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();

                using (SqlCommand cmd = new SqlCommand("sp_AddImmunization", conn))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@PatientId", record.PatientId);
                    cmd.Parameters.AddWithValue("@VaccineName", record.VaccineName);
                    cmd.Parameters.AddWithValue("@DateAdministered", (object?)record.DateAdministered ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@NextDueDate", (object?)record.NextDueDate ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Notes", record.Notes ?? (object)DBNull.Value);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<ImmunizationRecord> GetImmunizationsByPatient(int patientId)
        {
            List<ImmunizationRecord> records = new List<ImmunizationRecord>();

            using (SqlConnection conn = new SqlConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();

                using (SqlCommand cmd = new SqlCommand("sp_GetImmunizationsByPatient", conn))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@PatientId", patientId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            records.Add(new ImmunizationRecord
                            {
                                ImmunizationId = Convert.ToInt32(reader["ImmunizationId"]),
                                PatientId = Convert.ToInt32(reader["PatientId"]),
                                VaccineName = reader["VaccineName"].ToString(),
                                DateAdministered = reader["DateAdministered"] == DBNull.Value ? null : Convert.ToDateTime(reader["DateAdministered"]),
                                NextDueDate = reader["NextDueDate"] == DBNull.Value ? null : Convert.ToDateTime(reader["NextDueDate"]),
                                Notes = reader["Notes"].ToString()
                            });
                        }
                    }
                }
            }

            return records;
        }
    }
}
