using CodeHereReset.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using CodeHereReset.Data;

namespace CodeHereReset.Services
{
    class PatientsService
    {
        
        public List<Patients> SearchPatients(string name)
        {
            List<Patients> patients = new List<Patients>();

            using (SqlConnection conn = new SqlConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();

                string query = @"SELECT *
                         FROM Patients
                         WHERE FirstName LIKE @name
                         OR LastName LIKE @name";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@name", "%" + name + "%");

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    patients.Add(new Patients
                    {
                        PatientId = (int)reader["PatientId"],
                        FirstName = reader["FirstName"].ToString(),
                        LastName = reader["LastName"].ToString(),
                        Gender = reader["Gender"].ToString(),
                        Contact = reader["Contact"].ToString(),
                        Address = reader["Address"].ToString(),
                        DOB = (DateTime)reader["DOB"],
                        Course = reader["Course"].ToString(),
                    });
                }
            }

            return patients;
        }
        public List<Patients> AllPatients()
        {
            List<Patients> patients = new List<Patients>();

            using (SqlConnection conn = new SqlConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();

                string query = @"SELECT *
                         FROM Patients";

                SqlCommand cmd = new SqlCommand(query, conn);

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    patients.Add(new Patients
                    {
                        PatientId = (int)reader["PatientId"],
                        FirstName = reader["FirstName"].ToString(),
                        LastName = reader["LastName"].ToString(),
                        Gender = reader["Gender"].ToString(),
                        Contact = reader["Contact"].ToString(),
                        Address = reader["Address"].ToString(),
                        DOB = (DateTime)reader["DOB"],
                        Course = reader["Course"].ToString(),
                    });
                }
            }

            return patients;
        }
        public Patients SearchPatientSpec(int PatientId)
        {
            Patients patients = new Patients();

            using (SqlConnection conn = new SqlConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();

                string query = @"SELECT *
                         FROM Patients
                         WHERE PatientId=@Id";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", PatientId);

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    patients.PatientId = (int)reader["PatientId"];
                    patients.FirstName = reader["FirstName"].ToString();
                    patients.LastName = reader["LastName"].ToString();
                    patients.Gender = reader["Gender"].ToString();
                    patients.Contact = reader["Contact"].ToString();
                    patients.Address = reader["Address"].ToString();
                    patients.DOB = (DateTime)reader["DOB"];
                    patients.Course = reader["Course"].ToString();

                }
            }

            return patients;
        }

        public void AddPatient(Patients patient)
        {
            using (SqlConnection conn = new SqlConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();

                string query = @"
                INSERT INTO Patients 
                (FirstName, LastName, Gender, Course, Contact, DOB, Address)
                VALUES
                (@FirstName, @LastName, @Gender, @Course, @Contact, @DOB, @Address);
            ";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@FirstName", patient.FirstName);
                    cmd.Parameters.AddWithValue("@LastName", patient.LastName);
                    cmd.Parameters.AddWithValue("@Gender", patient.Gender ?? "");
                    cmd.Parameters.AddWithValue("@Course", patient.Course ?? "");
                    cmd.Parameters.AddWithValue("@Contact", patient.Contact ?? "");
                    cmd.Parameters.AddWithValue("@DOB", patient.DOB);
                    cmd.Parameters.AddWithValue("@Address", patient.Address ?? "");

                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
