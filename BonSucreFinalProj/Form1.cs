using Microsoft.Data.SqlClient;

namespace BonSucreFinalProj
{
    public partial class FrmBonSucre : Form
    {
        public FrmBonSucre()
        {
            InitializeComponent();
        }

        private void grpBxAddReview_Enter(object sender, EventArgs e)
        {

        }

        private void btnAddCstmrForm_Click(object sender, EventArgs e)
        {
            CreateCstmrForm cstmrForm = new CreateCstmrForm();
            cstmrForm.ShowDialog();
        }

        private void btnAddDssrt_Click(object sender, EventArgs e)
        {
            CreateDssrtForm dssrtForm = new CreateDssrtForm();
            dssrtForm.ShowDialog();
        }
    }
}
