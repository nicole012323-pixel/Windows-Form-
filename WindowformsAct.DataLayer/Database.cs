using Microsoft.Data.SqlClient;

namespace WindowformsAct.DataLayer
{
    public static class Database
    {
        // Change the server name here if yours is different (for example (localdb)\MSSQLLocalDB)
        public const string DefaultConnectionString =
            "Server=(localdb)\\MSSQLLocalDB;Database=PrintingShopDB;Trusted_Connection=True;TrustServerCertificate=True;";

        // Optional: set the PRINTINGSHOP_DB environment variable to use another connection string
        public static string ConnectionString
        {
            get
            {
                string? fromEnvironment = Environment.GetEnvironmentVariable("PRINTINGSHOP_DB");

                if (!string.IsNullOrWhiteSpace(fromEnvironment)) return fromEnvironment;

                return DefaultConnectionString;
            }
        }

        public static SqlConnection OpenConnection()
        {
            SqlConnection connection = new SqlConnection(ConnectionString);
            connection.Open();
            return connection;
        }

        // Returns an error message, or "" when the database can be reached
        public static string TestConnection()
        {
            try
            {
                using (SqlConnection connection = OpenConnection())
                {
                    return "";
                }
            }
            catch (Exception ex)
            {
                return "Cannot connect to the database PrintingShopDB.\n" + ex.Message +
                       "\n\nCheck that SQL Server is running, that you ran Database/PrintingShopDB.sql in SSMS, " +
                       "and that the connection string in Database.cs matches your server name.";
            }
        }
    }
}
