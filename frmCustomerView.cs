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
    public partial class frmCustomerView : Form
    {
        RentalSystemDataSetTableAdapters.AppliancesTableAdapter objAppliances = new RentalSystemDataSetTableAdapters.AppliancesTableAdapter();

        // To store the selected row
        public static List<DataGridViewRow> selectedRows = new List<DataGridViewRow>();

         //to filter based on combo selected value
        private void ToFilter()
        {
            string sortTextBrand = cboBrand.Text;
            string sortTextCategory = cboCategory.Text;
            string toFilter = "";

            if (sortTextCategory == "Appliances Category" && sortTextBrand == "Appliances Brand")
            {

                toFilter = "";
            }
            else if (sortTextCategory == "Appliances Category" && sortTextBrand != "Appliances Brand")
            {
                toFilter = $"Brand = '{sortTextBrand}'";
            }
            else if (sortTextCategory != "Appliances Category" && sortTextBrand == "Appliances Brand")
            {
                // filter by category only
                toFilter = $"Category = '{sortTextCategory}'";
            }

            else
            {
                // filter by both brand and category
                toFilter = $"Brand = '{sortTextBrand}' AND Category = '{sortTextCategory}'";
            }

           (datagridview.DataSource as DataTable).DefaultView.RowFilter = toFilter;


        }

    
        public frmCustomerView()
        {
            InitializeComponent();
        }

        // To load data 
        private void frmCustomerView_Load(object sender, EventArgs e)
        {
            datagridview.DataSource = objAppliances.GetData();
            datagridview.Columns[0].Visible = false;

            datagridview.Columns[datagridview.Columns.Count - 1].Visible = false;

            AddValueCategory();
            AddValueBrand();

        }

        // To add and filter data in the combobox
        private void AddValueCategory()
        {
            DataTable dt = new DataTable();
            dt = objAppliances.GetData();

            DataView dv = new DataView(dt);
            dv.Sort = "Category ASC";
            DataTable distinctTable = dv.ToTable(true, "Category");

            List<string> categoryList = distinctTable.AsEnumerable().Select(row => row.Field<string>("Category")).ToList();
            categoryList.Insert(0, "Appliances Category");

            cboCategory.DataSource = categoryList;
            cboCategory.SelectedIndex = 0;

        }

        // To add data into the combobox
        private void AddValueBrand()
        {
            DataTable dt = new DataTable();
            dt = objAppliances.GetData();

            // Filter out duplicate values from the data source
            DataView dv = new DataView(dt);
            dv.Sort = "Brand ASC";
            DataTable distinctTable = dv.ToTable(true, "Brand");

            List<string> brandList = distinctTable.AsEnumerable().Select(row => row.Field<string>("Brand")).ToList();
            brandList.Insert(0, "Appliances Brand");

            cboBrand.DataSource = brandList;
            cboBrand.SelectedIndex = 0;

        }

        // To let the user sort based on the category
        private void cboCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            ToFilter();

        }

        // To let the user sort based on the brand
        private void cboBrand_SelectedIndexChanged(object sender, EventArgs e)
        {
              ToFilter();

        }


        // Goes back to the customer homepage
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmCustomerHomePage frmCustomerHomePage = new frmCustomerHomePage();
            frmCustomerHomePage.ShowDialog();
            this.Close();
        }

        // The appliance gets added to the shopping cart when the user clicks on the button 
        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            if (datagridview.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an appliance to add to the shopping cart", "No appliance was selected", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DataGridViewRow selectedRow = datagridview.SelectedRows[0];
            if (!selectedRows.Contains(selectedRow))
            {
                selectedRows.Add(selectedRow);
                MessageBox.Show("The appliance is added to the shopping cart.", "Appliance added", MessageBoxButtons.OK, MessageBoxIcon.Information);
            } else
            {
                MessageBox.Show("The appliance is alredy added to the shopping cart.", "Appliance added", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }



        }

        //to show all appliances
        private void btnShow_Click(object sender, EventArgs e)
        {
            datagridview.DataSource = objAppliances.GetData();
        }
    }
}

