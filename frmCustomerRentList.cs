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
    public partial class frmCustomerRentList : Form
    {
        RentalSystemDataSetTableAdapters.RentListTableAdapter objRentList = new RentalSystemDataSetTableAdapters.RentListTableAdapter();
        public frmCustomerRentList()
        {
            InitializeComponent();
        }

        // To open the customer home page
        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmCustomerHomePage customer = new frmCustomerHomePage();
            customer.ShowDialog();
            this.Close();

        }

        // To display the information about the appliances rented by the customer
        private void frmCustomerRentList_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = objRentList.ToDisplay(frmCustomerLogin.cusID);
            dataGridView1.Columns[0].Visible = false;
            dataGridView1.Columns[1].Visible = false;
            dataGridView1.Columns[2].Visible = false;



        }
    }
}
