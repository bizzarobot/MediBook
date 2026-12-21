using System;
using System.Data;
using System.Data.SqlClient;

namespace MediBook
{
    internal class SlotRepository : ICrud<Slot>
    {
        public DataTable GetAll()
        {
            using (SqlConnection con = DatabaseConnection.GetConnection())
            {
                string query = @"SELECT s.SlotId, s.DoctorId,
                                 d.FullName, s.SlotDate,
                                 s.SlotTime, s.IsBooked
                                 FROM Slots s
                                 INNER JOIN Doctors d
                                 ON s.DoctorId = d.DoctorId
                                 ORDER BY s.SlotDate, s.SlotId";

                using (SqlDataAdapter adapter =
                       new SqlDataAdapter(query, con))
                {
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    return table;
                }
            }
        }

        public DataTable GetAvailable(int doctorId)
        {
            using (SqlConnection con = DatabaseConnection.GetConnection())
            {
                string query = @"SELECT SlotId,
                                 CONVERT(VARCHAR(10), SlotDate, 23)
                                 + ' | ' + SlotTime AS SlotDetails
                                 FROM Slots
                                 WHERE DoctorId = @DoctorId
                                 AND IsBooked = 0
                                 AND SlotDate >= CAST(GETDATE() AS DATE)
                                 ORDER BY SlotDate,
                                 TRY_CONVERT(TIME, SlotTime)";

                using (SqlDataAdapter adapter =
                       new SqlDataAdapter(query, con))
                {
                    adapter.SelectCommand.Parameters.AddWithValue(
                        "@DoctorId", doctorId);

                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    return table;
                }
            }
        }

        public void Add(Slot slot)
        {
            using (SqlConnection con = DatabaseConnection.GetConnection())
            {
                con.Open();

                string query = @"INSERT INTO Slots
                                 (DoctorId, SlotDate, SlotTime)
                                 VALUES
                                 (@DoctorId, @SlotDate, @SlotTime)";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@DoctorId", slot.DoctorId);
                    cmd.Parameters.Add("@SlotDate", SqlDbType.Date)
                        .Value = slot.SlotDate.Date;

                    cmd.Parameters.AddWithValue("@SlotTime", slot.SlotTime);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public bool Update(Slot slot)
        {
            using (SqlConnection con = DatabaseConnection.GetConnection())
            {
                con.Open();

                string query = @"UPDATE Slots
                                 SET DoctorId = @DoctorId,
                                     SlotDate = @SlotDate,
                                     SlotTime = @SlotTime
                                 WHERE SlotId = @SlotId
                                 AND IsBooked = 0
                                 AND NOT EXISTS (
                                     SELECT 1 FROM Appointments
                                     WHERE SlotId = @SlotId
                                 )";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@SlotId", slot.SlotId);
                    cmd.Parameters.AddWithValue("@DoctorId", slot.DoctorId);

                    cmd.Parameters.Add("@SlotDate", SqlDbType.Date)
                        .Value = slot.SlotDate.Date;

                    cmd.Parameters.AddWithValue("@SlotTime", slot.SlotTime);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool Delete(int slotId)
        {
            using (SqlConnection con = DatabaseConnection.GetConnection())
            {
                con.Open();

                string query = @"DELETE FROM Slots
                                 WHERE SlotId = @SlotId
                                 AND IsBooked = 0
                                 AND NOT EXISTS (
                                     SELECT 1 FROM Appointments
                                     WHERE SlotId = @SlotId
                                 )";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@SlotId", slotId);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}