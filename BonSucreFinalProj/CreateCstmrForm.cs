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
            // Assume valid data

            Customer Cust = new Customer();
            Cust.Name = txtCstmrName.Text;
            Cust.Email = txtCstmrEmail.Text;
            Cust.DateOfBirth = dtpCstmrDOB.Value;

            CustomerDB.AddCustomer(Cust);
            MessageBox.Show("Successfully added customer!");
            Close();
        }
    }
}
