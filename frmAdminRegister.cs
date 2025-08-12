using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HomeApplianceRentalSystem
{
    public partial class frmAdminRegister : Form
    {
        RentalSystemDataSetTableAdapters.AdministratorTableAdapter AdministratorTableAdapter = new RentalSystemDataSetTableAdapters.AdministratorTableAdapter();
        DataTable dt = new DataTable();

        public frmAdminRegister()
        {
            InitializeComponent();
            AutoID();
        }

        // Increments the Administrator ID
        private void AutoID()
        {
            DataTable dt = new DataTable();
            dt = AdministratorTableAdapter.GetData();
            if (dt.Rows.Count == 0)
            {
                lblAdminID.Text = "Ad_1";
            }
            else
            {
                int size = dt.Rows.Count - 1;
                String OldID = dt.Rows[size][0].ToString();
                int NewID = Convert.ToInt32(OldID.Substring(3)) + 1;
                lblAdminID.Text = "Ad_" + NewID.ToString();
            }
        }


        // To check if username or email address already exits in the database
        private bool CheckingIfExits(string username, string email)
        {
            DataTable dt = new DataTable();
            dt = AdministratorTableAdapter.CheckData(username, email);

            if (dt.Rows.Count > 0)
            {
                return true;
            }

            return false;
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

            foreach (Control control in groupBox.Controls)
            {
                if (control is RadioButton radioButton && radioButton.Checked)
                {
                    return true;
                }
            }

            return false;
        }


        // Clears all the fields inside the groupBox
        private void ClearControls(GroupBox groupBox)
        {
            foreach (Control control in groupBox.Controls)
            {
                if (control is TextBox)
                {
                    ((TextBox)control).Clear();
                }
                else if (control is RadioButton)
                {
                    ((RadioButton)control).Checked = false;
                }
                else if (control is DateTimePicker)
                {
                    ((DateTimePicker)control).Value = DateTime.Now;
                }
            }
        }

        // To check if the user is underage
        private bool IsUserOver18(DateTimePicker dateTimePicker)
        {
            DateTime currentDate = DateTime.Now;
            DateTime userSelectedDate = dateTimePicker.Value;
            int age = currentDate.Year - userSelectedDate.Year;

            if (userSelectedDate > currentDate.AddYears(-age))
            {
                age--;
            }

            if (age >= 18)
            {
                return true;
            }
            else
            {
                return false;
            }
        }


        // To clear all the feilds
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearControls(AdministratorInfoGroupBox);
        }

        // To close the program
        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

    
        // To validate password
        private void txtPassword_Validating(object sender, CancelEventArgs e)
        {
            string input = txtPassword.Text.Trim();
            if (!string.IsNullOrEmpty(input))
            {
                Regex regex = new Regex("^(?=.*[a-z])(?=.*[A-Z])[a-zA-Z0-9]{8,16}$");
                if (!regex.IsMatch(input))
                {
                    e.Cancel = true;
                    MessageBox.Show("The password length should be between 8 to 16 characters and requires at least one lowercase and one uppercase letter.", "Invalid password", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        // To validate username
        private void txtUsername_Validating(object sender, CancelEventArgs e)
        {
            string input = txtUsername.Text.Trim(); 

            if (!string.IsNullOrEmpty(input))
            {
                Regex regex = new Regex("^[a-zA-Z0-9]*$"); 
                if (!regex.IsMatch(input))
                {
                    e.Cancel = true;
                    MessageBox.Show("The username should contain only letters and numbers.", "Invalid username", MessageBoxButtons.OK,MessageBoxIcon.Information);
                }
            }
        }

        // To validate confirm password
        private void txtConfirmPassword_Validating(object sender, CancelEventArgs e)
        {
            string input = txtConfirmPassword.Text;
            if (!string.IsNullOrEmpty(input))
            {
                if(txtPassword.Text != txtConfirmPassword.Text)
                {
                    e.Cancel = true;
                    MessageBox.Show("Password does not match", "Not matching", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        // To validate email
        private void txtEmailAddress_Validating(object sender, CancelEventArgs e)
        {
            string input = txtEmailAddress.Text;
            if (!string.IsNullOrEmpty(input))
            {
                Regex regex = new Regex(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$");
                if (!regex.IsMatch(input))
                {
                    e.Cancel = true;
                    MessageBox.Show("Enter valid email address", "Invalid email address", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            }

        // To validate phone number
        private void txtPhoneNumber_Validating(object sender, CancelEventArgs e)
        {
            string input = txtPhoneNumber.Text;
            if (!string.IsNullOrEmpty(input))
            {
                Regex regex = new Regex("^[0-9]*$");
                if (!regex.IsMatch(input))
                {
                    e.Cancel = true;
                    MessageBox.Show("Enter valid phone number","Invalid phone number", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if(!AreAllControlFilled(AdministratorInfoGroupBox)) // Checks if all the fields are filled
            {
                MessageBox.Show("Filled all the feilds", "Missing fields", MessageBoxButtons.OK, MessageBoxIcon.Information); 
            }

            else if (!IsUserOver18(dtpDateOfBirth)) // Checks if user is underage
            {

                MessageBox.Show("Must be over 18","Underage",MessageBoxButtons.OK,MessageBoxIcon.Information);
            }

            else if(CheckingIfExits(txtUsername.Text , txtEmailAddress.Text))
            {
                MessageBox.Show("Username or email address exit already. \n Try again", "Could not register", MessageBoxButtons.OK,MessageBoxIcon.Information);
            }

            else
            {
                try
                {
                    // To find out which radio button was selected by the user
                    string selectedGender = "";
                    if (rdbMale.Checked)
                    {
                        selectedGender = "Male";
                    }
                    else { 
                        selectedGender = "Female";
                    }

                    clsAdminRegister AdminData = new clsAdminRegister();
                    AdminData.AdminID = lblAdminID.Text;
                    AdminData.AdminName = txtAdminName.Text;
                    AdminData.UserName = txtUsername.Text;
                    AdminData.Password = txtPassword.Text;
                    AdminData.EmailAddress = txtEmailAddress.Text;
                    AdminData.PhoneNumber = txtPhoneNumber.Text;
                    AdminData.DateOfBirth = dtpDateOfBirth.Value;
                    AdminData.Gender = selectedGender;
                    AdminData.Address = txtAddress.Text;

                    // Inserts administrator data into the database
                    AdministratorTableAdapter.Insert(AdminData.AdminID,AdminData.AdminName, AdminData.UserName, AdminData.Password,AdminData.EmailAddress, AdminData.PhoneNumber, AdminData.DateOfBirth,AdminData.Gender, AdminData.Address);
                    MessageBox.Show("Registration Successful", "Success",MessageBoxButtons.OK,MessageBoxIcon.Information);
                    ClearControls(AdministratorInfoGroupBox);
                    AutoID();

                    // Opens admin login form
                    this.Hide();
                    frmAdminLogin frmAdminHomePage = new frmAdminLogin();
                    frmAdminHomePage.ShowDialog();
                    this.Close();

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Could not register" +ex.Message, "Registration Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

        }

        // To go to the admin login form
        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            frmAdminLogin frmAdminHomePage = new frmAdminLogin();
            frmAdminHomePage.ShowDialog();
            this.Close();
        }
    }
    }

