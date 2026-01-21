namespace JJBA_Store
{
    partial class mainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(mainForm));
            adminToolsBtn = new System.Windows.Forms.Button();
            dataGridViewProducts = new System.Windows.Forms.DataGridView();
            buyBtn = new System.Windows.Forms.Button();
            categoryComboBox = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)dataGridViewProducts).BeginInit();
            SuspendLayout();
            // 
            // adminToolsBtn
            // 
            adminToolsBtn.Font = new System.Drawing.Font("Comic Sans MS", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            adminToolsBtn.Location = new System.Drawing.Point(12, 394);
            adminToolsBtn.Name = "adminToolsBtn";
            adminToolsBtn.Size = new System.Drawing.Size(97, 23);
            adminToolsBtn.TabIndex = 0;
            adminToolsBtn.Text = "Admin Tools";
            adminToolsBtn.UseVisualStyleBackColor = true;
            adminToolsBtn.Click += adminToolsBtn_Click;
            // 
            // dataGridViewProducts
            // 
            dataGridViewProducts.AllowUserToAddRows = false;
            dataGridViewProducts.AllowUserToDeleteRows = false;
            dataGridViewProducts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewProducts.Location = new System.Drawing.Point(12, 12);
            dataGridViewProducts.Name = "dataGridViewProducts";
            dataGridViewProducts.ReadOnly = true;
            dataGridViewProducts.Size = new System.Drawing.Size(874, 223);
            dataGridViewProducts.TabIndex = 1;
            // 
            // buyBtn
            // 
            buyBtn.BackColor = System.Drawing.SystemColors.ActiveBorder;
            buyBtn.Font = new System.Drawing.Font("Comic Sans MS", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            buyBtn.Location = new System.Drawing.Point(305, 297);
            buyBtn.Name = "buyBtn";
            buyBtn.Size = new System.Drawing.Size(245, 120);
            buyBtn.TabIndex = 2;
            buyBtn.Text = "BUY";
            buyBtn.UseVisualStyleBackColor = false;
            buyBtn.Click += buyBtn_Click;
            // 
            // categoryComboBox
            // 
            categoryComboBox.BackColor = System.Drawing.SystemColors.ActiveBorder;
            categoryComboBox.FormattingEnabled = true;
            categoryComboBox.Items.AddRange(new object[] { "Decorations", "Drinkware", "Clothing", "Jewelry" });
            categoryComboBox.Location = new System.Drawing.Point(34, 262);
            categoryComboBox.Name = "categoryComboBox";
            categoryComboBox.Size = new System.Drawing.Size(121, 23);
            categoryComboBox.TabIndex = 3;
            categoryComboBox.Text = "Filter By";
            categoryComboBox.SelectedIndexChanged += categoryComboBox_SelectedIndexChanged;
            // 
            // mainForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.SlateBlue;
            ClientSize = new System.Drawing.Size(898, 429);
            Controls.Add(categoryComboBox);
            Controls.Add(buyBtn);
            Controls.Add(dataGridViewProducts);
            Controls.Add(adminToolsBtn);
            Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
            Name = "mainForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "JJBA Store";
            FormClosed += mainForm_FormClosed;
            Load += mainForm_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewProducts).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Button adminToolsBtn;
        private System.Windows.Forms.DataGridView dataGridViewProducts;
        private System.Windows.Forms.Button buyBtn;
        private System.Windows.Forms.ComboBox categoryComboBox;
    }
}