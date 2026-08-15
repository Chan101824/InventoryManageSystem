using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using InventoryManageSystem.Models;

namespace InventoryManageSystem.Data.Repositories
{
    internal class ProductRepositories
    {
        private readonly DatabaseConnection _databaseConnection;

        public ProductRepositories()
        {
            _databaseConnection = new DatabaseConnection();
        }

        public void add(Product product)
        {
            using (var connection = _databaseConnection.CreateConnection())
            {
                connection.Open();

                string query = "INSERT INTO products (Id, Name, Price, Quantity) VALUES (@Id, @Name, @Price, @Quantity)";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", product.Id);
                    command.Parameters.AddWithValue("@Name", product.Name);
                    command.Parameters.AddWithValue("@Price", product.Price);
                    command.Parameters.AddWithValue("@Quantity", product.Quantity);
                    command.ExecuteNonQuery();
                }
            }
        }

        public void Update(Product product)
        {
            using (var connection = _databaseConnection.CreateConnection())
            {
                connection.Open();
                string query = "UPDATE products SET Name = @Name, Price = @Price, Quantity = @Quantity WHERE Id = @Id";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", product.Id);
                    command.Parameters.AddWithValue("@Name", product.Name);
                    command.Parameters.AddWithValue("@Price", product.Price);
                    command.Parameters.AddWithValue("@Quantity", product.Quantity);
                    command.ExecuteNonQuery();
                }
            }
        }

        public void Delete(int productId)
        {
            using (var connection = _databaseConnection.CreateConnection())
            {
                connection.Open();
                string query = "DELETE FROM products WHERE Id = @Id";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", productId);
                    command.ExecuteNonQuery();
                }
            }
        }

        public List<Product> FindProduct(string name)
        {
            var products = new List<Product>();

            using (var connection = _databaseConnection.CreateConnection())
            {
                connection.Open();
                string query = "SELECT * FROM products WHERE Name LIKE @Name";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Name", $"%{name}%");
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Product product = new Product
                            {
                                Id = reader.GetInt32("Id"),
                                Name = reader.GetString("Name"),
                                Price = reader.GetDecimal("Price"),
                                Quantity = reader.GetInt32("Quantity")
                            };
                            products.Add(product);
                        }
                    }
                }
            }
            return products;
        }

        public List<Product> GetById(int id)
        {
            using (var connection = _databaseConnection.CreateConnection())
            {
                connection.Open();
                string query = "SELECT * FROM products Where Id = @Id";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", $"%{id}");
                    using (var reader = command.ExecuteReader())
                    {
                        var ids = new List<Product>();
                        while (reader.Read())
                        {
                            Product product = new Product
                            {
                                Id = reader.GetInt32("Id"),
                                Name = reader.GetString("Name"),
                                Price = reader.GetDecimal("Price"),
                                Quantity = reader.GetInt32("Quantity")
                            };
                            ids.Add(product);
                        }
                        reader.Close();
                        return ids;
                    }
                }
            }
        }


        public List<Product> GetAll()
        {
            var products = new List<Product>();

            using (var connection = _databaseConnection.CreateConnection())
            {
                connection.Open();
                string query = "SELECT * FROM products";
                using (var command = new MySqlCommand(query, connection))
                {
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Product product = new Product
                            {
                                Id = reader.GetInt32("Id"),
                                Name = reader.GetString("Name"),
                                Price = reader.GetDecimal("Price"),
                                Quantity = reader.GetInt32("Quantity")
                            };
                            products.Add(product);
                        }
                    }
                }
            }
            return products;
        }
     
       



    }
}
