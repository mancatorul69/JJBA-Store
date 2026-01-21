using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JJBA_Store
{
    public partial class mainForm : Form
    {
        public bool isUserAdmin;
        public mainForm(bool isAdmin)
        {
            InitializeComponent();
            isUserAdmin = isAdmin;
            LoadProducts();
        }

        private void mainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void mainForm_Load(object sender, EventArgs e)
        {
            adminToolsBtn.Visible = isUserAdmin;
        }

        private async void LoadProducts()
        {
            using var db = new productsDbContext();
            var products = await db.Products.ToListAsync();

            dataGridViewProducts.DataSource = products;
            dataGridViewProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            if (dataGridViewProducts.Columns["ProductID"] != null)
                dataGridViewProducts.Columns["ProductID"].Visible = false;
        }

        private void adminToolsBtn_Click(object sender, EventArgs e)
        {
            AdminPanel adminPanel = new AdminPanel();
            adminPanel.ShowDialog();
        }

        private void categoryComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedCategory = categoryComboBox.SelectedItem.ToString();

            using (var db = new productsDbContext())
            {

                var filteredList = db.Products
                                     .Where(p => p.categoryName == selectedCategory)
                                     .ToList();

                dataGridViewProducts.DataSource = filteredList;
            }
        }

        private async void buyBtn_Click(object sender, EventArgs e)
        {
            if (dataGridViewProducts.SelectedRows.Count > 0)
            {
               
                var product = (Products)dataGridViewProducts.SelectedRows[0].DataBoundItem;

                using (var db = new productsDbContext())
                {
                    var dbProduct = await db.Products.FindAsync(product.ProductID);

                    if (dbProduct != null && dbProduct.Stock > 0)
                    {
                        dbProduct.Stock -= 1;
                        await db.SaveChangesAsync();

                        MessageBox.Show($"Purchased {dbProduct.Name}!\nExpected arrival: 2030");


                        LoadProducts();
                    }
                    else
                    {
                        MessageBox.Show("Out of stock!");
                    }
                }
            }
        }
    }


}
