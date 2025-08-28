namespace Inventorymanagement.Form
{
    partial class ItemCreationForm:System.Windows.Forms.Form
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        private void InitializeComponent()
        {
            tableLayoutPanel1 = new TableLayoutPanel();
            panelForm = new Panel();
            label1 = new Label();
            txtName = new TextBox();
            label2 = new Label();
            txtPrice = new TextBox();
            label3 = new Label();
            txtCost = new TextBox();
            label4 = new Label();
            txtNumber = new TextBox();
            label5 = new Label();
            cmbDepartment = new ComboBox();
            label6 = new Label();
            flowPanelButtons = new FlowLayoutPanel();
            btnSave = new Button();
            btnClear = new Button();
            btnDelete = new Button();
            dgvItems = new DataGridView();

            tableLayoutPanel1.SuspendLayout();
            panelForm.SuspendLayout();
            flowPanelButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvItems).BeginInit();
            SuspendLayout();

            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 350F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(panelForm, 0, 0);
            tableLayoutPanel1.Controls.Add(dgvItems, 1, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(1275, 650);
            tableLayoutPanel1.TabIndex = 0;

            // 
            // panelForm
            // 
            panelForm.BackColor = Color.White;
            panelForm.Controls.Add(label5);
            panelForm.Controls.Add(txtName);
            panelForm.Controls.Add(label6);
            panelForm.Controls.Add(cmbDepartment);
            panelForm.Controls.Add(label2);
            panelForm.Controls.Add(txtPrice);
            panelForm.Controls.Add(label3);
            panelForm.Controls.Add(txtCost);
            panelForm.Controls.Add(label4);
            panelForm.Controls.Add(txtNumber);
            panelForm.Controls.Add(flowPanelButtons);
            panelForm.Dock = DockStyle.Fill;
            panelForm.Location = new Point(3, 3);
            panelForm.Name = "panelForm";
            panelForm.Size = new Size(344, 644);
            panelForm.TabIndex = 0;

            // 
            // label5 - Name
            // 
            label5.Location = new Point(20, 30);
            label5.Name = "label5";
            label5.Size = new Size(120, 30);
            label5.Text = "Name:";

            // 
            // txtName
            // 
            txtName.Location = new Point(150, 27);
            txtName.Size = new Size(170, 30);

            // 
            // label6 - Department
            // 
            label6.Location = new Point(20, 75);
            label6.Size = new Size(120, 30);
            label6.Text = "Department:";

            // 
            // cmbDepartment
            // 
            cmbDepartment.Location = new Point(150, 72);
            cmbDepartment.Size = new Size(170, 31);
            cmbDepartment.Text = "Select";

            // 
            // label2 - Price
            // 
            label2.Location = new Point(20, 120);
            label2.Size = new Size(120, 30);
            label2.Text = "Price:";

            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(150, 117);
            txtPrice.Size = new Size(170, 30);

            // 
            // label3 - Cost
            // 
            label3.Location = new Point(20, 165);
            label3.Size = new Size(120, 30);
            label3.Text = "Cost:";

            // 
            // txtCost
            // 
            txtCost.Location = new Point(150, 162);
            txtCost.Size = new Size(170, 30);

            // 
            // label4 - Number
            // 
            label4.Location = new Point(20, 210);
            label4.Size = new Size(120, 30);
            label4.Text = "Number:";

            // 
            // txtNumber
            // 
            txtNumber.Location = new Point(150, 207);
            txtNumber.Size = new Size(170, 30);

            // 
            // flowPanelButtons
            // 
            flowPanelButtons.Controls.Add(btnSave);
            flowPanelButtons.Controls.Add(btnClear);
            flowPanelButtons.Controls.Add(btnDelete);
            flowPanelButtons.FlowDirection = FlowDirection.TopDown;
            flowPanelButtons.Location = new Point(20, 270);
            flowPanelButtons.Size = new Size(300, 150);
            flowPanelButtons.WrapContents = false;

            // 
            // btnSave
            // 
            btnSave.Size = new Size(270, 35);
            btnSave.Text = "Save Item";
            btnSave.Click += btnSave_Click;

            // 
            // btnClear
            // 
            btnClear.Size = new Size(270, 35);
            btnClear.Text = "Clear Fields";
            btnClear.Click += btnClear_Click;

            // 
            // btnDelete
            // 
            btnDelete.Size = new Size(270, 35);
            btnDelete.Text = "Delete";
            btnDelete.Click += btnDelete_Click;

            // 
            // dgvItems
            // 
            dgvItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvItems.BackgroundColor = SystemColors.Window;
            dgvItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvItems.Dock = DockStyle.Fill;
            dgvItems.RowHeadersWidth = 51;
            dgvItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvItems.Location = new Point(353, 3);
            dgvItems.Name = "dgvItems";
            dgvItems.Size = new Size(919, 644);
            dgvItems.CellContentClick += dgvItems_CellContentClick;

            // 
            // ItemCreationForm
            // 
            AutoScaleDimensions = new SizeF(12F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(1275, 650);
            Controls.Add(tableLayoutPanel1);
            Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            Name = "ItemCreationForm";
            Text = "Item Creation";
            WindowState = FormWindowState.Maximized;
            Load += ItemCreationForm_Load;

            tableLayoutPanel1.ResumeLayout(false);
            panelForm.ResumeLayout(false);
            panelForm.PerformLayout();
            flowPanelButtons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvItems).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private Panel panelForm;
        private DataGridView dgvItems;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox txtName;
        private TextBox txtPrice;
        private TextBox txtCost;
        private TextBox txtNumber;
        private ComboBox cmbDepartment;
        private FlowLayoutPanel flowPanelButtons;
        private Button btnSave;
        private Button btnClear;
        private Button btnDelete;

    }
}