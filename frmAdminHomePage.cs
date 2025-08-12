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
    public partial class frmAdminHomePage : Form
    {
        public frmAdminHomePage()
        {
            InitializeComponent();
        }

        // Goes to the InsertAppliance form
        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            frmInsertAppliance frmInsertAppliance = new frmInsertAppliance();
            frmInsertAppliance.ShowDialog();
            this.Close();
        }

        // Goes to the ViewAppliance form
        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            frmViewAppliance frmViewAppliance = new frmViewAppliance();
            frmViewAppliance.ShowDialog();
            this.Close();
        }

        // Logout the admin
        private void linkLabel3_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            frmAdminLogin frmAdminLogin = new frmAdminLogin();
            frmAdminLogin.ShowDialog();
            this.Close();
        }

        // To open rent list
        private void linkLabel4_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            frmRentListAdminView adminView = new frmRentListAdminView();
            adminView.ShowDialog();
            this.Close();
        }
    }
}
