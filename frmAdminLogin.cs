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
    public partial class frmAdminLogin : Form
    {

        RentalSystemDataSetTableAdapters.AdministratorTableAdapter usrAdmin = new RentalSystemDataSetTableAdapters.AdministratorTableAdapter();
        private int countAttempt = 0;
        public static string adminID;

        public frmAdminLogin()
        {
            InitializeComponent();
        }

        // To clear all the textbox
        private void ClearControls(GroupBox groupBox)
        {
            foreach (Control control in groupBox.Controls)
            {
                if (control is TextBox)
                {
                    ((TextBox)control).Clear();
                }
            }
        }

        // To check if all the values are filled
        private bool IsAllControlFilled(GroupBox groupBox)
        {
            foreach (Control control in groupBox.Controls)
            {
                if (control is TextBox textBox &&
                 string.IsNullOrWhiteSpace(textBox.Text))
                {
                    return false;
                }
            }
            return true;
        }

        // To go to the admin register form
        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            frmAdminRegister frmAdminRegister = new frmAdminRegister();
            frmAdminRegister.ShowDialog();
            this.Close();
        }

        // Closes the application
        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        // Clears the textbox
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearControls(AdminLoginGroupBox);
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (!IsAllControlFilled(AdminLoginGroupBox))
            {
                MessageBox.Show("Both username and password has to be provided","Missing fields",MessageBoxButtons.OK,MessageBoxIcon.Information);
            }

            else
            {
                try {
                    if (countAttempt == 3)
                    {
                        MessageBox.Show("Three attempted login \n You have reached your limit","Invalid login",MessageBoxButtons.OK,MessageBoxIcon.Error);
                        btnLogin.Enabled = false;
                    }
                    else
                    {
                        DataTable dt = new DataTable();
                        // To find out which admin is login
                        dt = usrAdmin.AdminLogin(txtUsername.Text, txtPassword.Text);
                        if (dt.Rows.Count == 1)
                        {
                            adminID = dt.Rows[0]["AdminID"].ToString();
                            // When the login is successful
                            this.Hide();
                            frmAdminHomePage frmAdminHome = new frmAdminHomePage();
                            frmAdminHome.ShowDialog();
                            this.Close();
                        }
                        // When the login is unsuccessful
                        else
                        {
                            if (countAttempt >= 2)
                            {
                                MessageBox.Show("Three attempted login \n You have reached your limit", "Invalid login", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                btnLogin.Enabled = false;
                            }
                            else
                            {
                                countAttempt += 1;
                                MessageBox.Show("Invalid Login Attempt: " + countAttempt, "Login Attempt");
                                ClearControls(AdminLoginGroupBox);
                            }
                        }
                    }

                }catch(Exception ex)
                {
                    MessageBox.Show("Could not login" + ex.Message, "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                }
        }
    }
}
