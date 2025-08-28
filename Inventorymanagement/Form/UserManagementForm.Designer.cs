namespace Inventorymanagement.Form
{
    partial class UserManagementForm : System.Windows.Forms.Form
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        
        private void InitializeComponent()
        {
            tableLayoutPanel1 = new TableLayoutPanel();
            panelForm = new Panel();
            label1 = new Label();
            txtUsername = new TextBox();
            label2 = new Label();
            txtPassword = new TextBox();
            label3 = new Label();
            cmbRole = new ComboBox();
            flowPanelButtons = new FlowLayoutPanel();
            btnAdd = new Button();
            btnDelete = new Button();
            btnResetPassword = new Button();
            dgvUsers = new DataGridView();
            tableLayoutPanel1.SuspendLayout();
            panelForm.SuspendLayout();
            flowPanelButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 300F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(panelForm, 0, 0);
            tableLayoutPanel1.Controls.Add(dgvUsers, 1, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.Size = new Size(1000, 600);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // panelForm
            // 
            panelForm.BackColor = Color.White;
            panelForm.Controls.Add(label1);
            panelForm.Controls.Add(txtUsername);
            panelForm.Controls.Add(label2);
            panelForm.Controls.Add(txtPassword);
            panelForm.Controls.Add(label3);
            panelForm.Controls.Add(cmbRole);
            panelForm.Controls.Add(flowPanelButtons);
            panelForm.Dock = DockStyle.Fill;
            panelForm.Location = new Point(3, 3);
            panelForm.Name = "panelForm";
            panelForm.Size = new Size(294, 594);
            panelForm.TabIndex = 0;
            // 
            // label1
            // 
            label1.Location = new Point(20, 30);
            label1.Name = "label1";
            label1.Size = new Size(100, 23);
            label1.TabIndex = 0;
            label1.Text = "Username:";
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(120, 27);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(150, 30);
            txtUsername.TabIndex = 1;
            // 
            // label2
            // 
            label2.Location = new Point(20, 70);
            label2.Name = "label2";
            label2.Size = new Size(100, 23);
            label2.TabIndex = 2;
            label2.Text = "Password:";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(120, 67);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(150, 30);
            txtPassword.TabIndex = 3;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // label3
            // 
            label3.Location = new Point(20, 110);
            label3.Name = "label3";
            label3.Size = new Size(100, 23);
            label3.TabIndex = 4;
            label3.Text = "Role:";
            // 
            // cmbRole
            // 
            cmbRole.Location = new Point(120, 107);
            cmbRole.Name = "cmbRole";
            cmbRole.Size = new Size(150, 31);
            cmbRole.TabIndex = 5;
            // 
            // flowPanelButtons
            // 
            flowPanelButtons.Controls.Add(btnDelete);
            flowPanelButtons.Controls.Add(btnAdd);
            flowPanelButtons.Controls.Add(btnResetPassword);
            flowPanelButtons.FlowDirection = FlowDirection.TopDown;
            flowPanelButtons.Location = new Point(20, 160);
            flowPanelButtons.Name = "flowPanelButtons";
            flowPanelButtons.Size = new Size(260, 117);
            flowPanelButtons.TabIndex = 6;
            flowPanelButtons.WrapContents = false;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(3, 41);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(247, 30);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "Add User";
            btnAdd.Click += btnAdd_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(3, 3);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(247, 32);
            btnDelete.TabIndex = 1;
            btnDelete.Text = "Delete";
            btnDelete.Click += btnDelete_Click;
            // 
            // btnResetPassword
            // 
            btnResetPassword.Location = new Point(3, 77);
            btnResetPassword.Name = "btnResetPassword";
            btnResetPassword.Size = new Size(247, 30);
            btnResetPassword.TabIndex = 2;
            btnResetPassword.Text = "Reset Password";
            btnResetPassword.Click += btnResetPassword_Click;
            // 
            // dgvUsers
            // 
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsers.BackgroundColor = SystemColors.Window;
            dgvUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUsers.Dock = DockStyle.Fill;
            dgvUsers.Location = new Point(303, 3);
            dgvUsers.Name = "dgvUsers";
            dgvUsers.RowHeadersWidth = 51;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.Size = new Size(694, 594);
            dgvUsers.TabIndex = 1;
            dgvUsers.CellContentClick += dgvUsers_CellContentClick;
            // 
            // UserManagementForm
            // 
            AutoScaleDimensions = new SizeF(10F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 600);
            Controls.Add(tableLayoutPanel1);
            Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            Name = "UserManagementForm";
            Text = "User Management";
            WindowState = FormWindowState.Maximized;
            Load += UserManagementForm_Load;
            tableLayoutPanel1.ResumeLayout(false);
            panelForm.ResumeLayout(false);
            panelForm.PerformLayout();
            flowPanelButtons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            ResumeLayout(false);
        }
        #endregion

        // Fields
        private TableLayoutPanel tableLayoutPanel1;
        private Panel panelForm;
        private DataGridView dgvUsers;
        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private ComboBox cmbRole;
        private FlowLayoutPanel flowPanelButtons; 
        private Button btnAdd;
        private Button btnDelete;
        private Button btnResetPassword;
    }
}
