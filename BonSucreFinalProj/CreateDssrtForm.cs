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

            loadData();
        }

        private void loadData()
        {
            List<Dessert> desserts = DessertDB.GetAllDesserts();
            // Dessert combo box
            cmbBxDssrtCategory.DataSource = desserts
            .Select(dessert => dessert.Category) // Select only the Category property from each Dessert object
            .Where(category => !string.IsNullOrWhiteSpace(category)) // Filter out null or whitespace categories
            .Distinct() // Get only unique categories
            .ToList(); // Convert the result to a List<string>
        }

        private void btnCreateDssrt_Click(object sender, EventArgs e)
        {
            Dessert Dess = new Dessert();
            if (string.IsNullOrEmpty(txtDssrtName.Text) || string.IsNullOrEmpty(txtDssrtPrice.Text) || cmbBxDssrtCategory.SelectedItem == null)
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }
            else if (!double.TryParse(txtDssrtPrice.Text, out double price) || price <= 0)
            {
                MessageBox.Show("Please enter a valid price.");
                return;
            }
            Dess.Name = txtDssrtName.Text;
            Dess.Price = Convert.ToDouble(txtDssrtPrice.Text);
            Dess.Category = cmbBxDssrtCategory.SelectedValue.ToString();

            DessertDB.AddDessert(Dess);
            MessageBox.Show("Successfully added dessert!");
            Close();
        }
    }
}
