using HouseRental.Helpers;

namespace HouseRental.Forms;

partial class ApartmentsForm
{
    private System.ComponentModel.IContainer? components = null;
    protected override void Dispose(bool disposing) { if (disposing && components != null) components.Dispose(); base.Dispose(disposing); }

    private void InitializeComponent()
    {
        _titleLbl   = new Label();
        _card       = new Panel();
        _l1         = new Label(); _txtName    = new TextBox();
        _l2         = new Label(); _txtAddress = new TextBox();
        _l3         = new Label(); _cboType    = new ComboBox();
        _l4         = new Label(); _txtCost    = new TextBox();
        _l5         = new Label(); _cboOwner   = new ComboBox();
        _lblMsg     = new Label();
        _btnAdd     = new Button(); _btnUpdate = new Button();
        _btnDelete  = new Button(); _btnClear  = new Button(); _btnPdf = new Button();
        _gLabel     = new Label();
        _grid       = new DataGridView();
        SuspendLayout();

        // ── Form ──────────────────────────────────────────────────────────────────
        AutoScaleMode = AutoScaleMode.Font; ClientSize = new Size(940, 760);
        Text = "Apartment Management"; BackColor = AppColors.ContentBg; Font = new Font("Segoe UI", 9.5F); AutoScroll = true;

        // ── Title ─────────────────────────────────────────────────────────────────
        _titleLbl.AutoSize = false; _titleLbl.BackColor = AppColors.ContentBg;
        _titleLbl.Font = new Font("Segoe UI", 15F, FontStyle.Bold); _titleLbl.ForeColor = AppColors.TextDark;
        _titleLbl.Location = new Point(0, 8); _titleLbl.Size = new Size(900, 36); _titleLbl.Text = "🏢  Apartment Management";

        // ── Card (height 240 so buttons at y=188+34=222 fit) ──────────────────────
        _card.BackColor = Color.White; _card.Location = new Point(0, 52);
        _card.Name = "card"; _card.Size = new Size(900, 240); _card.TabStop = false;

        // Row 1 — Apartment Name, Address, Type
        _l1.AutoSize = false; _l1.BackColor = Color.White;
        _l1.Font = new Font("Segoe UI", 9F, FontStyle.Bold); _l1.ForeColor = AppColors.TextDark;
        _l1.Location = new Point(18, 14); _l1.Size = new Size(200, 22); _l1.Text = "Apartment Name *";

        _txtName.BorderStyle = BorderStyle.FixedSingle; _txtName.Font = new Font("Segoe UI", 10F);
        _txtName.Location = new Point(18, 46); _txtName.Size = new Size(200, 28); _txtName.TabIndex = 0;

        _l2.AutoSize = false; _l2.BackColor = Color.White;
        _l2.Font = new Font("Segoe UI", 9F, FontStyle.Bold); _l2.ForeColor = AppColors.TextDark;
        _l2.Location = new Point(236, 14); _l2.Size = new Size(220, 22); _l2.Text = "Address";

        _txtAddress.BorderStyle = BorderStyle.FixedSingle; _txtAddress.Font = new Font("Segoe UI", 10F);
        _txtAddress.Location = new Point(236, 46); _txtAddress.Size = new Size(220, 28); _txtAddress.TabIndex = 1;

        _l3.AutoSize = false; _l3.BackColor = Color.White;
        _l3.Font = new Font("Segoe UI", 9F, FontStyle.Bold); _l3.ForeColor = AppColors.TextDark;
        _l3.Location = new Point(474, 14); _l3.Size = new Size(140, 22); _l3.Text = "Type";

        _cboType.DropDownStyle = ComboBoxStyle.DropDownList; _cboType.Font = new Font("Segoe UI", 10F);
        _cboType.Items.AddRange(new object[] { "Studio", "1 BHK", "2 BHK", "3 BHK", "Villa", "Shop" });
        _cboType.Location = new Point(474, 46); _cboType.SelectedIndex = 0; _cboType.Size = new Size(140, 28); _cboType.TabIndex = 2;

        // Row 2 — Cost, Owner
        _l4.AutoSize = false; _l4.BackColor = Color.White;
        _l4.Font = new Font("Segoe UI", 9F, FontStyle.Bold); _l4.ForeColor = AppColors.TextDark;
        _l4.Location = new Point(18, 92); _l4.Size = new Size(200, 22); _l4.Text = "Monthly Cost (PKR) *";

        _txtCost.BorderStyle = BorderStyle.FixedSingle; _txtCost.Font = new Font("Segoe UI", 10F);
        _txtCost.Location = new Point(18, 124); _txtCost.Size = new Size(200, 28); _txtCost.TabIndex = 3;

        _l5.AutoSize = false; _l5.BackColor = Color.White;
        _l5.Font = new Font("Segoe UI", 9F, FontStyle.Bold); _l5.ForeColor = AppColors.TextDark;
        _l5.Location = new Point(236, 92); _l5.Size = new Size(240, 22); _l5.Text = "Owner (Landlord)";

        _cboOwner.DropDownStyle = ComboBoxStyle.DropDownList; _cboOwner.Font = new Font("Segoe UI", 10F);
        _cboOwner.Location = new Point(236, 124); _cboOwner.Size = new Size(240, 28); _cboOwner.TabIndex = 4;

        // Message
        _lblMsg.AutoSize = false; _lblMsg.BackColor = Color.White; _lblMsg.Font = new Font("Segoe UI", 9F);
        _lblMsg.Location = new Point(18, 162); _lblMsg.Size = new Size(700, 22);

        // Buttons (y=194, card height=240 → bottom=228 ✓)
        _btnAdd.Text    = "➕ Add";        _btnAdd.Location    = new Point(18, 194);  _btnAdd.Size    = new Size(100, 34);
        _btnUpdate.Text = "✏ Update";      _btnUpdate.Location = new Point(126, 194); _btnUpdate.Size = new Size(100, 34);
        _btnDelete.Text = "🗑 Delete";     _btnDelete.Location = new Point(234, 194); _btnDelete.Size = new Size(100, 34);
        _btnClear.Text  = "✖ Clear";      _btnClear.Location  = new Point(342, 194); _btnClear.Size  = new Size(100, 34);
        _btnPdf.Text    = "📄 Export PDF"; _btnPdf.Location    = new Point(450, 194); _btnPdf.Size    = new Size(130, 34);
        _btnAdd.FlatStyle    = FlatStyle.Flat; _btnAdd.ForeColor    = Color.White; _btnAdd.Font    = new Font("Segoe UI", 9F, FontStyle.Bold); _btnAdd.Cursor    = Cursors.Hand; _btnAdd.FlatAppearance.BorderSize    = 0; _btnAdd.BackColor    = AppColors.Primary;
        _btnUpdate.FlatStyle = FlatStyle.Flat; _btnUpdate.ForeColor = Color.White; _btnUpdate.Font = new Font("Segoe UI", 9F, FontStyle.Bold); _btnUpdate.Cursor = Cursors.Hand; _btnUpdate.FlatAppearance.BorderSize = 0; _btnUpdate.BackColor = AppColors.Warning;
        _btnDelete.FlatStyle = FlatStyle.Flat; _btnDelete.ForeColor = Color.White; _btnDelete.Font = new Font("Segoe UI", 9F, FontStyle.Bold); _btnDelete.Cursor = Cursors.Hand; _btnDelete.FlatAppearance.BorderSize = 0; _btnDelete.BackColor = AppColors.Danger;
        _btnClear.FlatStyle  = FlatStyle.Flat; _btnClear.ForeColor  = Color.White; _btnClear.Font  = new Font("Segoe UI", 9F, FontStyle.Bold); _btnClear.Cursor  = Cursors.Hand; _btnClear.FlatAppearance.BorderSize  = 0; _btnClear.BackColor  = AppColors.TextLight;
        _btnPdf.FlatStyle    = FlatStyle.Flat; _btnPdf.ForeColor    = Color.White; _btnPdf.Font    = new Font("Segoe UI", 9F, FontStyle.Bold); _btnPdf.Cursor    = Cursors.Hand; _btnPdf.FlatAppearance.BorderSize    = 0; _btnPdf.BackColor    = Color.FromArgb(76, 175, 80);

        // Grid label (y = 52+240+10 = 302)
        _gLabel.AutoSize = false; _gLabel.BackColor = AppColors.ContentBg;
        _gLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold); _gLabel.ForeColor = AppColors.TextDark;
        _gLabel.Location = new Point(0, 302); _gLabel.Size = new Size(400, 26); _gLabel.Text = "All Apartments";

