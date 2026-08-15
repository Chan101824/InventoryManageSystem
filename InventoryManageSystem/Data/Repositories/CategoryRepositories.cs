
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using InventoryManageSystem.Models;
using MySql.Data.MySqlClient;

namespace InventoryManageSystem.Data.Repositories
{
    internal class CategoryRepositories
    {
        private DatabaseConnection _databaseconnection;

        public CategoryRepositories()
        {
            _databaseconnection = new DatabaseConnection();
        }

        public void add(Category category)
        {
            using (var connection = _databaseconnection.CreateConnection())
            {
                connection.Open();
                string query = "INSERT INTO category (Id, Name) VALUES (@Id, @Name)";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", category.Id);
                    command.Parameters.AddWithValue("@Name", category.Name);
                    command.ExecuteNonQuery();
                }
            }
        }
        public void Update(Category category)
        {
            using (var connection = _databaseconnection.CreateConnection())
            {
                connection.Open();
                string query = "UPDATE category SET Name = @Name WHERE Id = @Id";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", category.Id);
                    command.Parameters.AddWithValue("@Name", category.Name);
                    command.ExecuteNonQuery();
                }
            }
        }

        public void Delete(int categoryId)
        {
            using (var connection = _databaseconnection.CreateConnection())
            {
                connection.Open();
                string query = "DELETE FROM category WHERE Id = @Id";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", categoryId);
                    command.ExecuteNonQuery();
                }
            }
        }

        public List<Category> GetAll()
        {
            using (var connection = _databaseconnection.CreateConnection())
            {

                connection.Open();
                string querry = "SELECT * FROM Category";
                using (var command = new MySqlCommand(querry, connection))
                {
                    using (var reader = command.ExecuteReader())
                    {
                        List<Category> categories = new List<Category>();
                        while (reader.Read())
                        {
                            Category category = new Category
                            {
                                Id = reader.GetInt32("Id"),
                                Name = reader.GetString("Name")
                            };
                            categories.Add(category);
                        }
                        return categories;
                    }
                }
            }
        }

        public string GetCategoryNameById(int categoryId)
        {
            using (var connection = _databaseconnection.CreateConnection())
            {
                connection.Open();
                string querry = "SELECT Name FROM Category WHERE Id = @Id";
                using (var command = new MySqlCommand(querry, connection))
                {
                    command.Parameters.AddWithValue("@Id", categoryId);
                    object result = command.ExecuteScalar();
                    return result != null ? result.ToString() : null;
                }
            }
            
        }

    }
}
