using System;
using System.Data.SqlClient;

namespace MediBook
{
    internal class DatabaseConnection
    {
        private static string connectionString =
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=MediBook;Integrated Security=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}