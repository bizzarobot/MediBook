using System.Data;
using System.Data.SqlClient;

namespace MediBook
{
    internal class AppointmentRepository
    {
        public DataTable GetAll()
        {
            using (SqlConnection con = DatabaseConnection.GetConnection())
            {
                string query = @"SELECT a.AppointmentId,
                         p.FullName AS PatientName,
                         d.FullName AS DoctorName,
                         s.SlotDate, s.SlotTime, a.Status
                         FROM Appointments a
                         INNER JOIN Patients p
                         ON a.PatientId = p.PatientId
                         INNER JOIN Slots s
                         ON a.SlotId = s.SlotId
                         INNER JOIN Doctors d
                         ON s.DoctorId = d.DoctorId
                         ORDER BY a.AppointmentId DESC";

                using (SqlDataAdapter adapter =
                       new SqlDataAdapter(query, con))
                {
                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    return table;
                }
            }
        }
        public DataTable GetMyAppointments(int patientId)
        {
            using (SqlConnection con = DatabaseConnection.GetConnection())
            {
                string query = @"SELECT a.AppointmentId,
                         d.FullName, d.Specialty,
                         s.SlotDate, s.SlotTime, a.Status
                         FROM Appointments a
                         INNER JOIN Slots s
                         ON a.SlotId = s.SlotId
                         INNER JOIN Doctors d
                         ON s.DoctorId = d.DoctorId
                         WHERE a.PatientId = @PatientId
                         ORDER BY a.AppointmentId DESC";

                using (SqlDataAdapter adapter =
                       new SqlDataAdapter(query, con))
                {
                    adapter.SelectCommand.Parameters.AddWithValue(
                        "@PatientId", patientId);

                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    return table;
                }
            }
        }
        public bool Cancel(int appointmentId, int patientId)
        {
            using (SqlConnection con = DatabaseConnection.GetConnection())
            {
                con.Open();

                using (SqlTransaction transaction = con.BeginTransaction())
                {
                    string query = @"UPDATE Appointments
                             SET Status = 'Cancelled'
                             OUTPUT INSERTED.SlotId
                             WHERE AppointmentId = @AppointmentId
                             AND PatientId = @PatientId
                             AND Status = 'Booked'";

                    object slotId;

                    using (SqlCommand cmd =
                           new SqlCommand(query, con, transaction))
                    {
                        cmd.Parameters.AddWithValue("@AppointmentId", appointmentId);
                        cmd.Parameters.AddWithValue("@PatientId", patientId);

                        slotId = cmd.ExecuteScalar();
                    }

                    if (slotId == null)
                    {
                        transaction.Rollback();
                        return false;
                    }

                    string update = @"UPDATE Slots
                              SET IsBooked = 0
                              WHERE SlotId = @SlotId";

                    using (SqlCommand cmd =
                           new SqlCommand(update, con, transaction))
                    {
                        cmd.Parameters.AddWithValue("@SlotId", slotId);
                        cmd.ExecuteNonQuery();
                    }

                    transaction.Commit();

                    return true;
                }
            }
        }
        public bool Book(int patientId, int slotId)
        {
            using (SqlConnection con = DatabaseConnection.GetConnection())
            {
                con.Open();

                using (SqlTransaction transaction = con.BeginTransaction())
                {
                    string update = @"UPDATE Slots
                                      SET IsBooked = 1
                                      WHERE SlotId = @SlotId
                                      AND IsBooked = 0
                                      AND SlotDate >= CAST(GETDATE() AS DATE)";

                    using (SqlCommand cmd =
                           new SqlCommand(update, con, transaction))
                    {
                        cmd.Parameters.AddWithValue("@SlotId", slotId);

                        if (cmd.ExecuteNonQuery() == 0)
                        {
                            transaction.Rollback();
                            return false;
                        }
                    }

                    string insert = @"INSERT INTO Appointments
                                      (PatientId, SlotId, Status)
                                      VALUES
                                      (@PatientId, @SlotId, 'Booked')";

                    using (SqlCommand cmd =
                           new SqlCommand(insert, con, transaction))
                    {
                        cmd.Parameters.AddWithValue("@PatientId", patientId);
                        cmd.Parameters.AddWithValue("@SlotId", slotId);

                        cmd.ExecuteNonQuery();
                    }

                    transaction.Commit();

                    return true;
                }
            }
        }
    }
}