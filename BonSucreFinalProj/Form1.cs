using Microsoft.Data.SqlClient;

namespace BonSucreFinalProj
{
    public partial class FrmBonSucre : Form
    {
        public FrmBonSucre()
        {
            InitializeComponent();

            LoadData();
        }

        private void grpBxAddReview_Enter(object sender, EventArgs e)
        {

        }

        private void LoadData()
        {
            List<Customer> customers = CustomerDB.GetAllCustomers();
            List<Dessert> desserts = DessertDB.GetAllDesserts();
            // customer combo box
            cmbBxCstmr.DataSource = customers;
            cmbBxCstmr.DisplayMember = "Name";
            cmbBxCstmr.ValueMember = "CustomerID";
            // Dessert combo box
            cmbBxDssrt.DataSource = desserts;
            cmbBxDssrt.DisplayMember = "Name";
            cmbBxDssrt.ValueMember = "DessertID";

        }

        private void btnAddCstmrForm_Click(object sender, EventArgs e)
        {
            CreateCstmrForm cstmrForm = new CreateCstmrForm();
            cstmrForm.ShowDialog();
            LoadData();
        }

        private void btnAddDssrt_Click(object sender, EventArgs e)
        {
            CreateDssrtForm dssrtForm = new CreateDssrtForm();
            dssrtForm.ShowDialog();
            LoadData();
        }

        private void btnAddReview_Click(object sender, EventArgs e)
        {  

            Review rvw = new Review();
            if (string.IsNullOrEmpty(txtBxReviewScore.Text) || !int.TryParse(txtBxReviewScore.Text, out int score))
            {
                MessageBox.Show("Please enter a score between 1 and 5.");
                return;
            }
            else if (Convert.ToSByte(txtBxReviewScore.Text) >=1 && Convert.ToSByte(txtBxReviewScore.Text) <=5)
            {
                rvw.Score = Convert.ToInt32(txtBxReviewScore.Text);
            }
            else
            {
                MessageBox.Show("Please enter a score between 1 and 5.");
                return;
            }
            rvw.CustomerID = ((Customer)cmbBxCstmr.SelectedItem).CustomerID;
            rvw.DessertID = ((Dessert)cmbBxDssrt.SelectedItem).DessertID;
            ReviewDB.AddReview(rvw);
            MessageBox.Show("Successfully added review!");
        }
    }
}
