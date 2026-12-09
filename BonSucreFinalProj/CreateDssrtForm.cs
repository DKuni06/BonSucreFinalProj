using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace BonSucreFinalProj
{
    public partial class CreateDssrtForm : Form
    {
        public CreateDssrtForm()
        {
            InitializeComponent();
        }

        private void btnCreateDssrt_Click(object sender, EventArgs e)
        {
            Dessert Dess = new Dessert();
            Dess.Name = txtDssrtName.Text;
            Dess.Price = Convert.ToDouble(txtDssrtPrice.Text);
            Dess.Category = txtDssrtCategory.Text;

            DessertDB.AddDessert(Dess);
            MessageBox.Show("Successfully added dessert!");
            Close();
        }
    }
}
