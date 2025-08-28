using System;
using System.Windows.Forms;
using Inventorymanagement.Model;
using Inventorymanagement.Repository;

namespace Inventorymanagement.Form
{
    public partial class ItemCreationForm : System.Windows.Forms.Form
    {
        private readonly ItemRepository _itemRepo = new ItemRepository();
        private int selectedItemId = 0;

        public ItemCreationForm()
        {
            InitializeComponent();
        }

        private void ItemCreationForm_Load(object sender, EventArgs e)
        {
            LoadDepartments();
            LoadItems();
           dgvItems .Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        }

        private void LoadDepartments()
        {
            cmbDepartment.Items.Clear();
            cmbDepartment.Items.Add("Electronics");
            cmbDepartment.Items.Add("Grocery");
            cmbDepartment.Items.Add("Stationery");
        }

        private void LoadItems()
        {
            dgvItems.DataSource = null; 
            var response = _itemRepo.GetAllItems();
            if (response.Success)
            {
                var items = response.Data
            .Select((x, i) => new {
                SlNo = i + 1,
                x.ItemId,
                x.Name,
                x.Department,
                x.Price,
                x.Cost,
                x.Number
            }).ToList();

                dgvItems.DataSource = items;
                //dgvItems.DataSource = response.Data;
                if (dgvItems.Columns.Contains("ItemId"))
                    dgvItems.Columns["ItemId"].Visible = false;

                if (dgvItems.Columns.Contains("SNo"))
                    dgvItems.Columns["SNo"].HeaderText = "ID";

            }
            else
            {
                MessageBox.Show(response.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

       
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || cmbDepartment.SelectedIndex == -1)
            {
                MessageBox.Show("Please fill all fields.");
                return;
            }

            var item = new ItemModel
            {
                ItemId = selectedItemId,
                Name = txtName.Text,
                Department = cmbDepartment.SelectedItem.ToString(),
                Price = decimal.Parse(txtPrice.Text),
                Cost = decimal.Parse(txtCost.Text),
                Number = int.Parse(txtNumber.Text)
            };

            if (selectedItemId == 0)
            {
                var response = _itemRepo.AddItem(item);
                if (response.Success)
                    MessageBox.Show(response.Message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show(response.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                var response = _itemRepo.UpdateItem(item);
                if (response.Success)
                    MessageBox.Show(response.Message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show(response.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                selectedItemId = 0;
            }

            ClearForm();
            LoadItems();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedItemId > 0)
            {
                var response = _itemRepo.DeleteItem(selectedItemId);
                if (response.Success)
                    MessageBox.Show(response.Message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show(response.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                ClearForm();
                LoadItems();
            }
            else
            {
                MessageBox.Show("Please select an item from the grid to delete.");
            }
        }


        private void dgvItems_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                dgvItems.Dock = DockStyle.Fill;
                dgvItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                var row = dgvItems.Rows[e.RowIndex];
                selectedItemId = Convert.ToInt32(row.Cells["ItemId"].Value);
                txtName.Text = row.Cells["Name"].Value.ToString();
                cmbDepartment.SelectedItem = row.Cells["Department"].Value.ToString();
                txtPrice.Text = row.Cells["Price"].Value.ToString();
                txtCost.Text = row.Cells["Cost"].Value.ToString();
                txtNumber.Text = row.Cells["Number"].Value.ToString();
            }
        }

        private void ClearForm()
        {
            txtName.Clear();
            txtPrice.Clear();
            txtCost.Clear();
            txtNumber.Clear();
            cmbDepartment.SelectedIndex = -1;
            selectedItemId = 0;
        }

       
    }
}