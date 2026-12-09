namespace BonSucreFinalProj
{
    partial class CreateCstmrForm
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
            lblCstmrName = new Label();
            lblCstmrEmail = new Label();
            lblCstmrDOB = new Label();
            txtCstmrName = new TextBox();
            txtCstmrEmail = new TextBox();
            btnCreateCstmr = new Button();
            dtpCstmrDOB = new DateTimePicker();
            SuspendLayout();
            // 
            // lblCstmrName
            // 
            lblCstmrName.AutoSize = true;
            lblCstmrName.Location = new Point(52, 37);
            lblCstmrName.Name = "lblCstmrName";
            lblCstmrName.Size = new Size(42, 15);
            lblCstmrName.TabIndex = 0;
            lblCstmrName.Text = "Name:";
            // 
            // lblCstmrEmail
            // 
            lblCstmrEmail.AutoSize = true;
            lblCstmrEmail.Location = new Point(55, 89);
            lblCstmrEmail.Name = "lblCstmrEmail";
            lblCstmrEmail.Size = new Size(39, 15);
            lblCstmrEmail.TabIndex = 1;
            lblCstmrEmail.Text = "Email:";
            // 
            // lblCstmrDOB
            // 
            lblCstmrDOB.AutoSize = true;
            lblCstmrDOB.Location = new Point(18, 141);
            lblCstmrDOB.Name = "lblCstmrDOB";
            lblCstmrDOB.Size = new Size(76, 15);
            lblCstmrDOB.TabIndex = 2;
            lblCstmrDOB.Text = "Date of birth:";
            // 
            // txtCstmrName
            // 
            txtCstmrName.Location = new Point(108, 33);
            txtCstmrName.Name = "txtCstmrName";
            txtCstmrName.Size = new Size(200, 23);
            txtCstmrName.TabIndex = 3;
            // 
            // txtCstmrEmail
            // 
            txtCstmrEmail.Location = new Point(108, 85);
            txtCstmrEmail.Name = "txtCstmrEmail";
            txtCstmrEmail.Size = new Size(200, 23);
            txtCstmrEmail.TabIndex = 4;
            // 
            // btnCreateCstmr
            // 
            btnCreateCstmr.Location = new Point(107, 190);
            btnCreateCstmr.Name = "btnCreateCstmr";
            btnCreateCstmr.Size = new Size(122, 56);
            btnCreateCstmr.TabIndex = 6;
            btnCreateCstmr.Text = "Add Customer";
            btnCreateCstmr.UseVisualStyleBackColor = true;
            btnCreateCstmr.Click += btnCreateCstmr_Click;
            // 
            // dtpCstmrDOB
            // 
            dtpCstmrDOB.Location = new Point(108, 137);
            dtpCstmrDOB.Name = "dtpCstmrDOB";
            dtpCstmrDOB.Size = new Size(200, 23);
            dtpCstmrDOB.TabIndex = 7;
            dtpCstmrDOB.Value = new DateTime(2026, 12, 8, 16, 4, 43, 0);
            // 
            // CreateCstmrForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(340, 268);
            Controls.Add(dtpCstmrDOB);
            Controls.Add(btnCreateCstmr);
            Controls.Add(txtCstmrEmail);
            Controls.Add(lblCstmrName);
            Controls.Add(txtCstmrName);
            Controls.Add(lblCstmrEmail);
            Controls.Add(lblCstmrDOB);
            Name = "CreateCstmrForm";
            Text = "Add Customer";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCstmrName;
        private Label lblCstmrEmail;
        private Label lblCstmrDOB;
        private TextBox txtCstmrName;
        private TextBox txtCstmrEmail;
        private Button btnCreateCstmr;
        private DateTimePicker dtpCstmrDOB;
    }
}