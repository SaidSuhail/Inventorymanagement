using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Inventorymanagement.Helper;
using Inventorymanagement.Model;
using Inventorymanagement.Repository;
using Microsoft.Data.SqlClient;

namespace Inventorymanagement
{
    public partial class Login : System.Windows.Forms.Form
    {
        private readonly AuthRepository _authRepo;
        public Login()
        {
            InitializeComponent();
            _authRepo =new AuthRepository();
        }

        private void Login_Load(object sender, EventArgs e)
        {
            textUserName.Focus();
        }



        private void UserName_Click(object sender, EventArgs e)
        {
            textUserName.SelectAll();

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Password_Click(object sender, EventArgs e)
        {
            textPassword.SelectAll();
        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {

        }
        
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = textUserName.Text.Trim();
            string password = textPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter UserName And Password", "Validation",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Call repository
            var response = _authRepo.Authenticate(username, password);

            if (response.Success && response.Data != null)
            {
                var user = response.Data;

                GlobalData.CurrentUserId = user.UserId;
                GlobalData.CurrentUserName = user.Username;
                GlobalData.CurrentUserRole = user.Role;

                MessageBox.Show(response.Message, "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);

                Dashboard dashboard = new Dashboard();
                dashboard.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show(response.Message, "Login Failed",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
