namespace JJBA_Store
{
    partial class registerForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(registerForm));
            signUpBtn = new System.Windows.Forms.Button();
            registerTitleLbl = new System.Windows.Forms.Label();
            usernameLbl = new System.Windows.Forms.Label();
            emailLbl = new System.Windows.Forms.Label();
            registerPassLbl = new System.Windows.Forms.Label();
            confirmPassLbl = new System.Windows.Forms.Label();
            registerPictureBox = new System.Windows.Forms.PictureBox();
            registerUsernameTextBox = new System.Windows.Forms.TextBox();
            registerEmailTextBox = new System.Windows.Forms.TextBox();
            registerPasswordTextBox = new System.Windows.Forms.TextBox();
            registerConfirmPasswordTextBox = new System.Windows.Forms.TextBox();
            errorProvider1 = new System.Windows.Forms.ErrorProvider(components);
            registerShowConfirmPasswordBtn = new System.Windows.Forms.Button();
            registerShowPasswordBtn = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)registerPictureBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // signUpBtn
            // 
            signUpBtn.Anchor = System.Windows.Forms.AnchorStyles.None;
            signUpBtn.BackColor = System.Drawing.SystemColors.ActiveBorder;
            signUpBtn.Font = new System.Drawing.Font("Comic Sans MS", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            signUpBtn.Location = new System.Drawing.Point(311, 342);
            signUpBtn.Name = "signUpBtn";
            signUpBtn.Size = new System.Drawing.Size(183, 46);
            signUpBtn.TabIndex = 0;
            signUpBtn.Text = "REGISTER";
            signUpBtn.UseVisualStyleBackColor = false;
            signUpBtn.Click += signUpBtn_Click;
            // 
            // registerTitleLbl
            // 
            registerTitleLbl.Anchor = System.Windows.Forms.AnchorStyles.Top;
            registerTitleLbl.AutoSize = true;
            registerTitleLbl.Font = new System.Drawing.Font("Comic Sans MS", 24F, System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, 0);
            registerTitleLbl.Location = new System.Drawing.Point(320, 29);
            registerTitleLbl.Name = "registerTitleLbl";
            registerTitleLbl.Size = new System.Drawing.Size(162, 45);
            registerTitleLbl.TabIndex = 1;
            registerTitleLbl.Text = "SIGN UP";
            registerTitleLbl.Click += label1_Click;
            // 
            // usernameLbl
            // 
            usernameLbl.Anchor = System.Windows.Forms.AnchorStyles.None;
            usernameLbl.AutoSize = true;
            usernameLbl.Font = new System.Drawing.Font("Comic Sans MS", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            usernameLbl.Location = new System.Drawing.Point(65, 119);
            usernameLbl.Name = "usernameLbl";
            usernameLbl.Size = new System.Drawing.Size(110, 27);
            usernameLbl.TabIndex = 2;
            usernameLbl.Text = "Username:";
            usernameLbl.Click += usernameLbl_Click;
            // 
            // emailLbl
            // 
            emailLbl.Anchor = System.Windows.Forms.AnchorStyles.None;
            emailLbl.AutoSize = true;
            emailLbl.Font = new System.Drawing.Font("Comic Sans MS", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            emailLbl.Location = new System.Drawing.Point(74, 169);
            emailLbl.Name = "emailLbl";
            emailLbl.Size = new System.Drawing.Size(80, 27);
            emailLbl.TabIndex = 3;
            emailLbl.Text = "E-mail:";
            // 
            // registerPassLbl
            // 
            registerPassLbl.Anchor = System.Windows.Forms.AnchorStyles.None;
            registerPassLbl.AutoSize = true;
            registerPassLbl.Font = new System.Drawing.Font("Comic Sans MS", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            registerPassLbl.Location = new System.Drawing.Point(65, 222);
            registerPassLbl.Name = "registerPassLbl";
            registerPassLbl.Size = new System.Drawing.Size(102, 27);
            registerPassLbl.TabIndex = 4;
            registerPassLbl.Text = "Password:";
            // 
            // confirmPassLbl
            // 
            confirmPassLbl.Anchor = System.Windows.Forms.AnchorStyles.None;
            confirmPassLbl.AutoSize = true;
            confirmPassLbl.Font = new System.Drawing.Font("Comic Sans MS", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            confirmPassLbl.Location = new System.Drawing.Point(23, 272);
            confirmPassLbl.Name = "confirmPassLbl";
            confirmPassLbl.Size = new System.Drawing.Size(181, 27);
            confirmPassLbl.TabIndex = 5;
            confirmPassLbl.Text = "Confirm Password:";
            // 
            // registerPictureBox
            // 
            registerPictureBox.Anchor = System.Windows.Forms.AnchorStyles.None;
            registerPictureBox.ErrorImage = null;
            registerPictureBox.Image = (System.Drawing.Image)resources.GetObject("registerPictureBox.Image");
            registerPictureBox.InitialImage = (System.Drawing.Image)resources.GetObject("registerPictureBox.InitialImage");
            registerPictureBox.Location = new System.Drawing.Point(583, 108);
            registerPictureBox.Name = "registerPictureBox";
            registerPictureBox.Size = new System.Drawing.Size(205, 205);
            registerPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            registerPictureBox.TabIndex = 6;
            registerPictureBox.TabStop = false;
            // 
            // registerUsernameTextBox
            // 
            registerUsernameTextBox.Anchor = System.Windows.Forms.AnchorStyles.None;
            registerUsernameTextBox.Location = new System.Drawing.Point(228, 125);
            registerUsernameTextBox.Name = "registerUsernameTextBox";
            registerUsernameTextBox.Size = new System.Drawing.Size(288, 23);
            registerUsernameTextBox.TabIndex = 7;
            registerUsernameTextBox.TextChanged += textBox1_TextChanged;
            // 
            // registerEmailTextBox
            // 
            registerEmailTextBox.Anchor = System.Windows.Forms.AnchorStyles.None;
            registerEmailTextBox.Location = new System.Drawing.Point(228, 173);
            registerEmailTextBox.Name = "registerEmailTextBox";
            registerEmailTextBox.Size = new System.Drawing.Size(288, 23);
            registerEmailTextBox.TabIndex = 8;
            registerEmailTextBox.TextChanged += registerEmailTextBox_TextChanged;
            // 
            // registerPasswordTextBox
            // 
            registerPasswordTextBox.Anchor = System.Windows.Forms.AnchorStyles.None;
            registerPasswordTextBox.Location = new System.Drawing.Point(228, 226);
            registerPasswordTextBox.Name = "registerPasswordTextBox";
            registerPasswordTextBox.PasswordChar = '*';
            registerPasswordTextBox.Size = new System.Drawing.Size(288, 23);
            registerPasswordTextBox.TabIndex = 9;
            // 
            // registerConfirmPasswordTextBox
            // 
            registerConfirmPasswordTextBox.Anchor = System.Windows.Forms.AnchorStyles.None;
            registerConfirmPasswordTextBox.Location = new System.Drawing.Point(228, 276);
            registerConfirmPasswordTextBox.Name = "registerConfirmPasswordTextBox";
            registerConfirmPasswordTextBox.PasswordChar = '*';
            registerConfirmPasswordTextBox.Size = new System.Drawing.Size(288, 23);
            registerConfirmPasswordTextBox.TabIndex = 10;
            registerConfirmPasswordTextBox.TextChanged += registerConfirmPasswordTextBox_TextChanged;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // registerShowConfirmPasswordBtn
            // 
            registerShowConfirmPasswordBtn.BackColor = System.Drawing.SystemColors.ActiveBorder;
            registerShowConfirmPasswordBtn.Font = new System.Drawing.Font("Comic Sans MS", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            registerShowConfirmPasswordBtn.Location = new System.Drawing.Point(522, 276);
            registerShowConfirmPasswordBtn.Name = "registerShowConfirmPasswordBtn";
            registerShowConfirmPasswordBtn.Size = new System.Drawing.Size(47, 23);
            registerShowConfirmPasswordBtn.TabIndex = 11;
            registerShowConfirmPasswordBtn.Text = "Show";
            registerShowConfirmPasswordBtn.UseVisualStyleBackColor = false;
            registerShowConfirmPasswordBtn.Click += registerShowConfirmPasswordBtn_Click;
            // 
            // registerShowPasswordBtn
            // 
            registerShowPasswordBtn.BackColor = System.Drawing.SystemColors.ActiveBorder;
            registerShowPasswordBtn.Font = new System.Drawing.Font("Comic Sans MS", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            registerShowPasswordBtn.Location = new System.Drawing.Point(522, 226);
            registerShowPasswordBtn.Name = "registerShowPasswordBtn";
            registerShowPasswordBtn.Size = new System.Drawing.Size(47, 23);
            registerShowPasswordBtn.TabIndex = 12;
            registerShowPasswordBtn.Text = "Show";
            registerShowPasswordBtn.UseVisualStyleBackColor = false;
            registerShowPasswordBtn.Click += registerShowPasswordBtn_Click;
            // 
            // registerForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.SlateBlue;
            ClientSize = new System.Drawing.Size(800, 450);
            Controls.Add(registerShowPasswordBtn);
            Controls.Add(registerShowConfirmPasswordBtn);
            Controls.Add(registerConfirmPasswordTextBox);
            Controls.Add(registerPasswordTextBox);
            Controls.Add(registerEmailTextBox);
            Controls.Add(registerUsernameTextBox);
            Controls.Add(registerPictureBox);
            Controls.Add(confirmPassLbl);
            Controls.Add(registerPassLbl);
            Controls.Add(emailLbl);
            Controls.Add(usernameLbl);
            Controls.Add(registerTitleLbl);
            Controls.Add(signUpBtn);
            Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
            Name = "registerForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Register";
            ((System.ComponentModel.ISupportInitialize)registerPictureBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Button signUpBtn;
        private System.Windows.Forms.Label registerTitleLbl;
        private System.Windows.Forms.Label usernameLbl;
        private System.Windows.Forms.Label emailLbl;
        private System.Windows.Forms.Label registerPassLbl;
        private System.Windows.Forms.Label confirmPassLbl;
        private System.Windows.Forms.PictureBox registerPictureBox;
        private System.Windows.Forms.TextBox registerUsernameTextBox;
        private System.Windows.Forms.TextBox registerEmailTextBox;
        private System.Windows.Forms.TextBox registerPasswordTextBox;
        private System.Windows.Forms.TextBox registerConfirmPasswordTextBox;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.Button registerShowConfirmPasswordBtn;
        private System.Windows.Forms.Button registerShowPasswordBtn;
    }
}