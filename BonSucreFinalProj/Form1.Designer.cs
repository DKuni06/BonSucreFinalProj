namespace BonSucreFinalProj
{
    partial class FrmBonSucre
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            grpBxAddReview = new GroupBox();
            cmbBxDssrt = new ComboBox();
            cmbBxCstmr = new ComboBox();
            txtBxReviewScore = new TextBox();
            btnAddReview = new Button();
            lblReviewScore = new Label();
            lblDssrt = new Label();
            lblCstmr = new Label();
            btnAddCstmrForm = new Button();
            btnAddDssrt = new Button();
            grpBxAddReview.SuspendLayout();
            SuspendLayout();
            // 
            // grpBxAddReview
            // 
            grpBxAddReview.Controls.Add(cmbBxDssrt);
            grpBxAddReview.Controls.Add(cmbBxCstmr);
            grpBxAddReview.Controls.Add(txtBxReviewScore);
            grpBxAddReview.Controls.Add(btnAddReview);
            grpBxAddReview.Controls.Add(lblReviewScore);
            grpBxAddReview.Controls.Add(lblDssrt);
            grpBxAddReview.Controls.Add(lblCstmr);
            grpBxAddReview.Location = new Point(44, 36);
            grpBxAddReview.Name = "grpBxAddReview";
            grpBxAddReview.Size = new Size(289, 311);
            grpBxAddReview.TabIndex = 0;
            grpBxAddReview.TabStop = false;
            grpBxAddReview.Text = "Add Review";
            grpBxAddReview.Enter += grpBxAddReview_Enter;
            // 
            // cmbBxDssrt
            // 
            cmbBxDssrt.FormattingEnabled = true;
            cmbBxDssrt.Location = new Point(132, 127);
            cmbBxDssrt.Name = "cmbBxDssrt";
            cmbBxDssrt.Size = new Size(121, 23);
            cmbBxDssrt.TabIndex = 6;
            // 
            // cmbBxCstmr
            // 
            cmbBxCstmr.FormattingEnabled = true;
            cmbBxCstmr.Location = new Point(132, 60);
            cmbBxCstmr.Name = "cmbBxCstmr";
            cmbBxCstmr.Size = new Size(121, 23);
            cmbBxCstmr.TabIndex = 5;
            // 
            // txtBxReviewScore
            // 
            txtBxReviewScore.Location = new Point(132, 191);
            txtBxReviewScore.Name = "txtBxReviewScore";
            txtBxReviewScore.Size = new Size(121, 23);
            txtBxReviewScore.TabIndex = 4;
            // 
            // btnAddReview
            // 
            btnAddReview.Location = new Point(79, 247);
            btnAddReview.Name = "btnAddReview";
            btnAddReview.Size = new Size(125, 43);
            btnAddReview.TabIndex = 3;
            btnAddReview.Text = "Add Review";
            btnAddReview.UseVisualStyleBackColor = true;
            btnAddReview.Click += btnAddReview_Click;
            // 
            // lblReviewScore
            // 
            lblReviewScore.AutoSize = true;
            lblReviewScore.Location = new Point(29, 195);
            lblReviewScore.Name = "lblReviewScore";
            lblReviewScore.Size = new Size(76, 15);
            lblReviewScore.TabIndex = 2;
            lblReviewScore.Text = "Review Score";
            // 
            // lblDssrt
            // 
            lblDssrt.AutoSize = true;
            lblDssrt.Location = new Point(60, 131);
            lblDssrt.Name = "lblDssrt";
            lblDssrt.Size = new Size(45, 15);
            lblDssrt.TabIndex = 1;
            lblDssrt.Text = "Dessert";
            // 
            // lblCstmr
            // 
            lblCstmr.AutoSize = true;
            lblCstmr.Location = new Point(46, 64);
            lblCstmr.Name = "lblCstmr";
            lblCstmr.Size = new Size(59, 15);
            lblCstmr.TabIndex = 0;
            lblCstmr.Text = "Customer";
            // 
            // btnAddCstmrForm
            // 
            btnAddCstmrForm.Location = new Point(359, 100);
            btnAddCstmrForm.Name = "btnAddCstmrForm";
            btnAddCstmrForm.Size = new Size(126, 67);
            btnAddCstmrForm.TabIndex = 1;
            btnAddCstmrForm.Text = "Add Customer";
            btnAddCstmrForm.UseVisualStyleBackColor = true;
            btnAddCstmrForm.Click += btnAddCstmrForm_Click;
            // 
            // btnAddDssrt
            // 
            btnAddDssrt.Location = new Point(359, 227);
            btnAddDssrt.Name = "btnAddDssrt";
            btnAddDssrt.Size = new Size(126, 67);
            btnAddDssrt.TabIndex = 2;
            btnAddDssrt.Text = "Add Dessert";
            btnAddDssrt.UseVisualStyleBackColor = true;
            btnAddDssrt.Click += btnAddDssrt_Click;
            // 
            // FrmBonSucre
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(509, 382);
            Controls.Add(btnAddDssrt);
            Controls.Add(btnAddCstmrForm);
            Controls.Add(grpBxAddReview);
            Name = "FrmBonSucre";
            Text = "Bon Sucre";
            grpBxAddReview.ResumeLayout(false);
            grpBxAddReview.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpBxAddReview;
        private ComboBox cmbBxDssrt;
        private ComboBox cmbBxCstmr;
        private TextBox txtBxReviewScore;
        private Button btnAddReview;
        private Label lblReviewScore;
        private Label lblDssrt;
        private Label lblCstmr;
        private Button btnAddCstmrForm;
        private Button btnAddDssrt;
    }
}
