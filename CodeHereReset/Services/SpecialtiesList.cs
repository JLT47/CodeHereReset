using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CodeHereReset.Data;

namespace CodeHereReset.Services
{
    public class SpecialtiesList
    {
        
        public List<SpecialtyList> getSpecialtyList()
        {

            List<SpecialtyList> specialties = new List<SpecialtyList>();
            using (SqlConnection conn = new SqlConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();

                string query = "SELECT Name, SpecialtyId FROM Specialties";


                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            // Access columns by name or index
                            string name = reader["Name"].ToString();
                            specialties.Add(new SpecialtyList()
                            {
                                Title = name,
                                ID = Convert.ToInt32(reader["SpecialtyId"])
                            });

                        }
                        return specialties;
                    }
                }
            }
        }
        public class SpecialtyList
        {
            public string Title { get; set; }
            public int ID { get; set; }
        }
    }
}


