using Microsoft.Data.SqlClient;

namespace weekstyle.Data
{
    public class Database
    {
        private readonly string connectionString;

        public Database(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("WeekStyleConnection")!;
        }

        public SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

    }
}
