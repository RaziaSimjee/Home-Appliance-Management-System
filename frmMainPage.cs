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
    public partial class frmMainPage : Form
    {
        public frmMainPage()
        {
            InitializeComponent();
        }

        // This will open up the admin login form
        private void btnAdmin_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmAdminLogin frmAdminLogin = new frmAdminLogin();
            frmAdminLogin.ShowDialog();
            this.Close();
        }

        // This will open up the customer login form
        private void btnCustomer_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmCustomerLogin frmCustomerLogin = new frmCustomerLogin();
            frmCustomerLogin.ShowDialog();
            this.Close();
        }
    }
}
