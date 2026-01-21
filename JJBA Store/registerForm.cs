using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JJBA_Store
{
    public partial class registerForm : Form
    {

        public registerForm()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void usernameLbl_Click(object sender, EventArgs e)
        {

        }

        private async void signUpBtn_Click(object sender, EventArgs e)
        {
            string username = registerUsernameTextBox.Text.Trim();
            string password = registerPasswordTextBox.Text.Trim();
            string email = registerEmailTextBox.Text.Trim();
            string confPass = registerConfirmPasswordTextBox.Text.Trim();
            string salt = PasswordHasher.GenerateSalt();
            string hash = PasswordHasher.HashPassword(password, salt);

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) ||
                string.IsNullOrEmpty(email) || string.IsNullOrEmpty(confPass))
            {
                MessageBox.Show("Invalid Registration attempt!", "Register Failed!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                registerUsernameTextBox.Clear();
                registerPasswordTextBox.Clear();
                registerEmailTextBox.Clear();
                registerConfirmPasswordTextBox.Clear();
                return;

            }

            if (username.Length < 6)
            {
                errorProvider1.SetError(registerUsernameTextBox, "Username must be at least 6 characters long.");
                return;
            }

            if (!IsValidEmail(email))
            {
                errorProvider1.SetError(registerEmailTextBox, "Please enter a valid email address.");
                return;
            }

            if (!HasUppercaseAndNumber(password))
            {
                errorProvider1.SetError(registerPasswordTextBox, "Password must contain at least one uppercase letter and one number.");
                return;
            }

            if (password != confPass)
            {
                MessageBox.Show("Passwords do not match.", "Registration Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                registerConfirmPasswordTextBox.Clear();
                return;
            }

            using var db = new usersDbContext();

            var existingUser = await db.Users.FirstOrDefaultAsync(u =>
                u.Username == username || u.Email == email);

            if (existingUser != null)
            {
                if (existingUser.Username == username)
                {
                    MessageBox.Show("Username already exists. Please choose another.",
                        "Registration Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Email already registered. Please use another email.",
                        "Registration Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                return;
            }


            var newUser = new Users
            {
                Username = username,
                Email = email,
                PasswordHash = hash,
                PasswordSalt = salt,
                isAdmin = false

            };
            
                if(email.ToLower().Contains(".admin"))
            {
                newUser.isAdmin = true;
            }

            

            db.Users.Add(newUser);
            await db.SaveChangesAsync();

            MessageBox.Show("Registration successful! You can now login.", "Success!",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            this.Close();


        }
        private bool IsValidEmail(string email)
        {
            try
            {
                var mail = new System.Net.Mail.MailAddress(email);
                return mail.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private bool HasUppercaseAndNumber(string password)
        {
            bool hasUppercase = password.Any(char.IsUpper);
            bool hasNumber = password.Any(char.IsDigit);
            return hasUppercase && hasNumber;
        }

        private void registerEmailTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void registerConfirmPasswordTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void registerShowPasswordBtn_Click(object sender, EventArgs e)
        {
            if (registerPasswordTextBox.PasswordChar == '*')
            {
                registerPasswordTextBox.PasswordChar = '\0';
                registerShowPasswordBtn.Text = "Hide";
            }
            else
            {
                registerPasswordTextBox.PasswordChar = '*';
                registerShowPasswordBtn.Text = "Show";
            }
        }

        private void registerShowConfirmPasswordBtn_Click(object sender, EventArgs e)
        {
            if (registerConfirmPasswordTextBox.PasswordChar == '*')
            {
                registerConfirmPasswordTextBox.PasswordChar = '\0';
                registerShowConfirmPasswordBtn.Text = "Hide";
            }
            else
            {
                registerConfirmPasswordTextBox.PasswordChar = '*';
                registerShowConfirmPasswordBtn.Text = "Show";
            }
        }
    }
}
