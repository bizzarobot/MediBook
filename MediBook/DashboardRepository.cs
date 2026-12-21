using System.Data;
using System.Data.SqlClient;

namespace MediBook
{
    internal class DashboardRepository
    {
        public DataTable GetCounts()
        {
            using (SqlConnection con = DatabaseConnection.GetConnection())
            {
                string query = @"
                    SELECT
                    (SELECT COUNT(*) FROM Doctors) AS DoctorCount,
                    (SELECT COUNT(*) FROM Patients) AS PatientCount,
                    (SELECT COUNT(*) FROM Appointments a
                     INNER JOIN Slots s ON a.SlotId = s.SlotId
                     WHERE s.SlotDate = CAST(GETDATE() AS DATE)
                     AND a.Status <> 'Cancelled') AS AppointmentCount,
                    (SELECT COUNT(*) FROM Slots
                     WHERE IsBooked = 0
                     AND SlotDate >= CAST(GETDATE() AS DATE)) AS FreeSlotCount";

                using (SqlDataAdapter adapter =
                       new SqlDataAdapter(query, con))
                {
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    return table;
                }
            }
        }
    }
}