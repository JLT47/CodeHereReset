using CodeHereReset.Data;
using CodeHereReset.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace CodeHereReset.Services
{
    public class SpecialtyService
    {
        public void AddSpecialty(Specialty specialty)
        {
            using (SqlConnection conn = new SqlConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand("sp_AddSpecialty", conn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Name", specialty.Name);

                cmd.ExecuteNonQuery();
            }
        }
    }
}
