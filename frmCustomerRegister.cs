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
    public partial class frmCustomerRegister : Form
    {
        RentalSystemDataSetTableAdapters.CustomerTableAdapter CustomerTableAdapter = new RentalSystemDataSetTableAdapters.CustomerTableAdapter();
        DataTable dt = new DataTable();
        public frmCustomerRegister()
        {
            InitializeComponent();
            AutoID();
        }

        // Increments the Customer ID
         private void AutoID()
        {
            DataTable dt = new DataTable();
            dt = CustomerTableAdapter.GetData();
            if (dt.Rows.Count == 0)
            {
                lblCustomerID.Text = "Cu_1";
            }
            else
            {
                int size = dt.Rows.Count - 1;
                String OldID = dt.Rows[size][0].ToString();
                int NewID = Convert.ToInt32(OldID.Substring(3)) + 1;
                lblCustomerID.Text = "Cu_" + NewID.ToString();
            }
        }


        // To check if username or email address already exits in the database
        private bool CheckingIfExits(string username, string email)
        {
            DataTable dt = new DataTable();
            dt = CustomerTableAdapter.CheckData(username, email);

            if (dt.Rows.Count > 0)
            {
                return true;
            }

            return false;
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

        // To check if user is underage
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

        //to clear all the controls
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearControls(CustomerInformationGroupBox);
        }


        // Closes the application
        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }

        // To validate passowrd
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
                    MessageBox.Show("The username should contain only letters and numbers.", "Invalid username", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        // To validate confirm password
        private void txtConfirmPassword_Validating(object sender, CancelEventArgs e)
        {
            string input = txtConfirmPassword.Text;
            if (!string.IsNullOrEmpty(input))
            {
                if (txtPassword.Text != txtConfirmPassword.Text)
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
                    MessageBox.Show("Enter valid phone number", "Invalid phone number", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (!IsAllControlFilled(CustomerInformationGroupBox)) // Checks if all the fields are filled
            {
                MessageBox.Show("Fill all the feilds", "Missing fields", MessageBoxButtons.OK, MessageBoxIcon.Information); 
            }

            else if (!IsUserOver18(dtpDateOfBirth)) // Checks if user is underage
            {

                MessageBox.Show("Must be over 18", "Underage", MessageBoxButtons.OK, MessageBoxIcon.Information); 
            }

            else if(CheckingIfExits(txtUsername.Text,txtEmailAddress.Text)) // Checks if the username or email address already exists
            {
                MessageBox.Show("Username or email address exit already. \n Try again", "Could not register", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                    else
                    {
                        selectedGender = "Female";
                    }

                    clsCustomerRegister CustomerData = new clsCustomerRegister();
                    CustomerData.CustomerID = lblCustomerID.Text;
                    CustomerData.CustomerName = txtCustomerName.Text;
                    CustomerData.UserName = txtUsername.Text;
                    CustomerData.Password = txtPassword.Text;
                    CustomerData.EmailAddress = txtEmailAddress.Text;
                    CustomerData.PhoneNumber = txtPhoneNumber.Text;
                    CustomerData.DateOfBirth = dtpDateOfBirth.Value;
                    CustomerData.Gender = selectedGender;
                    CustomerData.Address = txtAddress.Text;

                    // Inserts customer data into the database
                    CustomerTableAdapter.Insert(CustomerData.CustomerID, CustomerData.CustomerName, CustomerData.UserName, CustomerData.Password, CustomerData.EmailAddress, CustomerData.PhoneNumber, CustomerData.DateOfBirth, CustomerData.Gender, CustomerData.Address);
                    MessageBox.Show("Registration Successful", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearControls(CustomerInformationGroupBox);
                    AutoID();

                    // Opens customer login form
                    this.Hide();
                    frmCustomerLogin frmCustomerLogin = new frmCustomerLogin();
                    frmCustomerLogin.ShowDialog();
                    this.Close();

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Could not register" + ex.Message, "Registration Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

        }

        // Opens customer login form
        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            frmCustomerLogin frmCustomerLogin = new frmCustomerLogin();
            frmCustomerLogin.ShowDialog();
            this.Close();
        }

      
    }
}
