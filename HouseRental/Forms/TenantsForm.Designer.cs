using HouseRental.Helpers;

namespace HouseRental.Forms;

partial class TenantsForm
{
    private System.ComponentModel.IContainer? components = null;
    protected override void Dispose(bool disposing) { if (disposing && components != null) components.Dispose(); base.Dispose(disposing); }

    private void InitializeComponent()
    {
        _titleLbl = new Label();
        _card = new Panel();
        _l1 = new Label();
        _txtName = new TextBox();
        _l2 = new Label();
        _txtPhone = new TextBox();
        _l3 = new Label();
        _cboStatus = new ComboBox();
        _lblMsg = new Label();
        _btnAdd = new Button();
        _btnUpdate = new Button();
        _btnDelete = new Button();
        _btnClear = new Button();
        _btnPdf = new Button();
        _gLabel = new Label();
        _grid = new DataGridView();
        _card.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_grid).BeginInit();
        SuspendLayout();
        // 
        // _titleLbl
        // 
        _titleLbl.BackColor = Color.FromArgb(240, 244, 255);
        _titleLbl.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        _titleLbl.ForeColor = Color.FromArgb(43, 45, 66);
        _titleLbl.Location = new Point(0, 8);
        _titleLbl.Name = "_titleLbl";
        _titleLbl.Size = new Size(780, 36);
        _titleLbl.TabIndex = 0;
        _titleLbl.Text = "👥  Tenant Management";
        // 
        // _card
        // 
        _card.BackColor = Color.White;
        _card.Controls.Add(_l1);
        _card.Controls.Add(_txtName);
        _card.Controls.Add(_l2);
        _card.Controls.Add(_txtPhone);
        _card.Controls.Add(_l3);
        _card.Controls.Add(_cboStatus);
        _card.Controls.Add(_lblMsg);
        _card.Controls.Add(_btnAdd);
        _card.Controls.Add(_btnUpdate);
        _card.Controls.Add(_btnDelete);
        _card.Controls.Add(_btnClear);
        _card.Controls.Add(_btnPdf);
        _card.Location = new Point(0, 52);
        _card.Name = "_card";
        _card.Size = new Size(760, 170);
        _card.TabIndex = 1;
        // 
        // _l1
        // 
        _l1.BackColor = Color.White;
        _l1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        _l1.ForeColor = Color.FromArgb(43, 45, 66);
        _l1.Location = new Point(18, 14);
        _l1.Name = "_l1";
        _l1.Size = new Size(200, 22);
        _l1.TabIndex = 0;
        _l1.Text = "Full Name *";
        // 
        // _txtName
        // 
        _txtName.BorderStyle = BorderStyle.FixedSingle;
        _txtName.Font = new Font("Segoe UI", 10F);
        _txtName.Location = new Point(18, 46);
        _txtName.Name = "_txtName";
        _txtName.Size = new Size(200, 34);
        _txtName.TabIndex = 0;
        // 
        // _l2
        // 
        _l2.BackColor = Color.White;
        _l2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        _l2.ForeColor = Color.FromArgb(43, 45, 66);
        _l2.Location = new Point(236, 14);
        _l2.Name = "_l2";
        _l2.Size = new Size(160, 22);
        _l2.TabIndex = 1;
        _l2.Text = "Phone";
        // 
        // _txtPhone
        // 
        _txtPhone.BorderStyle = BorderStyle.FixedSingle;
        _txtPhone.Font = new Font("Segoe UI", 10F);
        _txtPhone.Location = new Point(236, 46);
        _txtPhone.Name = "_txtPhone";
        _txtPhone.Size = new Size(160, 34);
        _txtPhone.TabIndex = 1;
        // 
        // _l3
        // 
        _l3.BackColor = Color.White;
        _l3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        _l3.ForeColor = Color.FromArgb(43, 45, 66);
        _l3.Location = new Point(414, 14);
        _l3.Name = "_l3";
        _l3.Size = new Size(140, 22);
        _l3.TabIndex = 2;
        _l3.Text = "Status";
        // 
        // _cboStatus
        // 
        _cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboStatus.Font = new Font("Segoe UI", 10F);
        _cboStatus.Items.AddRange(new object[] { "Active", "Inactive", "Pending" });
        _cboStatus.Location = new Point(414, 46);
        _cboStatus.Name = "_cboStatus";
        _cboStatus.Size = new Size(140, 36);
        _cboStatus.TabIndex = 2;
        // 
        // _lblMsg
        // 
        _lblMsg.BackColor = Color.White;
        _lblMsg.Font = new Font("Segoe UI", 9F);
        _lblMsg.Location = new Point(18, 90);
        _lblMsg.Name = "_lblMsg";
        _lblMsg.Size = new Size(600, 22);
        _lblMsg.TabIndex = 3;
        // 
        // _btnAdd
        // 
        _btnAdd.BackColor = Color.FromArgb(67, 97, 238);
        _btnAdd.Cursor = Cursors.Hand;
        _btnAdd.FlatAppearance.BorderSize = 0;
        _btnAdd.FlatStyle = FlatStyle.Flat;
        _btnAdd.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        _btnAdd.ForeColor = Color.White;
        _btnAdd.Location = new Point(18, 126);
        _btnAdd.Name = "_btnAdd";
        _btnAdd.Size = new Size(100, 34);
        _btnAdd.TabIndex = 4;
        _btnAdd.Text = "➕ Add";
        _btnAdd.UseVisualStyleBackColor = false;
        // 
        // _btnUpdate
        // 
        _btnUpdate.BackColor = Color.FromArgb(255, 152, 0);
        _btnUpdate.Cursor = Cursors.Hand;
        _btnUpdate.FlatAppearance.BorderSize = 0;
        _btnUpdate.FlatStyle = FlatStyle.Flat;
        _btnUpdate.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        _btnUpdate.ForeColor = Color.White;
        _btnUpdate.Location = new Point(126, 126);
        _btnUpdate.Name = "_btnUpdate";
        _btnUpdate.Size = new Size(100, 34);
        _btnUpdate.TabIndex = 5;
        _btnUpdate.Text = "✏ Update";
        _btnUpdate.UseVisualStyleBackColor = false;
        // 
        // _btnDelete
        // 
        _btnDelete.BackColor = Color.FromArgb(244, 67, 54);
        _btnDelete.Cursor = Cursors.Hand;
        _btnDelete.FlatAppearance.BorderSize = 0;
        _btnDelete.FlatStyle = FlatStyle.Flat;
        _btnDelete.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        _btnDelete.ForeColor = Color.White;
        _btnDelete.Location = new Point(234, 126);
        _btnDelete.Name = "_btnDelete";
        _btnDelete.Size = new Size(100, 34);
        _btnDelete.TabIndex = 6;
        _btnDelete.Text = "🗑 Delete";
        _btnDelete.UseVisualStyleBackColor = false;
        // 
        // _btnClear
        // 
        _btnClear.BackColor = Color.FromArgb(108, 117, 125);
        _btnClear.Cursor = Cursors.Hand;
        _btnClear.FlatAppearance.BorderSize = 0;
        _btnClear.FlatStyle = FlatStyle.Flat;
        _btnClear.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        _btnClear.ForeColor = Color.White;
        _btnClear.Location = new Point(342, 126);
        _btnClear.Name = "_btnClear";
        _btnClear.Size = new Size(100, 34);
        _btnClear.TabIndex = 7;
        _btnClear.Text = "✖ Clear";
        _btnClear.UseVisualStyleBackColor = false;
        // 
        // _btnPdf
        // 
        _btnPdf.BackColor = Color.FromArgb(76, 175, 80);
        _btnPdf.Cursor = Cursors.Hand;
        _btnPdf.FlatAppearance.BorderSize = 0;
        _btnPdf.FlatStyle = FlatStyle.Flat;
        _btnPdf.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        _btnPdf.ForeColor = Color.White;
        _btnPdf.Location = new Point(450, 126);
        _btnPdf.Name = "_btnPdf";
        _btnPdf.Size = new Size(130, 34);
        _btnPdf.TabIndex = 8;
        _btnPdf.Text = "📄 Export PDF";
        _btnPdf.UseVisualStyleBackColor = false;
        // 
        // _gLabel
        // 
        _gLabel.BackColor = Color.FromArgb(240, 244, 255);
        _gLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        _gLabel.ForeColor = Color.FromArgb(43, 45, 66);
        _gLabel.Location = new Point(0, 232);
        _gLabel.Name = "_gLabel";
        _gLabel.Size = new Size(400, 26);
        _gLabel.TabIndex = 2;
        _gLabel.Text = "All Tenants";
        // 
        // _grid
        // 
        _grid.AllowUserToAddRows = false;
        _grid.AllowUserToDeleteRows = false;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _grid.BackgroundColor = Color.White;
        _grid.BorderStyle = BorderStyle.None;
        _grid.ColumnHeadersHeight = 34;
        _grid.Location = new Point(0, 262);
        _grid.Name = "_grid";
        _grid.ReadOnly = true;
        _grid.RowHeadersVisible = false;
        _grid.RowHeadersWidth = 62;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _grid.Size = new Size(760, 380);
        _grid.TabIndex = 3;
        // 
        // TenantsForm
        // 
        AutoScaleDimensions = new SizeF(11F, 25F);
        AutoScaleMode = AutoScaleMode.Font;
        AutoScroll = true;
        BackColor = Color.FromArgb(240, 244, 255);
        ClientSize = new Size(800, 720);
        Controls.Add(_titleLbl);
        Controls.Add(_card);
        Controls.Add(_gLabel);
        Controls.Add(_grid);
        Font = new Font("Segoe UI", 9.5F);
        Name = "TenantsForm";
        Text = "Tenant Management";
        _card.ResumeLayout(false);
        _card.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)_grid).EndInit();
        ResumeLayout(false);
    }

    private Label        _titleLbl = null!, _l1 = null!, _l2 = null!, _l3 = null!, _lblMsg = null!, _gLabel = null!;
    private Panel        _card     = null!;
    private TextBox      _txtName  = null!, _txtPhone = null!;
    private ComboBox     _cboStatus = null!;
    private Button       _btnAdd = null!, _btnUpdate = null!, _btnDelete = null!, _btnClear = null!, _btnPdf = null!;
    private DataGridView _grid   = null!;
}
