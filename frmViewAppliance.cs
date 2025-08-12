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
    public partial class frmViewAppliance : Form
    {
        RentalSystemDataSetTableAdapters.AppliancesTableAdapter objAppliances = new RentalSystemDataSetTableAdapters.AppliancesTableAdapter();
        public frmViewAppliance()
        {
            InitializeComponent();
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
                    MessageBox.Show("You can only type color names.", "Invalid format", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                    MessageBox.Show("This field can only take whole or decimal numbers.", "Invalid format", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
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
                    MessageBox.Show("This field can only take whole or decimal numbers.", "Invalid format", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                    MessageBox.Show("This field can only take whole numbers.", "Invalid format", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        // Goes back to admin home page
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmAdminHomePage frmAdminHomePage = new frmAdminHomePage();
            frmAdminHomePage.ShowDialog();
            this.Close();
        }

        // Clears the field
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFieldsInGroupBox(groupBox1);
        }

        // To populate the comoboxes
        private void frmViewAppliance_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = objAppliances.GetData();
            AddBrand();
            AddCombo();
        }

        // To delete the appliance
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please choose an appliance first.", "No appliance selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                DialogResult result = MessageBox.Show("Are you sure you want to delete the appliance?", "Warning", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
                if (result == DialogResult.OK)
                {
                    try
                    {

                        objAppliances.DeleteQuery(dataGridView1.CurrentRow.Cells[0].Value.ToString());
                        MessageBox.Show("The appliance was deleted.", "Appliance removed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        dataGridView1.DataSource = objAppliances.GetData();

                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("An error occurred, Coluld not delete the appliance." + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        // To make the text appear
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int selectIndex = dataGridView1.CurrentCell.RowIndex;
            lblApplianceID.Text = dataGridView1.Rows[selectIndex].Cells["ApplianceID"].Value.ToString();
            txtApplianceName.Text = dataGridView1.Rows[selectIndex].Cells["ApplianceName"].Value.ToString();
            cboApplianceCategory.Text = dataGridView1.Rows[selectIndex].Cells["Category"].Value.ToString();
            cboApplianceBrand.Text = dataGridView1.Rows[selectIndex].Cells["Brand"].Value.ToString();
            txtModel.Text = dataGridView1.Rows[selectIndex].Cells["Model"].Value.ToString();
            txtDimension.Text = dataGridView1.Rows[selectIndex].Cells["Dimension"].Value.ToString();
            txtColor.Text = dataGridView1.Rows[selectIndex].Cells["Color"].Value.ToString();
            txtEnergyConsumption.Text = dataGridView1.Rows[selectIndex].Cells["EnergyConsumption"].Value.ToString();
            txtMonthlyFees.Text = dataGridView1.Rows[selectIndex].Cells["MonthlyFees"].Value.ToString();
            txtQuantity.Text = dataGridView1.Rows[selectIndex].Cells["Quantity"].Value.ToString();
            txtNotes.Text = dataGridView1.Rows[selectIndex].Cells["Notes"].Value.ToString();

            btnDelete.Enabled = true;
        }

        // To update the appliance
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                clsApplianceCatalog ApplianceData = new clsApplianceCatalog();
               
                ApplianceData.ApplianceName = txtApplianceName.Text;
                ApplianceData.Category = cboApplianceCategory.Text;
                ApplianceData.Brand = cboApplianceBrand.Text.ToUpper();
                ApplianceData.Model = txtModel.Text.ToUpper();
                ApplianceData.Dimension = txtDimension.Text;
                ApplianceData.Color = txtColor.Text;
                ApplianceData.EnergyConsumption = Convert.ToDouble(txtEnergyConsumption.Text);
                ApplianceData.MonthlyFees = Convert.ToDouble(txtMonthlyFees.Text);
                ApplianceData.Quantity =Convert.ToInt32((txtQuantity.Text));
                ApplianceData.Notes = txtNotes.Text;
                ApplianceData.AdminID = frmAdminLogin.adminID;
                ApplianceData.ApplianceID = lblApplianceID.Text;

                objAppliances.ToUpdateAppliance( ApplianceData.ApplianceName, ApplianceData.Category, ApplianceData.Brand, ApplianceData.Model, ApplianceData.Dimension, ApplianceData.Color, ApplianceData.EnergyConsumption, ApplianceData.MonthlyFees, ApplianceData.Quantity, ApplianceData.Notes, ApplianceData.AdminID,ApplianceData.ApplianceID);
                MessageBox.Show("The appliance was successfully updated.", "Update compelete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                dataGridView1.DataSource = objAppliances.GetData();

            }
            catch(Exception ex)
            {
                MessageBox.Show("An error occurred, the appliance could not be updated." + ex.Message, "Update Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
