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
    public partial class frmInsertAppliance : Form
    {
        RentalSystemDataSetTableAdapters.AppliancesTableAdapter objAppliances = new RentalSystemDataSetTableAdapters.AppliancesTableAdapter();
        public frmInsertAppliance()
        {
            InitializeComponent();
            AutoID();
        }


        // To generate appliance ID automatically
        private void AutoID()
        {
            DataTable dt = new DataTable();
            dt = objAppliances.GetData();
            if (dt.Rows.Count == 0)
            {
                lblApplianceID.Text = "A_01";
            }
            else
            {
                int size = dt.Rows.Count - 1;
                string OldID = dt.Rows[size][0].ToString();
                int NewID = Convert.ToInt32(OldID.Substring(2, 2)) + 1;
                string formattedNewID = NewID.ToString("D2");
                lblApplianceID.Text = "A_" + formattedNewID;
            }
        }


        // To add and fillter data from the database into the combo box
        private void AddCombo()
        {
            DataTable dt = new DataTable();
            dt = objAppliances.GetData();

            DataView dv = new DataView(dt);
            dv.Sort = "Category ASC";
            DataTable distinctTable = dv.ToTable(true, "Category");

            cboApplianceCategory.DataSource = distinctTable;
            cboApplianceCategory.DisplayMember = "Category";
            cboApplianceCategory.SelectedIndex = -1;

        }

        // To add data and filter from the database into the combo box
        private void AddBrand()
        {
            DataTable dt = new DataTable();
            dt = objAppliances.GetData();

            // Filter out duplicate values from the data source
            DataView dv = new DataView(dt);
            dv.Sort = "Brand ASC";
            DataTable distinctTable = dv.ToTable(true, "Brand");

            cboApplianceBrand.DataSource = distinctTable;
            cboApplianceBrand.DisplayMember = "Brand";
            cboApplianceBrand.SelectedIndex = -1;

        }


        // To clear all the fields in the group box
        private void ClearFieldsInGroupBox(GroupBox groupBox)
        {
            for (int i = 0; i < groupBox.Controls.Count; i++)
            {
                Control control = groupBox.Controls[i];
                if (control is TextBox)
                {
                    ((TextBox)control).Text = string.Empty;
                }
                else if (control is ComboBox)
                {
                    ((ComboBox)control).Text = "";
                }
            }
        }

        // Checks if all the fields are filled
        private bool IsAllControlFilled(GroupBox groupBox)
        {
            for (int i = 0; i < groupBox.Controls.Count; i++)
            {
                Control control = groupBox.Controls[i];

                if (control is TextBox textBox &&
                    string.IsNullOrWhiteSpace(textBox.Text))
                {
                    return false;
                }
                else if (control is ComboBox combobox && string.IsNullOrWhiteSpace(combobox.Text))
                {
                    {
                        return false;
                    }
                }
           
            }

            return true;
        }
        // Checking if the monthly fee is in whole or decimal numbers
        private void txtMonthlyFees_Validating(object sender, CancelEventArgs e)
        {
            string input = txtMonthlyFees.Text.Trim();
            if (!string.IsNullOrEmpty(input))
            {
                Regex regex = new Regex("^[0-9]+([.][0-9]+)?$"); 
                if (!regex.IsMatch(input))
                {
                    e.Cancel = true;
                    MessageBox.Show("This field can only take whole or decimal numbers", "Invalid format", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        // Checking if the quantity is in whole or decimal numbers
        private void txtQuantity_Validating(object sender, CancelEventArgs e)
        {
            string input = txtQuantity.Text.Trim();
            if (!string.IsNullOrEmpty(input))
            {
                Regex regex = new Regex("^[0-9]+$");
                if (!regex.IsMatch(input))
                {
                    e.Cancel = true;
                    MessageBox.Show("This field can only take whole numbers", "Invalid format", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        // Checking if energy consumption is in whole or decimal numbers
        private void txtEnergyConsumption_Validating(object sender, CancelEventArgs e)
        {
            string input = txtEnergyConsumption.Text.Trim();
            if (!string.IsNullOrEmpty(input))
            {
                Regex regex = new Regex("^[0-9]+([.][0-9]+)?$");
                if (!regex.IsMatch(input))
                {
                    e.Cancel = true;
                    MessageBox.Show("This field can only take whole or decimal numbers", "Invalid format", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        // User can only put in color names and not digits
        private void txtColor_Validating(object sender, CancelEventArgs e)
        {
            string input = txtColor.Text.Trim();
            if (!string.IsNullOrEmpty(input))
            {
                Regex regex = new Regex("^[a-zA-Z\\s]+$");
                if (!regex.IsMatch(input))
                {
                    e.Cancel = true;
                    MessageBox.Show("You can only type color names", "Invalid format", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        // Clear all the fields
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFieldsInGroupBox(groupBox1);
        }

        // Goes back to the admin home page
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmAdminHomePage frmAdminHomePage = new frmAdminHomePage();
            frmAdminHomePage.ShowDialog();
            this.Close();
        }

        // Insert the appliance into the database
        private void btnInsert_Click(object sender, EventArgs e)
        {
            if (!IsAllControlFilled(groupBox1))
            {
                MessageBox.Show("You need to fill in all the fields", "Missing fields", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            else
            {
                try
                {
                    clsApplianceCatalog ApplianceData = new clsApplianceCatalog();
                    ApplianceData.ApplianceID = lblApplianceID.Text;
                    ApplianceData.ApplianceName = txtApplianceName.Text;
                    ApplianceData.Category = cboApplianceCategory.Text.ToUpper();
                    ApplianceData.Brand = cboApplianceBrand.Text.ToUpper();
                    ApplianceData.Model = txtModel.Text;
                    ApplianceData.Dimension = txtDimension.Text;
                    ApplianceData.Color = txtColor.Text;
                    ApplianceData.EnergyConsumption =Convert.ToDouble(txtEnergyConsumption.Text);
                    ApplianceData.MonthlyFees =Convert.ToDouble(txtMonthlyFees.Text);
                    ApplianceData.Quantity = Convert.ToInt32(txtQuantity.Text);
                    ApplianceData.Notes = txtNotes.Text;
                    ApplianceData.AdminID = frmAdminLogin.adminID;

                    objAppliances.Insert(ApplianceData.ApplianceID, ApplianceData.ApplianceName, ApplianceData.Category, ApplianceData.Brand, ApplianceData.Model, ApplianceData.Dimension, ApplianceData.Color, ApplianceData.EnergyConsumption, ApplianceData.MonthlyFees, ApplianceData.Quantity, ApplianceData.Notes , ApplianceData.AdminID);
                    MessageBox.Show("The appliance was successfully added", "Insertion successful ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearFieldsInGroupBox(groupBox1);
                    AddCombo();
                    AddBrand();
                    AutoID();

                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred, could not insert the appliance" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }


        }

        // To populate the combo box when the form loads
        private void frmInsertAppliance_Load(object sender, EventArgs e)
        {
            AddCombo();
            AddBrand();
        }
    }
}
