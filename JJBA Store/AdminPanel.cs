using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JJBA_Store
{
    public partial class AdminPanel : Form
    {
        private bool isManagingUsers = true;
        public AdminPanel()
        {
            InitializeComponent();
            this.Load += AdminPanel_Load;

        }

        private async void AdminPanel_Load(object sender, EventArgs e)
        {
            await LoadUsers();
            categoryLbl.Visible = false;
            categoryTextBox.Visible = false;
            passwordLbl.Text = "Password:";
            resetPasswordBtn.Visible = true;

        }

        private async void usersBtn_Click(object sender, EventArgs e)
        {
            isManagingUsers = true;
            await LoadUsers();
            UpdateLabels("User");
            isAdminCheckBox.Visible = true;
            resetPasswordBtn.Visible = true;
            categoryLbl.Visible = false;
            categoryTextBox.Visible = false;
            passwordTextBox.Enabled = true;
            passwordLbl.Text = "Password:";
            emailLbl.Text = "E-mail:";
            usernameLbl.Text = "Username:";

        }

        private async void productsBtn_Click(object sender, EventArgs e)
        {
            isManagingUsers = false;
            await LoadProducts();
            UpdateLabels("Product");
            isAdminCheckBox.Visible = false;
            resetPasswordBtn.Visible = false;
            categoryLbl.Visible = true;
            categoryTextBox.Visible = true;
            passwordTextBox.Enabled = true;
            passwordLbl.Text = "Stock:";


        }


        private void UpdateLabels(string mode)
        {
            usernameLbl.Text = "Name:";
            emailLbl.Text = "Price:";
            passwordLbl.Text = "Stock:";
            this.Text = $"Admin Panel - {mode} Management";
        }


        private async Task LoadUsers()
        {
            using var db = new usersDbContext();
            var users = await db.Users.ToListAsync();

            dataGridViewUsers.DataSource = users;
            dataGridViewUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dataGridViewUsers.Columns["PasswordHash"].Visible = false;
            dataGridViewUsers.Columns["PasswordSalt"].Visible = false;
            dataGridViewUsers.Columns["ID"].Visible = false;
        }

        private async Task LoadProducts()
        {
            using var db = new productsDbContext();
            var products = await db.Products.ToListAsync();

            dataGridViewUsers.DataSource = products;
            dataGridViewUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            if (dataGridViewUsers.Columns["ProductID"] != null)
                dataGridViewUsers.Columns["ProductID"].Visible = false;
        }


        private async void addBtn_Click(object sender, EventArgs e)
        {
            if (isManagingUsers)
                await AddUser();
            else
                await AddProduct();
        }

        private async void updateBtn_Click(object sender, EventArgs e)
        {
            if (dataGridViewUsers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select an item first!");
                return;
            }

            if (isManagingUsers)
                await UpdateUser();
            else
                await UpdateProduct();
        }

        private async void deleteBtn_Click(object sender, EventArgs e)
        {
            if (dataGridViewUsers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select an item first!");
                return;
            }

            if (isManagingUsers)
                await DeleteUser();
            else
                await DeleteProduct();
        }


        private async Task AddUser()
        {
            string username = usernameTextBox.Text.Trim();
            string email = emailTextBox.Text.Trim();
            string password = passwordTextBox.Text;
            bool isAdmin = isAdminCheckBox.Checked;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Fill all fields!");
                return;
            }

            string salt = PasswordHasher.GenerateSalt();
            string hash = PasswordHasher.HashPassword(password, salt);

            using var db = new usersDbContext();

            var newUser = new Users
            {
                Username = username,
                Email = email,
                PasswordHash = hash,
                PasswordSalt = salt,
                isAdmin = isAdmin
            };

            db.Users.Add(newUser);
            Trace.WriteLine($"[{DateTime.Now}] ADMIN ACTION: User added -> {newUser.Username}");
            try
            {
                await db.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Trace.WriteLine($"[{DateTime.Now}] ERROR: {ex.Message}");
                MessageBox.Show("An error occurred.");
            }

            MessageBox.Show("User added!");
            ClearFields();
            await LoadUsers();
        }

        private async Task UpdateUser()
        {
            var user = (Users)dataGridViewUsers.SelectedRows[0].DataBoundItem;

            using var db = new usersDbContext();
            var userToUpdate = await db.Users.FindAsync(user.ID);

            if (userToUpdate != null)
            {
                userToUpdate.Username = usernameTextBox.Text.Trim();
                userToUpdate.Email = emailTextBox.Text.Trim();

                userToUpdate.isAdmin = isAdminCheckBox.Checked;

                Trace.WriteLine($"[{DateTime.Now}] ADMIN ACTION: User updated -> {user.Username}");


                try
                {
                    await db.SaveChangesAsync();
                }
                catch (Exception ex)
                {
                    Trace.WriteLine($"[{DateTime.Now}] ERROR: {ex.Message}");
                    MessageBox.Show("An error occurred.");
                }
                MessageBox.Show("User updated!");
                await LoadUsers();
            }
        }

        private async Task DeleteUser()
        {
            var user = (Users)dataGridViewUsers.SelectedRows[0].DataBoundItem;

            var result = MessageBox.Show($"Delete {user.Username}?", "Confirm", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                using var db = new usersDbContext();
                var userToDelete = await db.Users.FindAsync(user.ID);

                if (userToDelete != null)
                {
                    db.Users.Remove(userToDelete);
                    Trace.WriteLine($"[{DateTime.Now}] ADMIN ACTION: User deleted -> {user.Username}");

                    try
                    {
                        await db.SaveChangesAsync();
                    }
                    catch (Exception ex)
                    {
                        Trace.WriteLine($"[{DateTime.Now}] ERROR: {ex.Message}");
                        MessageBox.Show("An error occurred.");
                    }
                    MessageBox.Show("Deleted!");
                    await LoadUsers();
                }
            }
        }


        private async Task AddProduct()
        {
            string name = usernameTextBox.Text.Trim();
            string priceText = emailTextBox.Text.Trim();
            int stock = Convert.ToInt32(passwordTextBox.Text.Trim());
            string category = categoryTextBox.Text.Trim();

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(priceText) || string.IsNullOrEmpty(category) || string.IsNullOrEmpty(passwordTextBox.Text))
            {
                MessageBox.Show("Invalid field completion!");
                return;
            }

            if (!decimal.TryParse(priceText, out decimal price) || price <= 0)
            {
                MessageBox.Show("Price must be a number greater than 0!");
                return;
            }

            using var db = new productsDbContext();

            bool categoryExists = db.Categories.Any(c => c.Name == category);
            if (!categoryExists)
            {
                MessageBox.Show("Invalid category!");
                return;
            }

            var newProduct = new Products
            {
                Name = name,
                Price = priceText,
                Stock = stock,
                categoryName = category
            };

            db.Products.Add(newProduct);
            Trace.WriteLine($"[{DateTime.Now}] ADMIN ACTION: Product added -> {newProduct.Name}");

            try
            {
                await db.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Trace.WriteLine($"[{DateTime.Now}] ERROR: {ex.Message}");
                MessageBox.Show("An error occurred.");
            }

            MessageBox.Show("Product added!");
            ClearFields();
            await LoadProducts();
        }

        private async Task UpdateProduct()
        {
            var product = (Products)dataGridViewUsers.SelectedRows[0].DataBoundItem;
            int id = product.ProductID;

            using var db = new productsDbContext();
            var productToUpdate = await db.Products.FindAsync(id);

            if (productToUpdate != null)
            {
                productToUpdate.Name = usernameTextBox.Text.Trim();
                productToUpdate.Price = emailTextBox.Text.Trim();
                productToUpdate.Stock = Convert.ToInt32(passwordTextBox.Text.Trim());
                productToUpdate.categoryName = categoryTextBox.Text.Trim();
                Trace.WriteLine($"[{DateTime.Now}] ADMIN ACTION: Product updated -> {productToUpdate.Name}");


                try
                {
                    await db.SaveChangesAsync();
                }
                catch (Exception ex)
                {
                    Trace.WriteLine($"[{DateTime.Now}] ERROR: {ex.Message}");
                    MessageBox.Show("An error occurred.");
                }
                MessageBox.Show("Product updated!");
                await LoadProducts();
            }
        }

        private async Task DeleteProduct()
        {
            var product = (Products)dataGridViewUsers.SelectedRows[0].DataBoundItem;
            int id = product.ProductID;

            var result = MessageBox.Show($"Delete {product.Name}?", "Confirm", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                using var db = new productsDbContext();
                var productToDelete = await db.Products.FindAsync(id);

                if (productToDelete != null)
                {
                    db.Products.Remove(productToDelete);
                    Trace.WriteLine($"[{DateTime.Now}] ADMIN ACTION: Product deleted -> {product.Name}");

                    try
                    {
                        await db.SaveChangesAsync();
                    }
                    catch (Exception ex)
                    {
                        Trace.WriteLine($"[{DateTime.Now}] ERROR: {ex.Message}");
                        MessageBox.Show("An error occurred.");
                    }
                    MessageBox.Show("Deleted!");
                    await LoadProducts();
                }
            }
        }

        private void ClearFields()
        {
            usernameTextBox.Clear();
            emailTextBox.Clear();
            passwordTextBox.Clear();
            categoryTextBox.Clear();
            isAdminCheckBox.Checked = false;
        }

        private void dataGridViewUsers_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewUsers.SelectedRows.Count > 0)
            {
                if (isManagingUsers)
                {
                    var user = (Users)dataGridViewUsers.SelectedRows[0].DataBoundItem;
                    usernameTextBox.Text = user.Username;
                    emailTextBox.Text = user.Email;
                    passwordTextBox.Clear();
                    isAdminCheckBox.Checked = user.isAdmin;
                }
                else
                {
                    var product = (Products)dataGridViewUsers.SelectedRows[0].DataBoundItem;
                    usernameTextBox.Text = product.Name;
                    emailTextBox.Text = product.Price.ToString();
                    passwordTextBox.Text = product.Stock.ToString();
                    categoryTextBox.Text = product.categoryName;

                }
            }
        }

        private async Task ResetUserPassword(string newPassword)
        {
            var user = (Users)dataGridViewUsers.SelectedRows[0].DataBoundItem;

            string salt = PasswordHasher.GenerateSalt();
            string hash = PasswordHasher.HashPassword(newPassword, salt);

            using var db = new usersDbContext();
            var userToUpdate = await db.Users.FindAsync(user.ID);

            userToUpdate.PasswordSalt = salt;
            userToUpdate.PasswordHash = hash;

            try
            {
                await db.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Trace.WriteLine($"[{DateTime.Now}] ERROR: {ex.Message}");
                MessageBox.Show("An error occurred.");
            }
        }

        private async void resetPasswordBtn_Click(object sender, EventArgs e)
        {
            if (dataGridViewUsers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a user first!");
                return;
            }

            string newPassword = passwordTextBox.Text;

            if (string.IsNullOrEmpty(newPassword))
            {
                MessageBox.Show("Enter a new password in the password field.");
                return;
            }

            await ResetUserPassword(newPassword);

            MessageBox.Show("Password reset successfully!");
            passwordTextBox.Clear();
        }
    }
}


