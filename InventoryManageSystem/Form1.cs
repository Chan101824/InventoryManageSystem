using InventoryManageSystem.Data.Repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using InventoryManageSystem.Models;

namespace InventoryManageSystem
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            ProductRepositories prodrep = new ProductRepositories();

            prodrep.add(new Product { Id = 3, Name = "Product 2", Price = 10.99m, Quantity = 100 });

            prodrep.Update(new Product { Id = 3, Name = "Product 2", Price = 11.99m, Quantity = 100 });

            prodrep.Delete(3);

            foreach (Product products in prodrep.GetAll())
            {
                MessageBox.Show($"Id: {products.Id}, Name: {products.Name}, Price: {products.Price}, Quantity: {products.Quantity}");
            }

            foreach (Product products in prodrep.FindProduct("Product 2"))
            {
                MessageBox.Show($"Id: {products.Id}, Name: {products.Name}, Price: {products.Price}, Quantity: {products.Quantity}");
            }

            foreach (Product products in prodrep.GetById(1))
            {
                MessageBox.Show($"Id: {products.Id}, Name: {products.Name}, Price: {products.Price}, Quantity: {products.Quantity}");
            }
        }
    }
}
