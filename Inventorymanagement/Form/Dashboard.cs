using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Inventorymanagement.Model;
using Inventorymanagement.Repository;

namespace Inventorymanagement
{
    public partial class Dashboard : System.Windows.Forms.Form
    {
        public Dashboard()
        {
            InitializeComponent();
            lblWelcome.Text = $"Welcome, {GlobalData.CurrentUserName}!";
            this.IsMdiContainer = true; 
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
            this.Text = "Dashboard Inventory Management";
            lblWelcome.Text = "Welcome to the Dashboard";

            LoadMenus();
        }

        private void LoadMenus()
        {
            var response = MenuRepository.GetMenus(); // Now returns ApiResponse<List<MenuItemModel>>

            if (!response.Success)
            {
                MessageBox.Show(response.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            // Fetch menus from DB
            List<MenuItemModel> menus = response.Data;
            menuStrip1.Items.Clear();

            // Loop through parent menus (ParentId = null)
            foreach (var parent in menus.Where(m => m.ParentId == null).OrderBy(m => m.DisplayOrder))
            {
                ToolStripMenuItem parentMenu = new ToolStripMenuItem(parent.MenuName);

                if (!string.IsNullOrEmpty(parent.FormName))
                {
                    parentMenu.Tag = parent.FormName;
                    parentMenu.Click += MenuItem_Click;
                }

                // Add child menus
                foreach (var child in menus.Where(c => c.ParentId == parent.MenuId).OrderBy(c => c.DisplayOrder))
                {
                    ToolStripMenuItem childMenu = new ToolStripMenuItem(child.MenuName);
                    childMenu.Tag = child.FormName;
                    childMenu.Click += MenuItem_Click;

                    parentMenu.DropDownItems.Add(childMenu);
                }

                menuStrip1.Items.Add(parentMenu);
            }
        }

       
        private void MenuItem_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem clickedItem = sender as ToolStripMenuItem;
            string formName = clickedItem.Tag?.ToString();

            if (string.IsNullOrEmpty(formName))
                return;

            try
            {
                // If Home is clicked, just show the default dashboard view
                if (formName == "Dashboard" || formName.Contains("Dashboard"))
                {
                    pnlContainer.Controls.Clear();
                    lblWelcome.Visible = true; 
                    return;
                }

                lblWelcome.Visible = true; 

                // Dynamic form loading
                Type formType = Type.GetType(formName);
                if (formType == null)
                {
                    // fallback if only class name is stored
                    formType = Type.GetType("Inventorymanagement.Form." + formName);
                }

                if (formType != null)
                {
                    pnlContainer.Controls.Clear();

                    System.Windows.Forms.Form frm = (System.Windows.Forms.Form)Activator.CreateInstance(formType);
                    frm.TopLevel = false;
                    frm.FormBorderStyle = FormBorderStyle.None;
                    frm.Dock = DockStyle.Fill;

                    pnlContainer.Controls.Add(frm);
                    frm.Show();
                }
                else
                {
                    MessageBox.Show("Form not found: " + formName);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error opening form: " + ex.Message);
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Close();
        }

        private void pnlContainer_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
