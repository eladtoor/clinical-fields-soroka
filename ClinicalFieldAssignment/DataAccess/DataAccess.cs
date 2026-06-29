using System.Data.SqlClient;

namespace ClinicalFieldAssignment
{
    internal partial class DataAccess : IDisposable
    {

        SqlConnection conn;

        internal DataAccess()
        {
            if (ConfigReader.Configuration != null)
            {
                var configuration = ConfigReader.Configuration;
                var connStr = configuration.GetConnectionString("DB");
                conn = new SqlConnection(connStr);

                conn.Open();
            }
            else
            {
                throw new Exception("Missing Configuration - appsettings.json");
            }
        }


        public void Dispose()
        {
            if (conn != null)
            {
                conn.Close();
                conn.Dispose();
            }
        }
    }
}
