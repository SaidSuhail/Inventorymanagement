namespace Inventorymanagement.Form
{
    partial class PurchaseEntryForm:System.Windows.Forms.Form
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
            cmbItem = new ComboBox();
            label2 = new Label();
            txtQuantity = new TextBox();
            label3 = new Label();
            txtPurchasePrice = new TextBox();
            labelDate = new Label();
            dtpPurchaseDate = new DateTimePicker();
            label4 = new Label();
            txtSupplier = new TextBox();
            flowPanelButtons = new FlowLayoutPanel();
            btnSave = new Button();
            btnDelete = new Button();
            dataGridView1 = new DataGridView();
            tableLayoutPanel1.SuspendLayout();
            panelForm.SuspendLayout();
            flowPanelButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 350F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(panelForm, 0, 0);
            tableLayoutPanel1.Controls.Add(dataGridView1, 1, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.Size = new Size(1238, 562);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // panelForm
            // 
            panelForm.BackColor = Color.White;
            panelForm.Controls.Add(label1);
            panelForm.Controls.Add(cmbItem);
            panelForm.Controls.Add(label2);
            panelForm.Controls.Add(txtQuantity);
            panelForm.Controls.Add(label3);
            panelForm.Controls.Add(txtPurchasePrice);
            panelForm.Controls.Add(labelDate);
            panelForm.Controls.Add(dtpPurchaseDate);
            panelForm.Controls.Add(label4);
            panelForm.Controls.Add(txtSupplier);
            panelForm.Controls.Add(flowPanelButtons);
            panelForm.Dock = DockStyle.Fill;
            panelForm.Location = new Point(3, 3);
            panelForm.Name = "panelForm";
            panelForm.Size = new Size(344, 556);
            panelForm.TabIndex = 0;
            // 
            // label1
            // 
            label1.Location = new Point(20, 30);
            label1.Name = "label1";
            label1.Size = new Size(100, 23);
            label1.TabIndex = 0;
            label1.Text = "Item:";
            // 
            // cmbItem
            // 
            cmbItem.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbItem.Location = new Point(120, 27);
            cmbItem.Name = "cmbItem";
            cmbItem.Size = new Size(200, 33);
            cmbItem.TabIndex = 1;
            cmbItem.SelectedIndexChanged += cmbItem_SelectedIndexChanged;

            // 
            // label2
            // 
            label2.Location = new Point(20, 80);
            label2.Name = "label2";
            label2.Size = new Size(100, 23);
            label2.TabIndex = 2;
            label2.Text = "Quantity:";
            // 
            // txtQuantity
            // 
            txtQuantity.Location = new Point(120, 77);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(200, 31);
            txtQuantity.TabIndex = 3;
            txtQuantity.TextChanged += txtQuantity_TextChanged;
            // 
            // label3
            // 
            label3.Location = new Point(20, 130);
            label3.Name = "label3";
            label3.Size = new Size(100, 23);
            label3.TabIndex = 4;
            label3.Text = "Price:";

            // 
            // txtPurchasePrice
            // 
            txtPurchasePrice.Location = new Point(120, 127);
            txtPurchasePrice.Name = "txtPurchasePrice";
            txtPurchasePrice.Size = new Size(200, 31);
            txtPurchasePrice.TabIndex = 5;
            txtPurchasePrice.TextChanged += txtPurchasePrice_TextChanged;


            // 
            // labelDate
            // 
            labelDate.Location = new Point(20, 180);
            labelDate.Name = "labelDate";
            labelDate.Size = new Size(100, 23);
            labelDate.TabIndex = 6;
            labelDate.Text = "Date:";
            // 
            // dtpPurchaseDate
            // 
            dtpPurchaseDate.Location = new Point(120, 177);
            dtpPurchaseDate.Name = "dtpPurchaseDate";
            dtpPurchaseDate.Size = new Size(200, 31);
            dtpPurchaseDate.TabIndex = 7;
            dtpPurchaseDate.ValueChanged += dtpPurchaseDate_ValueChanged;
            // 
            // label4
            // 
            label4.Location = new Point(20, 230);
            label4.Name = "label4";
            label4.Size = new Size(100, 23);
            label4.TabIndex = 8;
            label4.Text = "Supplier:";
            // 
            // txtSupplier
            // 
            txtSupplier.Location = new Point(120, 227);
            txtSupplier.Name = "txtSupplier";
            txtSupplier.Size = new Size(200, 31);
            txtSupplier.TabIndex = 9;
            txtSupplier.TextChanged += txtSupplier_TextChanged;
            // 
            // flowPanelButtons
            // 
            flowPanelButtons.Controls.Add(btnSave);
            flowPanelButtons.Controls.Add(btnDelete);
            flowPanelButtons.Location = new Point(20, 300);
            flowPanelButtons.Name = "flowPanelButtons";
            flowPanelButtons.Size = new Size(300, 50);
            flowPanelButtons.TabIndex = 10;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(3, 3);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(140, 33);
            btnSave.TabIndex = 0;
            btnSave.Text = "Save";
            btnSave.Click += btnSave_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(149, 3);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(140, 33);
            btnDelete.TabIndex = 1;
            btnDelete.Text = "Delete";
            btnDelete.Click += btnDelete_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = SystemColors.Window;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(353, 3);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(882, 556);
            dataGridView1.TabIndex = 1;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;

            // 
            // PurchaseEntryForm
            // 
            AutoScaleDimensions = new SizeF(11F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1238, 562);
            Controls.Add(tableLayoutPanel1);
            Font = new Font("Segoe UI", 10.8F, FontStyle.Bold);
            Name = "PurchaseEntryForm";
            Text = "Purchase Entry";
            WindowState = FormWindowState.Maximized;
            Load += PurchaseEntryForm_Load;
            tableLayoutPanel1.ResumeLayout(false);
            panelForm.ResumeLayout(false);
            panelForm.PerformLayout();
            flowPanelButtons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        // Fields
        private TableLayoutPanel tableLayoutPanel1;
        private Panel panelForm;
        private ComboBox cmbItem;
        private TextBox txtQuantity;
        private TextBox txtPurchasePrice;
        private DateTimePicker dtpPurchaseDate;
        private TextBox txtSupplier;
        private FlowLayoutPanel flowPanelButtons;
        private Button btnSave;
        private Button btnDelete;
        private DataGridView dataGridView1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label labelDate;

    }
}