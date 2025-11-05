using MySql.Data.MySqlClient;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace CrudApi.Data
{
    public class Database
    {
        private readonly string _connectionString;

        public Database()
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

            var config = builder.Build();
            _connectionString = config.GetConnectionString("MySqlConnection") ??
                                throw new InvalidOperationException("Connection string not found.");
        }

        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(_connectionString);
        }
    }
}
