namespace JJBA_Store
{
    partial class AdminPanel
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminPanel));
            dataGridViewUsers = new System.Windows.Forms.DataGridView();
            addBtn = new System.Windows.Forms.Button();
            updateBtn = new System.Windows.Forms.Button();
            deleteBtn = new System.Windows.Forms.Button();
            usernameTextBox = new System.Windows.Forms.TextBox();
            emailTextBox = new System.Windows.Forms.TextBox();
            passwordTextBox = new System.Windows.Forms.TextBox();
            isAdminCheckBox = new System.Windows.Forms.CheckBox();
            usernameLbl = new System.Windows.Forms.Label();
            emailLbl = new System.Windows.Forms.Label();
            passwordLbl = new System.Windows.Forms.Label();
            usersBtn = new System.Windows.Forms.Button();
            productsBtn = new System.Windows.Forms.Button();
            categoryLbl = new System.Windows.Forms.Label();
            categoryTextBox = new System.Windows.Forms.TextBox();
            resetPasswordBtn = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewUsers).BeginInit();
            SuspendLayout();
            // 
            // dataGridViewUsers
            // 
            dataGridViewUsers.AllowUserToAddRows = false;
            dataGridViewUsers.AllowUserToDeleteRows = false;
            dataGridViewUsers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewUsers.Location = new System.Drawing.Point(351, 12);
            dataGridViewUsers.Name = "dataGridViewUsers";
            dataGridViewUsers.ReadOnly = true;
            dataGridViewUsers.Size = new System.Drawing.Size(437, 226);
            dataGridViewUsers.TabIndex = 0;
            dataGridViewUsers.SelectionChanged += dataGridViewUsers_SelectionChanged;
            // 
            // addBtn
            // 
            addBtn.BackColor = System.Drawing.SystemColors.ActiveBorder;
            addBtn.Font = new System.Drawing.Font("Comic Sans MS", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            addBtn.Location = new System.Drawing.Point(351, 294);
            addBtn.Name = "addBtn";
            addBtn.Size = new System.Drawing.Size(75, 23);
            addBtn.TabIndex = 1;
            addBtn.Text = "Add";
            addBtn.UseVisualStyleBackColor = false;
            addBtn.Click += addBtn_Click;
            // 
            // updateBtn
            // 
            updateBtn.BackColor = System.Drawing.SystemColors.ActiveBorder;
            updateBtn.Font = new System.Drawing.Font("Comic Sans MS", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            updateBtn.Location = new System.Drawing.Point(537, 294);
            updateBtn.Name = "updateBtn";
            updateBtn.Size = new System.Drawing.Size(75, 23);
            updateBtn.TabIndex = 2;
            updateBtn.Text = "Update";
            updateBtn.UseVisualStyleBackColor = false;
            updateBtn.Click += updateBtn_Click;
            // 
            // deleteBtn
            // 
            deleteBtn.BackColor = System.Drawing.SystemColors.ActiveBorder;
            deleteBtn.Font = new System.Drawing.Font("Comic Sans MS", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            deleteBtn.Location = new System.Drawing.Point(713, 294);
            deleteBtn.Name = "deleteBtn";
            deleteBtn.Size = new System.Drawing.Size(75, 23);
            deleteBtn.TabIndex = 3;
            deleteBtn.Text = "Delete";
            deleteBtn.UseVisualStyleBackColor = false;
            deleteBtn.Click += deleteBtn_Click;
            // 
            // usernameTextBox
            // 
            usernameTextBox.Location = new System.Drawing.Point(125, 41);
            usernameTextBox.Name = "usernameTextBox";
            usernameTextBox.Size = new System.Drawing.Size(200, 23);
            usernameTextBox.TabIndex = 4;
            // 
            // emailTextBox
            // 
            emailTextBox.Location = new System.Drawing.Point(125, 80);
            emailTextBox.Name = "emailTextBox";
            emailTextBox.Size = new System.Drawing.Size(200, 23);
            emailTextBox.TabIndex = 5;
            // 
            // passwordTextBox
            // 
            passwordTextBox.Location = new System.Drawing.Point(125, 118);
            passwordTextBox.Name = "passwordTextBox";
            passwordTextBox.Size = new System.Drawing.Size(200, 23);
            passwordTextBox.TabIndex = 6;
            // 
            // isAdminCheckBox
            // 
            isAdminCheckBox.AutoSize = true;
            isAdminCheckBox.Font = new System.Drawing.Font("Comic Sans MS", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            isAdminCheckBox.Location = new System.Drawing.Point(77, 174);
            isAdminCheckBox.Name = "isAdminCheckBox";
            isAdminCheckBox.Size = new System.Drawing.Size(86, 31);
            isAdminCheckBox.TabIndex = 7;
            isAdminCheckBox.Text = "Admin\r\n";
            isAdminCheckBox.UseVisualStyleBackColor = true;
            // 
            // usernameLbl
            // 
            usernameLbl.AutoSize = true;
            usernameLbl.Font = new System.Drawing.Font("Comic Sans MS", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            usernameLbl.Location = new System.Drawing.Point(12, 35);
            usernameLbl.Name = "usernameLbl";
            usernameLbl.Size = new System.Drawing.Size(110, 27);
            usernameLbl.TabIndex = 8;
            usernameLbl.Text = "Username:";
            // 
            // emailLbl
            // 
            emailLbl.AutoSize = true;
            emailLbl.Font = new System.Drawing.Font("Comic Sans MS", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            emailLbl.Location = new System.Drawing.Point(12, 74);
            emailLbl.Name = "emailLbl";
            emailLbl.Size = new System.Drawing.Size(80, 27);
            emailLbl.TabIndex = 9;
            emailLbl.Text = "E-mail:";
            // 
            // passwordLbl
            // 
            passwordLbl.AutoSize = true;
            passwordLbl.Font = new System.Drawing.Font("Comic Sans MS", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            passwordLbl.Location = new System.Drawing.Point(12, 118);
            passwordLbl.Name = "passwordLbl";
            passwordLbl.Size = new System.Drawing.Size(102, 27);
            passwordLbl.TabIndex = 10;
            passwordLbl.Text = "Password:";
            // 
            // usersBtn
            // 
            usersBtn.BackColor = System.Drawing.SystemColors.ActiveBorder;
            usersBtn.Font = new System.Drawing.Font("Comic Sans MS", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            usersBtn.Location = new System.Drawing.Point(12, 417);
            usersBtn.Name = "usersBtn";
            usersBtn.Size = new System.Drawing.Size(164, 23);
            usersBtn.TabIndex = 11;
            usersBtn.Text = "User Mode";
            usersBtn.UseVisualStyleBackColor = false;
            usersBtn.Click += usersBtn_Click;
            // 
            // productsBtn
            // 
            productsBtn.BackColor = System.Drawing.SystemColors.ActiveBorder;
            productsBtn.Font = new System.Drawing.Font("Comic Sans MS", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            productsBtn.Location = new System.Drawing.Point(182, 417);
            productsBtn.Name = "productsBtn";
            productsBtn.Size = new System.Drawing.Size(174, 23);
            productsBtn.TabIndex = 12;
            productsBtn.Text = "Product mode";
            productsBtn.UseVisualStyleBackColor = false;
            productsBtn.Click += productsBtn_Click;
            // 
            // categoryLbl
            // 
            categoryLbl.AutoSize = true;
            categoryLbl.Font = new System.Drawing.Font("Comic Sans MS", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            categoryLbl.Location = new System.Drawing.Point(11, 156);
            categoryLbl.Name = "categoryLbl";
            categoryLbl.Size = new System.Drawing.Size(103, 27);
            categoryLbl.TabIndex = 13;
            categoryLbl.Text = "Category:";
            // 
            // categoryTextBox
            // 
            categoryTextBox.Location = new System.Drawing.Point(125, 160);
            categoryTextBox.Name = "categoryTextBox";
            categoryTextBox.Size = new System.Drawing.Size(200, 23);
            categoryTextBox.TabIndex = 14;
            // 
            // resetPasswordBtn
            // 
            resetPasswordBtn.BackColor = System.Drawing.SystemColors.ActiveBorder;
            resetPasswordBtn.Font = new System.Drawing.Font("Comic Sans MS", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            resetPasswordBtn.Location = new System.Drawing.Point(472, 354);
            resetPasswordBtn.Name = "resetPasswordBtn";
            resetPasswordBtn.Size = new System.Drawing.Size(197, 23);
            resetPasswordBtn.TabIndex = 15;
            resetPasswordBtn.Text = "Reset Password";
            resetPasswordBtn.UseVisualStyleBackColor = false;
            resetPasswordBtn.Click += resetPasswordBtn_Click;
            // 
            // AdminPanel
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.SlateBlue;
            ClientSize = new System.Drawing.Size(800, 450);
            Controls.Add(resetPasswordBtn);
            Controls.Add(categoryTextBox);
            Controls.Add(categoryLbl);
            Controls.Add(productsBtn);
            Controls.Add(usersBtn);
            Controls.Add(passwordLbl);
            Controls.Add(emailLbl);
            Controls.Add(usernameLbl);
            Controls.Add(isAdminCheckBox);
            Controls.Add(passwordTextBox);
            Controls.Add(emailTextBox);
            Controls.Add(usernameTextBox);
            Controls.Add(deleteBtn);
            Controls.Add(updateBtn);
            Controls.Add(addBtn);
            Controls.Add(dataGridViewUsers);
            Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
            Name = "AdminPanel";
            Text = "AdminPanel - User Management";
            ((System.ComponentModel.ISupportInitialize)dataGridViewUsers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridViewUsers;
        private System.Windows.Forms.Button addBtn;
        private System.Windows.Forms.Button updateBtn;
        private System.Windows.Forms.Button deleteBtn;
        private System.Windows.Forms.TextBox usernameTextBox;
        private System.Windows.Forms.TextBox emailTextBox;
        private System.Windows.Forms.TextBox passwordTextBox;
        private System.Windows.Forms.CheckBox isAdminCheckBox;
        private System.Windows.Forms.Label usernameLbl;
        private System.Windows.Forms.Label emailLbl;
        private System.Windows.Forms.Label passwordLbl;
        private System.Windows.Forms.Button usersBtn;
        private System.Windows.Forms.Button productsBtn;
        private System.Windows.Forms.Label categoryLbl;
        private System.Windows.Forms.TextBox categoryTextBox;
        private System.Windows.Forms.Button resetPasswordBtn;
    }
}