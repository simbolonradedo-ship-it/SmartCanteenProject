
using System;
using MySql.Data.MySqlClient;
using Microsoft.Extensions.Configuration;

namespace SmartCanteenProject.Models
{
    public class Database
    {
        private readonly IConfiguration _configuration;

        public Database(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public MySqlConnection GetConnection()
        {
            string connectionString =
                _configuration.GetConnectionString("SmartCanteenConnection")
                ?? throw new InvalidOperationException(
                    "Connection string tidak ditemukan.");

            return new MySqlConnection(connectionString);
        }
    }
}
