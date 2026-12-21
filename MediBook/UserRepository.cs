using System.Data;
using System.Data.SqlClient;

namespace MediBook
{
    internal class UserRepository
    {
        public void UpdateProfile(int patientId, string fullName,
                          int age, string gender,
                          string phone, string email)
        {
            using (SqlConnection con = DatabaseConnection.GetConnection())
            {
                con.Open();

                string query = @"UPDATE Patients
                         SET FullName = @FullName,
                             Age = @Age,
                             Gender = @Gender,
                             Phone = @Phone,
                             Email = @Email
                         WHERE PatientId = @PatientId";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@PatientId", patientId);
                    cmd.Parameters.AddWithValue("@FullName", fullName);
                    cmd.Parameters.AddWithValue("@Age", age);
                    cmd.Parameters.AddWithValue("@Gender", gender);
                    cmd.Parameters.AddWithValue("@Phone", phone);
                    cmd.Parameters.AddWithValue("@Email", email);

                    cmd.ExecuteNonQuery();
                }
            }
        }
        public DataRow GetProfile(int patientId)
        {
            using (SqlConnection con = DatabaseConnection.GetConnection())
            {
                string query = @"SELECT FullName, Age, Gender, Phone, Email
                         FROM Patients
                         WHERE PatientId = @PatientId";

                using (SqlDataAdapter adapter =
                       new SqlDataAdapter(query, con))
                {
                    adapter.SelectCommand.Parameters.AddWithValue(
                        "@PatientId", patientId);

                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    if (table.Rows.Count == 0)
                    {
                        return null;
                    }

                    return table.Rows[0];
                }
            }
        }
        public int GetPatientId(string username)
        {
            using (SqlConnection con = DatabaseConnection.GetConnection())
            {
                con.Open();

                string query = @"SELECT p.PatientId
                         FROM Patients p
                         INNER JOIN Users u
                         ON p.UserId = u.UserId
                         WHERE u.Username = @Username
                         AND u.Role = 'Patient'";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Username", username);

                    object result = cmd.ExecuteScalar();

                    if (result == null)
                    {
                        throw new System.Exception("Patient profile not found.");
                    }

                    return System.Convert.ToInt32(result);
                }
            }
        }
        public void Register(string username, string password,
                             string fullName, int age,
                             string gender, string phone, string email)
        {
            using (SqlConnection con = DatabaseConnection.GetConnection())
            {
                con.Open();

                using (SqlTransaction transaction = con.BeginTransaction())
                {
                    string query = @"
                        INSERT INTO Users (Username, PasswordHash, Role)
                        VALUES (@Username,
                            CONVERT(VARCHAR(64),
                            HASHBYTES('SHA2_256', @Password), 2),
                            'Patient');

                        INSERT INTO Patients
                        (UserId, FullName, Age, Gender, Phone, Email)
                        VALUES (SCOPE_IDENTITY(), @FullName,
                                @Age, @Gender, @Phone, @Email);";

                    using (SqlCommand cmd =
                           new SqlCommand(query, con, transaction))
                    {
                        cmd.Parameters.AddWithValue("@Username", username);
                        cmd.Parameters.Add("@Password", SqlDbType.VarChar, -1)
                            .Value = password;

                        cmd.Parameters.AddWithValue("@FullName", fullName);
                        cmd.Parameters.AddWithValue("@Age", age);
                        cmd.Parameters.AddWithValue("@Gender", gender);
                        cmd.Parameters.AddWithValue("@Phone", phone);
                        cmd.Parameters.AddWithValue("@Email", email);

                        cmd.ExecuteNonQuery();

                        transaction.Commit();
                    }
                }
            }
        }
    }
}