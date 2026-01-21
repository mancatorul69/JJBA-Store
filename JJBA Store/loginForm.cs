using Microsoft.EntityFrameworkCore;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JJBA_Store
{
    public partial class loginForm : Form
    {
        public loginForm()
        {
            InitializeComponent();




        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private async void loginbtn_Click(object sender, EventArgs e)
        {
            string username = usernameTextBox1.Text.Trim();
            string password = passwordTextBox2.Text.Trim();

            Trace.WriteLine($"[{DateTime.Now}] Login attempt for username: {username}");

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Invalid Credentials!", "Login Failed!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                usernameTextBox1.Clear();
                passwordTextBox2.Clear();
                return;
            }

            using var db = new usersDbContext();

            var user = await db.Users.FirstOrDefaultAsync(u => u.Username == username);

            if (user == null)
            {
                MessageBox.Show("No person with these credentials has been found!\n                Sign up to access the store!", "Login Failed!",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
                usernameTextBox1.Clear();
                passwordTextBox2.Clear();
                Trace.WriteLine($"[{DateTime.Now}] LOGIN FAILED: {username}");
                return;


            }

            string inputHash = PasswordHasher.HashPassword(password, user.PasswordSalt);

            if (inputHash != user.PasswordHash)
            {
                MessageBox.Show("No person with these credentials has been found!\n                Sign up to access the store!", "Login Failed!",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
                usernameTextBox1.Clear();
                passwordTextBox2.Clear();
                Trace.WriteLine($"[{DateTime.Now}] LOGIN FAILED: {username}");
                return;
            }

            MessageBox.Show($"Welcome, {user.Username}!", "Login Successful",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            Trace.WriteLine($"[{DateTime.Now}] LOGIN SUCCESS: {username}");


            this.Hide();
            mainForm mainForm = new mainForm(user.isAdmin);
            mainForm.ShowDialog();


            this.Close();
        }

        private void registerbtn_Click(object sender, EventArgs e)
        {
            this.Hide();
            registerForm registerForm = new registerForm();
            registerForm.ShowDialog();
            this.Show();
        }

        private void showPasswordbtn_Click(object sender, EventArgs e)
        {
            if (passwordTextBox2.PasswordChar == '*')
            {
                passwordTextBox2.PasswordChar = '\0';
                showPasswordBtn.Text = "Hide";
            }
            else
            {
                passwordTextBox2.PasswordChar = '*';
                showPasswordBtn.Text = "Show";
            }
        }

        
    }
}
