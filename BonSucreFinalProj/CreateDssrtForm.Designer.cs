namespace BonSucreFinalProj
{
    partial class CreateDssrtForm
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
            btnCreateDssrt = new Button();
            lblDssrtName = new Label();
            lblDssrtPrice = new Label();
            lblDssrtCategory = new Label();
            txtDssrtName = new TextBox();
            txtDssrtPrice = new TextBox();
            cmbBxDssrtCategory = new ComboBox();
            SuspendLayout();
            // 
            // btnCreateDssrt
            // 
            btnCreateDssrt.Location = new Point(117, 190);
            btnCreateDssrt.Name = "btnCreateDssrt";
            btnCreateDssrt.Size = new Size(122, 56);
            btnCreateDssrt.TabIndex = 0;
            btnCreateDssrt.Text = "Add Dessert";
            btnCreateDssrt.UseVisualStyleBackColor = true;
            btnCreateDssrt.Click += btnCreateDssrt_Click;
            // 
            // lblDssrtName
            // 
            lblDssrtName.AutoSize = true;
            lblDssrtName.Location = new Point(52, 37);
            lblDssrtName.Name = "lblDssrtName";
            lblDssrtName.Size = new Size(42, 15);
            lblDssrtName.TabIndex = 1;
            lblDssrtName.Text = "Name:";
            // 
            // lblDssrtPrice
            // 
            lblDssrtPrice.AutoSize = true;
            lblDssrtPrice.Location = new Point(58, 89);
            lblDssrtPrice.Name = "lblDssrtPrice";
            lblDssrtPrice.Size = new Size(36, 15);
            lblDssrtPrice.TabIndex = 2;
            lblDssrtPrice.Text = "Price:";
            // 
            // lblDssrtCategory
            // 
            lblDssrtCategory.AutoSize = true;
            lblDssrtCategory.Location = new Point(36, 141);
            lblDssrtCategory.Name = "lblDssrtCategory";
            lblDssrtCategory.Size = new Size(58, 15);
            lblDssrtCategory.TabIndex = 3;
            lblDssrtCategory.Text = "Category:";
            // 
            // txtDssrtName
            // 
            txtDssrtName.Location = new Point(108, 33);
            txtDssrtName.Name = "txtDssrtName";
            txtDssrtName.Size = new Size(200, 23);
            txtDssrtName.TabIndex = 4;
            // 
            // txtDssrtPrice
            // 
            txtDssrtPrice.Location = new Point(108, 85);
            txtDssrtPrice.Name = "txtDssrtPrice";
            txtDssrtPrice.Size = new Size(200, 23);
            txtDssrtPrice.TabIndex = 5;
            // 
            // cmbBxDssrtCategory
            // 
            cmbBxDssrtCategory.FormattingEnabled = true;
            cmbBxDssrtCategory.Location = new Point(108, 138);
            cmbBxDssrtCategory.Name = "cmbBxDssrtCategory";
            cmbBxDssrtCategory.Size = new Size(200, 23);
            cmbBxDssrtCategory.TabIndex = 6;
            // 
            // CreateDssrtForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(340, 268);
            Controls.Add(cmbBxDssrtCategory);
            Controls.Add(txtDssrtPrice);
            Controls.Add(txtDssrtName);
            Controls.Add(lblDssrtCategory);
            Controls.Add(lblDssrtPrice);
            Controls.Add(lblDssrtName);
            Controls.Add(btnCreateDssrt);
            Name = "CreateDssrtForm";
            Text = "Add Dessert";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCreateDssrt;
        private Label lblDssrtName;
        private Label lblDssrtPrice;
        private Label lblDssrtCategory;
        private TextBox txtDssrtName;
        private TextBox txtDssrtPrice;
        private ComboBox cmbBxDssrtCategory;
    }
}