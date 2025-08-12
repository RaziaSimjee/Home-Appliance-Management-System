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
    public partial class frmShoppingCart : Form
    {
        RentalSystemDataSetTableAdapters.AppliancesTableAdapter objAppliances = new RentalSystemDataSetTableAdapters.AppliancesTableAdapter();
        RentalSystemDataSetTableAdapters.RentListTableAdapter objRentList = new RentalSystemDataSetTableAdapters.RentListTableAdapter();
        clsApplianceCatalog ApplianceData = new clsApplianceCatalog();
        clsRentList RentListData = new clsRentList();

        int applianceQuantity;
        double totalPrice , totalBill;
        int updateQuantity;
        string applianceID , applianceName;
       

        public frmShoppingCart()
        {
            InitializeComponent();
            AutoID();
        }

        // To load the bill datagridview column
        private void frmShoppingCart_Load(object sender, EventArgs e)
        {
            //bill column
            dataGridView1.Columns.Add("ApplianceName", "ApplianceName");
            dataGridView1.Columns.Add("RentStartDate", "Starting Date");
            dataGridView1.Columns.Add("TotalMonths", "TotalMonths");
            dataGridView1.Columns.Add("RentEndDate", "End Date");
            dataGridView1.Columns.Add("Price", "Price");
            dataGridView1.Columns.Add("Quantity", "Quantity");
            dataGridView1.Columns.Add("TotalPrice", "Total Price");
        }

        // To generate autoid
        private void AutoID()
        {
            DataTable dt = new DataTable();
            dt = objRentList.GetData();
            if (dt.Rows.Count == 0)
            {
                lblRentID.Text = "R_01";
            }
            else
            {
                int size = dt.Rows.Count - 1;
                string OldID = dt.Rows[size][0].ToString();
                int NewID = Convert.ToInt32(OldID.Substring(2, 2)) + 1;
                string formattedNewID = NewID.ToString("D2");
                lblRentID.Text = "R_" + formattedNewID;
            }
        }


        // To check if the user has filled all the fields
        private bool AreAllControlFilled(Control control)
        {
            foreach (Control c in control.Controls)
            {
                if (c is TextBox)
                {
                    if (string.IsNullOrEmpty(((TextBox)c).Text.Trim()))
                    {
                        return false;
                    }
                }
                else if (c.Controls.Count > 0)
                {
                    if (!AreAllControlFilled(c))
                    {
                        return false;
                    }
                }
            }
            return true;
        }

        // To clear the fields
        private void Clear()
        {
            for (int i = 0; i < Controls.Count; i++)
            {
                Control control = Controls[i];
                if (control is TextBox)
                {
                    ((TextBox)control).Clear();
                }

                else if (control is DateTimePicker)
                {
                    ((DateTimePicker)control).Value = DateTime.Now;
                }

                else
                {
                    lblPrice.Text = "";
                    lblApplianceName.Text = "";
                    lblTotalPrice.Text = "";
                }
            }
        }

        public DataGridView DataGridView2
        {
            get { return dataGridView2; }
        }

        // To go back to the customer homepage
        private void btnBack_Click(object sender, EventArgs e)
        {
            frmCustomerHomePage cusHome = new frmCustomerHomePage();
            this.Hide();
            cusHome.ShowDialog();
            this.Close();
        }

        // To enable all the controls
        private void EnableAllControls(Control control)
        {
            for (int i = 0; i < control.Controls.Count; i++)
            {
                Control c = control.Controls[i];

                if (c is TextBox)
                {
                    ((TextBox)c).Enabled = true;
                }
                else if (c is Button)
                {
                    ((Button)c).Enabled = true;
                }
                else if (c.Controls.Count > 0)
                {
                    EnableAllControls(c); // Recursively enable controls inside containers
                }
            }
        }




        // When the user clicks on the row
        private void dataGridView2_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            EnableAllControls(this);
            RentStartDate.Enabled = true;
            int selectIndex = dataGridView2.CurrentCell.RowIndex;
            lblApplianceName.Text = dataGridView2.Rows[selectIndex].Cells["ApplianceName"].Value.ToString();
            lblPrice.Text = dataGridView2.Rows[selectIndex].Cells["MonthlyFees"].Value.ToString();
            applianceQuantity = Convert.ToInt32(dataGridView2.Rows[selectIndex].Cells["Quantity"].Value.ToString());
            applianceID = dataGridView2.Rows[selectIndex].Cells["ApplianceID"].Value.ToString();
            applianceName = dataGridView2.Rows[selectIndex].Cells["ApplianceName"].Value.ToString();

        }

        // To validate quantity
        private void txtTotalQuantity_Validating(object sender, CancelEventArgs e)
        {
            string input = txtTotalQuantity.Text.Trim();

            if (!string.IsNullOrEmpty(input))
            {
                Regex regex = new Regex("^(?!0)\\d+$");
                if (!regex.IsMatch(input))
                {
                    e.Cancel = true;
                    MessageBox.Show("Quantity can only be positive number and should not start with a zero", "Invalid input", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtTotalQuantity.Focus();
                }

                else if (!string.IsNullOrEmpty(input) && Convert.ToInt32(txtTotalQuantity.Text) > applianceQuantity)
                {
                    MessageBox.Show("We only have " + applianceQuantity + " in stock", "Not enough stock", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    e.Cancel = true;
                    txtTotalQuantity.Focus();
                }
            }
        }

        // To validate time
        private void RentStartDate_Validating(object sender, CancelEventArgs e)
        {
            if (RentStartDate.Value < DateTime.Today)
            {
                e.Cancel = true;
                MessageBox.Show("Choose an appropriate rent start date", "Invalid date", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RentStartDate.Focus();
            }
            else if (RentStartDate.Value > DateTime.Today.AddMonths(6))
            {
                e.Cancel = true;
                MessageBox.Show("Rent should start within the first six months", "Invalid date", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RentStartDate.Focus();
            }

        }

        // To validate months
        private void txtTotalMonths_Validating(object sender, CancelEventArgs e)
        {
            string input = txtTotalMonths.Text.Trim();

            if (!string.IsNullOrEmpty(input))
            {
                Regex regex = new Regex("^(?!0)\\d+$");
                if (!regex.IsMatch(input))
                {
                    e.Cancel = true;
                    MessageBox.Show("The input can only be positive number and should not start with a zero", "Invalid input", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtTotalMonths.Focus();
                }

                else
                {
                    int months = int.Parse(input);
                    if (months > 12)
                    {
                        e.Cancel = true;
                        MessageBox.Show("The appliance can't be rented for more than 12 months (1 year).", "Invalid input", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        txtTotalMonths.Focus();
                    }
                }
            }
        }

        // To add , update 
        private void btnAddToRent_Click(object sender, EventArgs e)
        {

            // To display rent end date
            DateTime rentStartDate = RentStartDate.Value;
            int totalMonths;

            if (int.TryParse(txtTotalMonths.Text.Trim(), out totalMonths) && totalMonths > 0)
            {
                // If totalMonths is entered and greater than zero, calculate rent end date using the entered total months
                DateTime rentEndDate = rentStartDate.AddMonths(totalMonths);
                RentEndDate.Value = rentEndDate;
            }
            else
            {
                // If totalMonths is not entered or invalid, add 1 month to the rent start date to calculate rent end date
                DateTime rentEndDate = rentStartDate.AddMonths(1);
                RentEndDate.Value = rentEndDate;
            }

            // To display totalprice
            double price = double.Parse(lblPrice.Text);
            int quantity = !string.IsNullOrEmpty(txtTotalQuantity.Text) ?int.Parse(txtTotalQuantity.Text) : 1;
            int rentMonth =!string.IsNullOrEmpty(txtTotalMonths.Text) ?int.Parse(txtTotalMonths.Text) : 1;
            totalPrice = (price * quantity )* rentMonth;
            lblTotalPrice.Text = totalPrice.ToString("c");

            updateQuantity = applianceQuantity - quantity;

            if (!AreAllControlFilled(this))
            {
                MessageBox.Show("Enter all the fields", "Missing fields", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }else
            {
                try
                {
                    // To update quantity
                    ApplianceData.Quantity = updateQuantity;
                    ApplianceData.ApplianceID = applianceID;
                    objAppliances.ToUpdateQuantity(ApplianceData.Quantity, ApplianceData.ApplianceID);
                    //MessageBox.Show("Quantity updated", "Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    int selectIndex = dataGridView2.CurrentCell.RowIndex;
                    dataGridView2.Rows[selectIndex].Cells["Quantity"].Value = updateQuantity;
                    applianceQuantity = updateQuantity;

                    foreach (DataGridViewRow row in frmCustomerView.selectedRows)
                    {
                        // Find the corresponding row in the list and update its Quantity value
                        foreach (DataGridViewRow selectedRow in frmCustomerView.selectedRows)
                        {
                            if (selectedRow.Cells["ApplianceID"].Value.ToString() == row.Cells["ApplianceID"].Value.ToString())
                            {
                                selectedRow.Cells["Quantity"].Value = applianceQuantity; ;
                                break;
                            }
                        }


                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("There was an error updating the quantity in the database" + ex.Message, "Quantity Error");
                }

                try
                {
                    // To insert
                    RentListData.RentID = lblRentID.Text;
                    RentListData.CustomerID = frmCustomerLogin.cusID;
                    RentListData.ApplianceID = applianceID;
                    RentListData.ApplianceName = applianceName;
                    RentListData.RentStartDate = RentStartDate.Value;
                    RentListData.TotalMonths = Convert.ToInt32(txtTotalMonths.Text);
                    RentListData.RentEndDate = RentEndDate.Value;
                    RentListData.Price = Convert.ToDouble(lblPrice.Text);
                    RentListData.Quantity = Convert.ToInt32(txtTotalQuantity.Text);
                    RentListData.TotalPrice = totalPrice;

                    objRentList.Insert(RentListData.RentID, RentListData.CustomerID, RentListData.ApplianceID, RentListData.ApplianceName, RentListData.RentStartDate, RentListData.TotalMonths, RentListData.RentEndDate, RentListData.Price, RentListData.Quantity, RentListData.TotalPrice);
                    //MessageBox.Show("Rent is added", "Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Clear();
                    AutoID();

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error occured for rent " + ex.Message, "Insert Error");
                }

                try
                {
                    // To add data in the bill
                    dataGridView1.Rows.Add(RentListData.ApplianceName, RentListData.RentStartDate, RentListData.TotalMonths, RentListData.RentEndDate, RentListData.Price, RentListData.Quantity, RentListData.TotalPrice);
                    totalBill += RentListData.TotalPrice;
                    lblBill.Text = totalBill.ToString("c");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error occured for bill " + ex.Message, "Bill Error");
                }
            }

        }

        }

        

    }

