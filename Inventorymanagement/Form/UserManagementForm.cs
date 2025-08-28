using Inventorymanagement.Model;
using Inventorymanagement.Repository;
using Inventorymanagement.Helper; 
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Inventorymanagement.Form
{
    public partial class UserManagementForm : System.Windows.Forms.Form
    {
        private readonly UserRepository _userRepo = new UserRepository();

        public UserManagementForm()
        {
            InitializeComponent();

            // If you want programmatic responsiveness in addition to designer:
            try
            {
                if (dgvUsers != null)
                    dgvUsers.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

                if (txtUsername != null)
                    txtUsername.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

                if (txtPassword != null)
                {
                    txtPassword.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
                    txtPassword.UseSystemPasswordChar = true; // mask input
                }

                if (cmbRole != null)
                    cmbRole.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

                if (btnAdd != null)
                    btnAdd.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
                if (btnDelete != null)
                    btnDelete.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
                if (btnResetPassword != null)
                    btnResetPassword.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            }
            catch { /* ignore if any control not yet created */ }

        }

        private void UserManagementForm_Load(object sender, EventArgs e)
        {
            if (GlobalData.CurrentUserRole != "Admin")
            {
                MessageBox.Show("Access denied. Only Admins can manage users.", "Permission Denied",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close(); 
                return;
            }
            ConfigureGrid();
            PopulateRoles();
            LoadUsers();
        }

        private void ConfigureGrid()
        {
            if (dgvUsers == null) return;

            dgvUsers.ReadOnly = true;
            dgvUsers.MultiSelect = false;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.AutoGenerateColumns = true;
            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void PopulateRoles()
        {
            cmbRole.Items.Clear();
            cmbRole.Items.Add("Admin");
            cmbRole.Items.Add("User");
            cmbRole.SelectedIndex = 1; // default: User
        }

        // Load users into DataGridView
        private void LoadUsers()
        {
            try
            {
                var response = _userRepo.GetAllUsers(); // ApiResponse<List<User>>

                if (!response.Success)
                {
                    MessageBox.Show(response.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                List<User> users = response.Data;
                var userList = users
          .Select((u, index) => new
          {
              SNo = index + 1,   // <-- running serial number
              u.UserId,
              u.Username,
              u.Role
          })
          .ToList();

                dgvUsers.DataSource = null;
                dgvUsers.DataSource = userList;
                //dgvUsers.DataSource = null;
                //dgvUsers.DataSource = users;

                // Hide sensitive/internal columns if present
                if (dgvUsers.Columns.Contains("PasswordHash"))
                    dgvUsers.Columns["PasswordHash"].Visible = false;

                if (dgvUsers.Columns.Contains("UserId"))
                    dgvUsers.Columns["UserId"].HeaderText = "ID";

                if (dgvUsers.Columns.Contains("UserId"))
                    dgvUsers.Columns["UserId"].Visible = false;

                if (dgvUsers.Columns.Contains("SNo"))
                    dgvUsers.Columns["SNo"].HeaderText = "ID";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load users: " + ex.Message);
            }
        }

      
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtUsername.Text) ||
                    string.IsNullOrWhiteSpace(txtPassword.Text) ||
                    cmbRole.SelectedItem == null)
                {
                    MessageBox.Show("Please enter username, password and select a role.");
                    return;
                }

                var user = new User
                {
                    Username = txtUsername.Text.Trim(),
                    PasswordHash = PasswordHelper.HashPassword(txtPassword.Text.Trim()),
                    Role = cmbRole.SelectedItem.ToString()
                };

                var response = _userRepo.AddUser(user); 
                if (response.Success && response.Data)
                {
                    MessageBox.Show("User added successfully.");
                    LoadUsers();
                    txtUsername.Clear();
                    txtPassword.Clear();
                    cmbRole.SelectedIndex = -1; 
                }
                else
                {
                    MessageBox.Show(response.Message ?? "Could not add user.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding user: " + ex.Message);
            }
        }

      
        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvUsers.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select a user to delete.");
                    return;
                }

                int userId = Convert.ToInt32(dgvUsers.SelectedRows[0].Cells["UserId"].Value);

                var result = MessageBox.Show("Are you sure you want to delete this user?", "Confirm",
                                             MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    var response = _userRepo.DeleteUser(userId); // ApiResponse<bool>
                    if (response.Success && response.Data)
                    {
                        MessageBox.Show("User deleted.");
                        LoadUsers();
                    }
                    else
                    {
                        MessageBox.Show(response.Message ?? "Delete failed.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting user: " + ex.Message);
            }
        }

        
        private void btnResetPassword_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvUsers.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select a user to reset password.");
                    return;
                }

                int userId = Convert.ToInt32(dgvUsers.SelectedRows[0].Cells["UserId"].Value);

                // Prompt for new password
                string newPassword = Microsoft.VisualBasic.Interaction.InputBox(
                    "Enter new password:", "Reset Password", "");

                if (string.IsNullOrWhiteSpace(newPassword))
                {
                    MessageBox.Show("Password cannot be empty.");
                    return;
                }

                string newHash = PasswordHelper.HashPassword(newPassword.Trim());
                var response = _userRepo.UpdatePassword(userId, newHash); // ApiResponse<bool>

                if (response.Success && response.Data)
                {
                    MessageBox.Show("Password reset successfully.");
                }
                else
                {
                    MessageBox.Show(response.Message ?? "Password reset failed.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error resetting password: " + ex.Message);
            }
        }

        private void dgvUsers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // optional: allow click to fill fields
            if (e.RowIndex >= 0 && e.RowIndex < dgvUsers.Rows.Count)
            {
                var row = dgvUsers.Rows[e.RowIndex];
                if (row.Cells["Username"]?.Value != null)
                    txtUsername.Text = row.Cells["Username"].Value.ToString();

                if (row.Cells["Role"]?.Value != null)
                    cmbRole.SelectedItem = row.Cells["Role"].Value.ToString();

                txtPassword.Clear();
            }
        }

        // Keep these empty if you don't use them from designer
        private void txtUsername_TextChanged(object sender, EventArgs e) { }
        private void txtPassword_TextChanged(object sender, EventArgs e) { }
        private void cmbRole_SelectedIndexChanged(object sender, EventArgs e) { }
    }
}
