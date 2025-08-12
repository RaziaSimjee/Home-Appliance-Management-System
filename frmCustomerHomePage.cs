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
    public partial class frmCustomerHomePage : Form

    {
        frmShoppingCart shoppingCart = new frmShoppingCart();
        public frmCustomerHomePage()
        {
            InitializeComponent();
        }

        // Shows customer a list of appliances
        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            frmCustomerView frmViewAppliance = new frmCustomerView();
            frmViewAppliance.ShowDialog();
            this.Close();

           
        }

        // Logout the customer
        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            frmCustomerView.selectedRows.Clear();
            frmCustomerLogin frmCustomerLogin = new frmCustomerLogin();
            frmCustomerLogin.ShowDialog();
            this.Close();
        }

        // To open a shopping cart with the selected appliances of the user
        private void linkLabel3_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (frmCustomerView.selectedRows.Count > 0)
            {
                foreach (DataGridViewRow row in frmCustomerView.selectedRows)
                {
                    bool alreadyAdded = false;

                    // Check if the item is already in the shopping cart
                    foreach (DataGridViewRow cartRow in shoppingCart.DataGridView2.Rows)
                    {
                        if (cartRow.Cells[0] != null && row.Cells[0] != null && cartRow.Cells[0].Value != null && row.Cells[0].Value != null)
                        {
                            if (cartRow.Cells[0].Value.ToString() == row.Cells[0].Value.ToString())
                            {
                                alreadyAdded = true;
                                break;
                            }
                        }
                    }

                    // If the item isn't already in the cart, add it
                    if (!alreadyAdded & row.Cells[0].Value != null)
                    {
                        if (shoppingCart.DataGridView2.Columns.Count == 0)
                        {
                            // Add columns if they haven't been added yet
                            foreach (DataGridViewCell cell in row.Cells)
                            {
                                shoppingCart.DataGridView2.Columns.Add(cell.OwningColumn.Name, cell.OwningColumn.HeaderText);
                            }
                             shoppingCart.DataGridView2.Columns[shoppingCart.DataGridView2.Columns.Count - 1].Visible = false;
                             shoppingCart.DataGridView2.Columns[0].Visible = false;
                        }

                        DataGridViewRow newRow = new DataGridViewRow();
                        newRow.CreateCells(shoppingCart.DataGridView2, row.Cells.Cast<DataGridViewCell>().Select(c => c.Value).ToArray());
                        shoppingCart.DataGridView2.Rows.Add(newRow);
                    }
                }
            }
            this.Hide();
            shoppingCart.ShowDialog();
           this.Close();

        }

        // To open rent list
        private void linkLabel4_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            frmCustomerRentList customerRent = new frmCustomerRentList();
            customerRent.ShowDialog();
            this.Close();
        }
    }
    }

