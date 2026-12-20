using System.Data;
using System.Data.SqlClient;

namespace MediBook
{
    internal class DoctorRepository
    {
        public DataTable GetAll()
        {
            using (SqlConnection con = DatabaseConnection.GetConnection())
            {
                string query = @"SELECT DoctorId, FullName,
                                 Specialty, Phone, Fee
                                 FROM Doctors
                                 ORDER BY DoctorId";

                using (SqlDataAdapter adapter =
                       new SqlDataAdapter(query, con))
                {
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    return table;
                }
            }
        }

        public void Add(string fullName, string specialty,
                        string phone, decimal fee)
        {
            using (SqlConnection con = DatabaseConnection.GetConnection())
            {
                con.Open();

                string query = @"INSERT INTO Doctors
                                 (FullName, Specialty, Phone, Fee)
                                 VALUES
                                 (@FullName, @Specialty, @Phone, @Fee)";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@FullName", fullName);
                    cmd.Parameters.AddWithValue("@Specialty", specialty);
                    cmd.Parameters.AddWithValue("@Phone", phone);
                    cmd.Parameters.AddWithValue("@Fee", fee);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        // NEW: Update Doctor

        public void Update(int doctorId, string fullName,
                           string specialty, string phone, decimal fee)
        {
            using (SqlConnection con = DatabaseConnection.GetConnection())
            {
                con.Open();

                string query = @"UPDATE Doctors
                                 SET FullName = @FullName,
                                     Specialty = @Specialty,
                                     Phone = @Phone,
                                     Fee = @Fee
                                 WHERE DoctorId = @DoctorId";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@DoctorId", doctorId);
                    cmd.Parameters.AddWithValue("@FullName", fullName);
                    cmd.Parameters.AddWithValue("@Specialty", specialty);
                    cmd.Parameters.AddWithValue("@Phone", phone);
                    cmd.Parameters.AddWithValue("@Fee", fee);

                    cmd.ExecuteNonQuery();
                }
            }
        }
        public void Delete(int doctorId)
        {
            using (SqlConnection con = DatabaseConnection.GetConnection())
            {
                con.Open();

                string query = "DELETE FROM Doctors WHERE DoctorId = @DoctorId";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@DoctorId", doctorId);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}