        // Grid (y = 332)
        _grid.AllowUserToAddRows = false; _grid.AllowUserToDeleteRows = false; _grid.ReadOnly = true;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect; _grid.BorderStyle = BorderStyle.None;
        _grid.BackgroundColor = Color.White; _grid.RowHeadersVisible = false;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _grid.Location = new Point(0, 332); _grid.Size = new Size(900, 360);

        _card.Controls.AddRange(new Control[] { _l1, _txtName, _l2, _txtAddress, _l3, _cboType, _l4, _txtCost, _l5, _cboOwner, _lblMsg, _btnAdd, _btnUpdate, _btnDelete, _btnClear, _btnPdf });
        Controls.AddRange(new Control[] { _titleLbl, _card, _gLabel, _grid });
        ResumeLayout(false);
    }

    private Label        _titleLbl = null!, _l1 = null!, _l2 = null!, _l3 = null!, _l4 = null!, _l5 = null!, _lblMsg = null!, _gLabel = null!;
    private Panel        _card = null!;
    private TextBox      _txtName = null!, _txtAddress = null!, _txtCost = null!;
    private ComboBox     _cboType = null!, _cboOwner = null!;
    private Button       _btnAdd = null!, _btnUpdate = null!, _btnDelete = null!, _btnClear = null!, _btnPdf = null!;
    private DataGridView _grid   = null!;
}
