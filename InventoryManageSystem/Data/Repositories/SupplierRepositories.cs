using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using InventoryManageSystem.Models;
using MySql.Data.MySqlClient;

namespace InventoryManageSystem.Data.Repositories
{
    internal class SupplierRepositories
    {
        private DatabaseConnection _databaseConnection;

        public SupplierRepositories()
        {
            _databaseConnection = new DatabaseConnection();
        }

        public void Add(Supplier supplier)
        {
            using (var connection = _databaseConnection.CreateConnection())
            {
                connection.Open();
                string querry = "INSERT INTO Suppliers (Id , Name) VALUES (@Id, @Name)";

                using(var command = new MySqlCommand(querry, connection))
                {
                    command.Parameters.AddWithValue("@Id", supplier.Id);
                    command.Parameters.AddWithValue("@Name", supplier.Name);
                    command.ExecuteNonQuery();
                }
            }
        }

        public void Update(Supplier supplier)
        {
            using (var connection = _databaseConnection.CreateConnection())
            {
                connection.Open();
                string querry = "UPDATE Suppliers SET Name = @Name WHERE Id = @Id";
                using (var command = new MySqlCommand(querry, connection))
                {
                    command.Parameters.AddWithValue("@Id", supplier.Id);
                    command.Parameters.AddWithValue("@Name", supplier.Name);
                    command.ExecuteNonQuery();
                }
            }
        }

        public void Delete(int supplierId)
        {
            using (var connection = _databaseConnection.CreateConnection())
            {
                connection.Open();
                string querry = "DELETE FROM Suppliers WHERE Id = @Id";
                using (var command = new MySqlCommand(querry, connection))
                {
                    command.Parameters.AddWithValue("@Id", supplierId);
                    command.ExecuteNonQuery();
                }
            }
        }

        public List<Supplier> GetAll()
        {
            List<Supplier> suppliers = new List<Supplier>();
            using (var connection = _databaseConnection.CreateConnection())
            {
                connection.Open();
                string querry = "SELECT * FROM Suppliers";
                using (var command = new MySqlCommand(querry, connection))
                {
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Supplier supplier = new Supplier
                            {
                                Id = reader.GetInt32("Id"),
                                Name = reader.GetString("Name")
                            };
                            suppliers.Add(supplier);
                        }
                    }
                }
            }
            return suppliers;
        }

        public string GetSupplierNameById(int supplierId)
        {
            using (var connection = _databaseConnection.CreateConnection())
            {
                connection.Open();
                string querry = "SELECT Name FROM Suppliers WHERE Id = @Id";
                using (var command = new MySqlCommand(querry, connection))
                {
                    command.Parameters.AddWithValue("@Id", supplierId);
                    object result = command.ExecuteScalar();
                    
                        return result != null ? result.ToString() : null;
                    
                }
            }
        }

    }
}
