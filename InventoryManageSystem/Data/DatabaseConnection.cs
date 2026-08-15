using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;

namespace InventoryManageSystem.Data
{
    internal class DatabaseConnection
    {
        private readonly string _connectionString = "";

        public DatabaseConnection()
        {
        _connectionString = ConfigurationManager.ConnectionStrings["InventoryManagementSystem"].ConnectionString;
        }

        public MySqlConnection CreateConnection()
        {
            return new MySqlConnection(_connectionString);
        }
    }
}
