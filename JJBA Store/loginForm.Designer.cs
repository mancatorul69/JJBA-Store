namespace JJBA_Store
{
        partial class loginForm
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(loginForm));
            loginbtn = new System.Windows.Forms.Button();
            registerbtn = new System.Windows.Forms.Button();
            usernamelbl = new System.Windows.Forms.Label();
            passwordlbl = new System.Windows.Forms.Label();
            usernameTextBox1 = new System.Windows.Forms.TextBox();
            passwordTextBox2 = new System.Windows.Forms.TextBox();
            loginTitlelbl = new System.Windows.Forms.Label();
            noAccountlbl = new System.Windows.Forms.Label();
            errorProvider1 = new System.Windows.Forms.ErrorProvider(components);
            showPasswordBtn = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // loginbtn
            // 
            loginbtn.Anchor = System.Windows.Forms.AnchorStyles.None;
            loginbtn.BackColor = System.Drawing.SystemColors.ActiveBorder;
            loginbtn.Font = new System.Drawing.Font("Comic Sans MS", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            loginbtn.Location = new System.Drawing.Point(369, 292);
            loginbtn.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            loginbtn.Name = "loginbtn";
            loginbtn.Size = new System.Drawing.Size(200, 37);
            loginbtn.TabIndex = 0;
            loginbtn.Text = "Login";
            loginbtn.UseVisualStyleBackColor = false;
            loginbtn.Click += loginbtn_Click;
            // 
            // registerbtn
            // 
            registerbtn.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            registerbtn.BackColor = System.Drawing.SystemColors.ActiveBorder;
            registerbtn.Font = new System.Drawing.Font("Comic Sans MS", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            registerbtn.Location = new System.Drawing.Point(745, 32);
            registerbtn.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            registerbtn.Name = "registerbtn";
            registerbtn.Size = new System.Drawing.Size(154, 27);
            registerbtn.TabIndex = 1;
            registerbtn.Text = "Register Now!";
            registerbtn.UseVisualStyleBackColor = false;
            registerbtn.Click += registerbtn_Click;
            // 
            // usernamelbl
            // 
            usernamelbl.Anchor = System.Windows.Forms.AnchorStyles.None;
            usernamelbl.AutoSize = true;
            usernamelbl.BackColor = System.Drawing.Color.Transparent;
            usernamelbl.Font = new System.Drawing.Font("Comic Sans MS", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            usernamelbl.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            usernamelbl.Location = new System.Drawing.Point(115, 108);
            usernamelbl.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            usernamelbl.Name = "usernamelbl";
            usernamelbl.Size = new System.Drawing.Size(110, 27);
            usernamelbl.TabIndex = 2;
            usernamelbl.Text = "Username:";
            // 
            // passwordlbl
            // 
            passwordlbl.Anchor = System.Windows.Forms.AnchorStyles.None;
            passwordlbl.AutoSize = true;
            passwordlbl.Font = new System.Drawing.Font("Comic Sans MS", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            passwordlbl.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            passwordlbl.Location = new System.Drawing.Point(115, 216);
            passwordlbl.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            passwordlbl.Name = "passwordlbl";
            passwordlbl.Size = new System.Drawing.Size(102, 27);
            passwordlbl.TabIndex = 4;
            passwordlbl.Text = "Password:";
            // 
            // usernameTextBox1
            // 
            usernameTextBox1.Anchor = System.Windows.Forms.AnchorStyles.None;
            usernameTextBox1.Location = new System.Drawing.Point(273, 117);
            usernameTextBox1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            usernameTextBox1.Name = "usernameTextBox1";
            usernameTextBox1.Size = new System.Drawing.Size(426, 23);
            usernameTextBox1.TabIndex = 5;
            usernameTextBox1.TextChanged += textBox1_TextChanged;
            // 
            // passwordTextBox2
            // 
            passwordTextBox2.Anchor = System.Windows.Forms.AnchorStyles.None;
            passwordTextBox2.Location = new System.Drawing.Point(273, 224);
            passwordTextBox2.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            passwordTextBox2.Name = "passwordTextBox2";
            passwordTextBox2.PasswordChar = '*';
            passwordTextBox2.Size = new System.Drawing.Size(426, 23);
            passwordTextBox2.TabIndex = 7;
            // 
            // loginTitlelbl
            // 
            loginTitlelbl.Anchor = System.Windows.Forms.AnchorStyles.None;
            loginTitlelbl.AutoSize = true;
            loginTitlelbl.Font = new System.Drawing.Font("Comic Sans MS", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            loginTitlelbl.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            loginTitlelbl.Location = new System.Drawing.Point(389, 14);
            loginTitlelbl.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            loginTitlelbl.Name = "loginTitlelbl";
            loginTitlelbl.Size = new System.Drawing.Size(164, 45);
            loginTitlelbl.TabIndex = 8;
            loginTitlelbl.Text = "Welcome!";
            // 
            // noAccountlbl
            // 
            noAccountlbl.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            noAccountlbl.AutoSize = true;
            noAccountlbl.Font = new System.Drawing.Font("Comic Sans MS", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            noAccountlbl.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            noAccountlbl.Location = new System.Drawing.Point(745, 10);
            noAccountlbl.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            noAccountlbl.Name = "noAccountlbl";
            noAccountlbl.Size = new System.Drawing.Size(159, 19);
            noAccountlbl.TabIndex = 9;
            noAccountlbl.Text = "Don't have an account?";
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // showPasswordBtn
            // 
            showPasswordBtn.BackColor = System.Drawing.SystemColors.ActiveBorder;
            showPasswordBtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            showPasswordBtn.Font = new System.Drawing.Font("Comic Sans MS", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            showPasswordBtn.Location = new System.Drawing.Point(706, 224);
            showPasswordBtn.Name = "showPasswordBtn";
            showPasswordBtn.Size = new System.Drawing.Size(44, 23);
            showPasswordBtn.TabIndex = 10;
            showPasswordBtn.Text = "Show";
            showPasswordBtn.UseVisualStyleBackColor = false;
            showPasswordBtn.Click += showPasswordbtn_Click;
            // 
            // loginForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.SlateBlue;
            BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            ClientSize = new System.Drawing.Size(933, 519);
            Controls.Add(showPasswordBtn);
            Controls.Add(noAccountlbl);
            Controls.Add(loginTitlelbl);
            Controls.Add(passwordTextBox2);
            Controls.Add(usernameTextBox1);
            Controls.Add(passwordlbl);
            Controls.Add(usernamelbl);
            Controls.Add(registerbtn);
            Controls.Add(loginbtn);
            Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
            Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            Name = "loginForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "日本 Store";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button loginbtn;
            private System.Windows.Forms.Button registerbtn;
            private System.Windows.Forms.Label usernamelbl;
            private System.Windows.Forms.Label passwordlbl;
            private System.Windows.Forms.TextBox usernameTextBox1;
            private System.Windows.Forms.TextBox passwordTextBox2;
            private System.Windows.Forms.Label loginTitlelbl;
            private System.Windows.Forms.Label noAccountlbl;
            private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.Button showPasswordBtn;
    }
    


}

