using System.Data;
using System.Data.SqlClient;

namespace MediBook
{
    internal class DoctorRepository : ICrud<Doctor>
    {
        public DataTable GetAll()
        {
            using (SqlConnection con = DatabaseConnection.GetConnection())
            {
                string query = @"SELECT DoctorId, FullName,
                                 Specialty, Phone, Fee
                                 FROM Doctors ORDER BY DoctorId";

                using (SqlDataAdapter adapter =
                       new SqlDataAdapter(query, con))
                {
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    return table;
                }
            }
        }

        public void Add(Doctor doctor)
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
                    cmd.Parameters.AddWithValue("@FullName", doctor.FullName);
                    cmd.Parameters.AddWithValue("@Specialty", doctor.Specialty);
                    cmd.Parameters.AddWithValue("@Phone", doctor.Phone);
                    cmd.Parameters.AddWithValue("@Fee", doctor.Fee);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public bool Update(Doctor doctor)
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
                    cmd.Parameters.AddWithValue("@DoctorId", doctor.Id);
                    cmd.Parameters.AddWithValue("@FullName", doctor.FullName);
                    cmd.Parameters.AddWithValue("@Specialty", doctor.Specialty);
                    cmd.Parameters.AddWithValue("@Phone", doctor.Phone);
                    cmd.Parameters.AddWithValue("@Fee", doctor.Fee);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool Delete(int id)
        {
            using (SqlConnection con = DatabaseConnection.GetConnection())
            {
                con.Open();

                string query =
                    "DELETE FROM Doctors WHERE DoctorId = @DoctorId";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@DoctorId", id);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}