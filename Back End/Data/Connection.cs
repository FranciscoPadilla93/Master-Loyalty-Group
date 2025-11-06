using System.Data;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace Data
{
    // Instalar paquetes Nuget: Microsoft.Extensions.Configuration.Abstractions y System.Data.SqlClient
    public class Connection
    {
        private readonly string _connectionString;

        public Connection(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }
    }
}
