namespace Inventorymanagement
{
    public partial class Dashboard : System.Windows.Forms.Form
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
        private void PnlHeader_Resize(object sender, EventArgs e)
        {
            PositionLogoutButton();
        }

        private void PositionLogoutButton()
        {
            btnLogout.Location = new Point(pnlHeader.Width - btnLogout.Width - 10, 10);
        }
        #region Windows Form Designer generated code

        private Panel pnlHeader;
        private Panel pnlContainer;

        private void InitializeComponent()
        {
            lblWelcome = new Label();
            btnLogout = new Button();
            menuStrip1 = new MenuStrip();
            parentToolStripMenuItem = new ToolStripMenuItem();
            parentToolStripMenuItem1 = new ToolStripMenuItem();
            childToolStripMenuItem = new ToolStripMenuItem();
            pnlHeader = new Panel();
            pnlContainer = new Panel();
            menuStrip1.SuspendLayout();
            pnlHeader.SuspendLayout();
            SuspendLayout();
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWelcome.Location = new Point(10, 15);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(101, 25);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "WELCOME";
            // 
            // btnLogout
            // 
            btnLogout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLogout.BackColor = Color.DeepSkyBlue;
            btnLogout.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogout.ForeColor = SystemColors.Desktop;
            btnLogout.Location = new Point(764, 11);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(94, 36);
            btnLogout.TabIndex = 1;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = SystemColors.AppWorkspace;
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { parentToolStripMenuItem, childToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(897, 28);
            menuStrip1.TabIndex = 0;
            // 
            // parentToolStripMenuItem
            // 
            parentToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { parentToolStripMenuItem1 });
            parentToolStripMenuItem.Name = "parentToolStripMenuItem";
            parentToolStripMenuItem.Size = new Size(64, 24);
            parentToolStripMenuItem.Text = "Parent";
            // 
            // parentToolStripMenuItem1
            // 
            parentToolStripMenuItem1.Name = "parentToolStripMenuItem1";
            parentToolStripMenuItem1.Size = new Size(133, 26);
            parentToolStripMenuItem1.Text = "Parent";
            // 
            // childToolStripMenuItem
            // 
            childToolStripMenuItem.Name = "childToolStripMenuItem";
            childToolStripMenuItem.Size = new Size(57, 24);
            childToolStripMenuItem.Text = "Child";
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.LightSteelBlue;
            pnlHeader.Controls.Add(lblWelcome);
            pnlHeader.Controls.Add(btnLogout);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 28);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(897, 60);
            pnlHeader.TabIndex = 1;
            // 
            // pnlContainer
            // 
            pnlContainer.BackColor = SystemColors.ActiveCaption;
            pnlContainer.Dock = DockStyle.Fill;
            pnlContainer.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            pnlContainer.Location = new Point(0, 88);
            pnlContainer.Name = "pnlContainer";
            pnlContainer.Size = new Size(897, 353);
            pnlContainer.TabIndex = 0;
            pnlContainer.Paint += pnlContainer_Paint;
            // 
            // Dashboard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(897, 441);
            Controls.Add(pnlContainer);
            Controls.Add(pnlHeader);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Dashboard";
            Text = "Dashboard";
            Load += Dashboard_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblWelcome;
        private Button btnLogout;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem parentToolStripMenuItem;
        private ToolStripMenuItem childToolStripMenuItem;
        private ToolStripMenuItem parentToolStripMenuItem1;
    }
}
