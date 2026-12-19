using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace ClinicApp.Data
{
    public class DoctorRepository : IDoctorRepository
    {
        private readonly string _connectionString;

        public DoctorRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public List<Doctor> GetAll()
        {
            var doctors = new List<Doctor>();
            string sql = @"
                SELECT d.DoctorId, d.FullName, d.Fee, d.Experience, d.SpecialtyId, s.Name AS SpecialtyName
                FROM Doctors d
                INNER JOIN Specialties s ON d.SpecialtyId = s.SpecialtyId
                ORDER BY d.DoctorId;";

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        doctors.Add(new Doctor
                        {
                            DoctorId = Convert.ToInt32(reader["DoctorId"]),
                            FullName = reader["FullName"].ToString(),
                            Fee = Convert.ToDecimal(reader["Fee"]),
                            Experience = Convert.ToInt32(reader["Experience"]),
                            SpecialtyId = Convert.ToInt32(reader["SpecialtyId"]),
                            SpecialtyName = reader["SpecialtyName"].ToString()
                        });
                    }
                }
            }

            return doctors;
        }

        public void Add(Doctor p)
        {
            string sql = @"
                INSERT INTO Doctors (FullName, Fee, Experience, SpecialtyId)
                VALUES (@fullName, @fee, @experience, @specialtyId);";

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@fullName", p.FullName);
                cmd.Parameters.AddWithValue("@fee", p.Fee);
                cmd.Parameters.AddWithValue("@experience", p.Experience);
                cmd.Parameters.AddWithValue("@specialtyId", p.SpecialtyId);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Doctor p)
        {
            string sql = @"
                UPDATE Doctors
                SET FullName = @fullName,
                    Fee = @fee,
                    Experience = @experience
                WHERE DoctorId = @doctorId;";

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@fullName", p.FullName);
                cmd.Parameters.AddWithValue("@fee", p.Fee);
                cmd.Parameters.AddWithValue("@experience", p.Experience);
                cmd.Parameters.AddWithValue("@doctorId", p.DoctorId);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            string sql = "DELETE FROM Doctors WHERE DoctorId = @id;";

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", id);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<Specialty> GetSpecialties()
        {
            var specialties = new List<Specialty>();
            string sql = "SELECT SpecialtyId, Name FROM Specialties ORDER BY Name;";

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        specialties.Add(new Specialty
                        {
                            SpecialtyId = Convert.ToInt32(reader["SpecialtyId"]),
                            Name = reader["Name"].ToString()
                        });
                    }
                }
            }

            return specialties;
        }
    }
}