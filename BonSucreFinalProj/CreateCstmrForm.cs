using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace BonSucreFinalProj
{
    public partial class CreateCstmrForm : Form
    {
        public CreateCstmrForm()
        {
            InitializeComponent();
        }

        private void btnCreateCstmr_Click(object sender, EventArgs e)
        {
            Customer Cust = new Customer();
            if (string.IsNullOrEmpty(txtCstmrName.Text) || string.IsNullOrEmpty(txtCstmrEmail.Text))
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }
            Cust.Name = txtCstmrName.Text;

            if (!txtCstmrEmail.Text.Contains("@") || !txtCstmrEmail.Text.Contains("."))
            {
                MessageBox.Show("Please enter a valid email address.");
                return;
            } else if (txtCstmrEmail.Text.Length < 6) // Minimum length for a valid email address (e.g., A@B.CC)
            {
                MessageBox.Show("Please enter a valid email address.");
                return;
            }

            Cust.Email = txtCstmrEmail.Text;

            if (dtpCstmrDOB.Value >= DateTime.Now)
            {
                MessageBox.Show("Date of birth cannot be current or in the future.");
                return;
            }
            Cust.DateOfBirth = dtpCstmrDOB.Value;

            CustomerDB.AddCustomer(Cust);
            MessageBox.Show("Successfully added customer!");
            Close();
        }
    }
}
