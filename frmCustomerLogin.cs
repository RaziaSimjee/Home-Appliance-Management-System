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
    public partial class frmCustomerLogin : Form
    {
        RentalSystemDataSetTableAdapters.CustomerTableAdapter usrCustomer = new RentalSystemDataSetTableAdapters.CustomerTableAdapter();
        private int countAttempt = 0;
        public static string cusID;

        public frmCustomerLogin()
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
        private bool AreAllControlFilled(GroupBox groupBox)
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

        // To go to the customer register form
        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            frmCustomerRegister frmCustomerRegister = new frmCustomerRegister();
            frmCustomerRegister.ShowDialog();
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
            ClearControls(CustomerLoginGroupBox);
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (!AreAllControlFilled(CustomerLoginGroupBox))
            {
                MessageBox.Show("Both username and password has to be provided", "Missing fields", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            else
            {
                try {
                    if (countAttempt == 3)
                    {
                        MessageBox.Show("Three attempted login \n You have reached your limit", "Invalid login", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        btnLogin.Enabled = false;
                    }
                    else
                    {
                        DataTable dt = new DataTable();
                        dt = usrCustomer.CustomerLogin(txtUsername.Text, txtPassword.Text);
                        if (dt.Rows.Count == 1)
                        {
                            // To get the login id of the current customer
                            cusID = dt.Rows[0]["CustomerID"].ToString();

                            // Login successful
                            this.Hide();
                            frmCustomerHomePage frmCustomerHome = new frmCustomerHomePage();
                            frmCustomerHome.ShowDialog();
                            this.Close();
                        }
                        else
                        {
                            // Login unsuccessful
                            if (countAttempt >= 2)
                            {
                                MessageBox.Show("Three attempted login \n You have reached your limit", "Invalid login", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                btnLogin.Enabled = false;
                            }
                            else
                            {
                                countAttempt += 1;
                                MessageBox.Show("Invalid Login Attempt: " + countAttempt, "Login Attempt");
                                ClearControls(CustomerLoginGroupBox);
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
