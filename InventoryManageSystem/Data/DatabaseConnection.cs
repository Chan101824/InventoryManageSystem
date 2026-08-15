using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryManageSystem.Data
{
    internal class DatabaseConnection
    {
        private readonly string _connectionString =
        "Server=localhost;Port=3306;Database=inventory_management_system;User=root;Password=;";


        public MySqlConnection CreateConnection()
        {
            return new MySqlConnection(_connectionString);
        }
    }
}
