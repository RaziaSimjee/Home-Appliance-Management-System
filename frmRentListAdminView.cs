using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HomeApplianceRentalSystem
{
    public partial class frmRentListAdminView : Form
    {
        RentalSystemDataSetTableAdapters.RentListTableAdapter objRentList = new RentalSystemDataSetTableAdapters.RentListTableAdapter();
        public frmRentListAdminView()
        {
            InitializeComponent();
        }

        // To open the admin home page
        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmAdminHomePage admin = new frmAdminHomePage();
            admin.ShowDialog();
            this.Close();
        }


        // To display the rent list of all customers
        private void frmRentListAdminView_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = objRentList.GetData();
        }
    }
}
