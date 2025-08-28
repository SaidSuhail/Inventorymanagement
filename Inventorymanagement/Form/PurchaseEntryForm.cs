using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Inventorymanagement.Repository;
using Inventorymanagement.Model;

namespace Inventorymanagement.Form
{
    public partial class PurchaseEntryForm : System.Windows.Forms.Form
    {
        private PurchaseRepository purchaseRepo = new PurchaseRepository();

        public PurchaseEntryForm()
        {
            InitializeComponent();
        }

        private void PurchaseEntryForm_Load(object sender, EventArgs e)
        {
            LoadItems();
            LoadPurchases();
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            txtPurchasePrice.ReadOnly = true;
        }
      

        private void cmbItem_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbItem.SelectedIndex != -1)
            {
                var selectedItem = cmbItem.SelectedItem as ItemModel;

                if (selectedItem != null)
                {
                    // Show COST (purchase price) in the textbox
                    txtPurchasePrice.Text = selectedItem.Cost.ToString("0.00");
                }
            }
            else
            {
                txtPurchasePrice.Clear();
            }
        }

        //private void cmbItem_SelectedIndexChanged(object sender, EventArgs e) { }

        private void txtQuantity_TextChanged(object sender, EventArgs e) { }

        private void txtPurchasePrice_TextChanged(object sender, EventArgs e) { }

        private void dtpPurchaseDate_ValueChanged(object sender, EventArgs e) { }

        private void txtSupplier_TextChanged(object sender, EventArgs e) { }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (cmbItem.SelectedIndex == -1)
            {
                MessageBox.Show("Please select an item.");
                return;
            }

            if (!int.TryParse(txtQuantity.Text, out int quantity) || quantity <= 0)
            {
                MessageBox.Show("Enter a valid quantity.");
                return;
            }

            if (!decimal.TryParse(txtPurchasePrice.Text, out decimal price) || price <= 0)
            {
                MessageBox.Show("Enter a valid purchase price.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSupplier.Text))
            {
                MessageBox.Show("Enter supplier name.");
                return;
            }
            var itemRepo = new ItemRepository();
            decimal Price = itemRepo.GetItemPrice(Convert.ToInt32(cmbItem.SelectedValue));
            // or selectedItem.Price
            var purchase = new Purchase
            {
                ItemId = Convert.ToInt32(cmbItem.SelectedValue),
                Quantity = quantity,
                PurchasePrice = price,
                Supplier = txtSupplier.Text,
                PurchaseDate = dtpPurchaseDate.Value
            };

           
            try
            {
                //var itemRepo = new ItemRepository();

                // Check available stock
                int availableQty = itemRepo.GetItemQuantity(purchase.ItemId);
                if (quantity > availableQty)
                {
                    MessageBox.Show($"Insufficient stock. Available quantity: {availableQty}");
                    return;
                }

                // Save purchase
                purchaseRepo.AddPurchase(purchase);

                // Reduce stock
                itemRepo.ReduceQuantity(purchase.ItemId, quantity);

                MessageBox.Show("Purchase saved successfully.");
                ClearForm();
                LoadPurchases();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving purchase: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Select a purchase to delete.");
                return;
            }

            int purchaseId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["PurchaseId"].Value);

            try
            {
                purchaseRepo.DeletePurchase(purchaseId);
                MessageBox.Show("Purchase deleted successfully.");
                LoadPurchases();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting purchase: " + ex.Message);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                
                dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                cmbItem.Text = row.Cells["ItemName"].Value.ToString();
                txtQuantity.Text = row.Cells["Quantity"].Value.ToString();
                txtPurchasePrice.Text = row.Cells["PurchasePrice"].Value.ToString();
                txtSupplier.Text = row.Cells["Supplier"].Value.ToString();
                dtpPurchaseDate.Value = Convert.ToDateTime(row.Cells["PurchaseDate"].Value);
            }
        }

       
        private void LoadItems()
        {
            try
            {
                var itemRepo = new ItemRepository();
                var response = itemRepo.GetAllItems(); // ApiResponse<List<ItemModel>>

                if (response.Success && response.Data != null)
                {
                    cmbItem.DataSource = response.Data;
                    cmbItem.DisplayMember = "Name";
                    cmbItem.ValueMember = "ItemId";
                    cmbItem.SelectedIndex = -1;
                }
                else
                {
                    MessageBox.Show(response.Message ?? "Failed to load items");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading items: " + ex.Message);
            }
        }


       
        private void LoadPurchases()
        {
            try
            {
                var response = purchaseRepo.GetAllPurchases();
                if (response.Success && response.Data != null)
                {
                    // Project into a new list with sequential numbering
                    var purchases = response.Data
                        .Select((p, index) => new
                        {
                            SNo = index + 1,   // Serial Number
                            p.PurchaseId,
                            p.ItemName,
                            p.Quantity,
                            p.PurchasePrice,
                            TotalPrice = p.Quantity * p.PurchasePrice, // extra total price column
                            p.Supplier,
                            p.PurchaseDate
                        })
                        .ToList();

                    dataGridView1.DataSource = null;
                    dataGridView1.DataSource = purchases;

                    // Hide actual DB key if you don’t want to show it
                    if (dataGridView1.Columns.Contains("PurchaseId"))
                        dataGridView1.Columns["PurchaseId"].Visible = false;

                    // Rename headers
                    if (dataGridView1.Columns.Contains("SNo"))
                        dataGridView1.Columns["SNo"].HeaderText = "ID";

                    if (dataGridView1.Columns.Contains("PurchasePrice"))
                        dataGridView1.Columns["PurchasePrice"].HeaderText = "Unit Price";

                    if (dataGridView1.Columns.Contains("TotalPrice"))
                        dataGridView1.Columns["TotalPrice"].HeaderText = "Total";
                }
                else
                {
                    MessageBox.Show(response.Message ?? "Failed to load purchases");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading purchases: " + ex.Message);
            }
        }


        private void ClearForm()
        {
            cmbItem.SelectedIndex = -1;
            txtQuantity.Clear();
            txtPurchasePrice.Clear();
            txtSupplier.Clear();
            dtpPurchaseDate.Value = DateTime.Now;
        }
    }
}
