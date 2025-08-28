using System.Windows.Forms;
using System.Drawing;

namespace Inventorymanagement
{
    public partial class Login : System.Windows.Forms.Form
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login));
            UserName = new Label();
            textUserName = new TextBox();
            Password = new Label();
            textPassword = new TextBox();
            btnLogin = new Button();
            SuspendLayout();
            // 
            // UserName
            // 
            UserName.AutoSize = true;
            UserName.BackColor = Color.White;
            UserName.Location = new Point(651, 455);
            UserName.Margin = new Padding(4, 0, 4, 0);
            UserName.Name = "UserName";
            UserName.Size = new Size(110, 28);
            UserName.TabIndex = 0;
            UserName.Text = "UserName";
            UserName.Click += UserName_Click;
            // 
            // textUserName
            // 
            textUserName.Location = new Point(788, 452);
            textUserName.Margin = new Padding(4);
            textUserName.Name = "textUserName";
            textUserName.Size = new Size(384, 34);
            textUserName.TabIndex = 1;
            textUserName.TextChanged += textBox1_TextChanged;
            // 
            // Password
            // 
            Password.AutoSize = true;
            Password.BackColor = Color.White;
            Password.Location = new Point(651, 527);
            Password.Margin = new Padding(4, 0, 4, 0);
            Password.Name = "Password";
            Password.Size = new Size(101, 28);
            Password.TabIndex = 2;
            Password.Text = "Password";
            Password.Click += Password_Click;
            // 
            // textPassword
            // 
            textPassword.Location = new Point(788, 524);
            textPassword.Margin = new Padding(4);
            textPassword.Name = "textPassword";
            textPassword.Size = new Size(384, 34);
            textPassword.TabIndex = 3;
            textPassword.TextChanged += textBox1_TextChanged_1;
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(897, 596);
            btnLogin.Margin = new Padding(4);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(141, 41);
            btnLogin.TabIndex = 4;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(12F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1530, 763);
            ControlBox = false;
            Controls.Add(btnLogin);
            Controls.Add(textPassword);
            Controls.Add(Password);
            Controls.Add(textUserName);
            Controls.Add(UserName);
            Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "Login";
            Text = "LoginForm";
            Load += Login_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label UserName;
        private TextBox textUserName;
        private Label Password;
        private TextBox textPassword;
        private Button btnLogin;
    }
}
