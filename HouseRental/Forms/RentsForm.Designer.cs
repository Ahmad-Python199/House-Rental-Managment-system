using HouseRental.Helpers;

namespace HouseRental.Forms;

partial class RentsForm
{
    private System.ComponentModel.IContainer? components = null;
    protected override void Dispose(bool disposing) { if (disposing && components != null) components.Dispose(); base.Dispose(disposing); }

    private void InitializeComponent()
    {
        _titleLbl = new Label();
        _card     = new Panel();
        _l1       = new Label(); _cboApt = new ComboBox();
        _l2       = new Label(); _cboTen = new ComboBox();
        _l3       = new Label(); _txtAmt = new TextBox();
        _l4       = new Label(); _dtp    = new DateTimePicker();
        _lblMsg   = new Label();
        _btnAdd   = new Button(); _btnUpdate = new Button(); _btnDelete = new Button();
        _btnClear = new Button(); _btnInv    = new Button(); _btnExp    = new Button(); _btnMon = new Button();
        _gLabel   = new Label();
        _grid     = new DataGridView();
        SuspendLayout();

        // ── Form ──────────────────────────────────────────────────────────────────
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize    = new Size(1000, 760);
        Text = "Rent Management"; BackColor = AppColors.ContentBg; Font = new Font("Segoe UI", 9.5F); AutoScroll = true;

        // ── Title ─────────────────────────────────────────────────────────────────
        _titleLbl.AutoSize = false; _titleLbl.BackColor = AppColors.ContentBg;
        _titleLbl.Font = new Font("Segoe UI", 15F, FontStyle.Bold); _titleLbl.ForeColor = AppColors.TextDark;
        _titleLbl.Location = new Point(0, 8); _titleLbl.Size = new Size(960, 36); _titleLbl.Text = "💳  Rent Management";

        // ── Card (height 240 so buttons at y=188+34=222 fit) ──────────────────────
        _card.BackColor = Color.White; _card.Location = new Point(0, 52);
        _card.Name = "card"; _card.Size = new Size(960, 240); _card.TabStop = false;

        // Row 1 — labels (y=14) and inputs (y=46)
        _l1.AutoSize = false; _l1.BackColor = Color.White;
        _l1.Font = new Font("Segoe UI", 9F, FontStyle.Bold); _l1.ForeColor = AppColors.TextDark;
        _l1.Location = new Point(18, 14); _l1.Size = new Size(240, 22); _l1.Text = "Apartment *";

        _cboApt.DropDownStyle = ComboBoxStyle.DropDownList; _cboApt.Font = new Font("Segoe UI", 10F);
        _cboApt.Location = new Point(18, 46); _cboApt.Size = new Size(240, 28); _cboApt.TabIndex = 0;

        _l2.AutoSize = false; _l2.BackColor = Color.White;
        _l2.Font = new Font("Segoe UI", 9F, FontStyle.Bold); _l2.ForeColor = AppColors.TextDark;
        _l2.Location = new Point(276, 14); _l2.Size = new Size(230, 22); _l2.Text = "Tenant *";

        _cboTen.DropDownStyle = ComboBoxStyle.DropDownList; _cboTen.Font = new Font("Segoe UI", 10F);
        _cboTen.Location = new Point(276, 46); _cboTen.Size = new Size(230, 28); _cboTen.TabIndex = 1;

        _l3.AutoSize = false; _l3.BackColor = Color.White;
        _l3.Font = new Font("Segoe UI", 9F, FontStyle.Bold); _l3.ForeColor = AppColors.TextDark;
        _l3.Location = new Point(524, 14); _l3.Size = new Size(180, 22); _l3.Text = "Amount (PKR) *";

        _txtAmt.BorderStyle = BorderStyle.FixedSingle; _txtAmt.Font = new Font("Segoe UI", 10F);
        _txtAmt.Location = new Point(524, 46); _txtAmt.Size = new Size(170, 28); _txtAmt.TabIndex = 2;

        // Row 2 — Date
        _l4.AutoSize = false; _l4.BackColor = Color.White;
        _l4.Font = new Font("Segoe UI", 9F, FontStyle.Bold); _l4.ForeColor = AppColors.TextDark;
        _l4.Location = new Point(18, 92); _l4.Size = new Size(200, 22); _l4.Text = "Date";

        _dtp.Font = new Font("Segoe UI", 10F); _dtp.Format = DateTimePickerFormat.Short;
        _dtp.Location = new Point(18, 124); _dtp.Size = new Size(210, 28); _dtp.TabIndex = 3; _dtp.Value = DateTime.Today;

        // Message
        _lblMsg.AutoSize = false; _lblMsg.BackColor = Color.White; _lblMsg.Font = new Font("Segoe UI", 9F);
        _lblMsg.Location = new Point(18, 162); _lblMsg.Size = new Size(720, 22);

        // Buttons (y=194, card height=240 → bottom=228 ✓)
        _btnAdd.Text    = "➕ Add";            _btnAdd.Location    = new Point(18, 194);  _btnAdd.Size    = new Size(100, 34);
        _btnUpdate.Text = "✏ Update";          _btnUpdate.Location = new Point(126, 194); _btnUpdate.Size = new Size(100, 34);
        _btnDelete.Text = "🗑 Delete";         _btnDelete.Location = new Point(234, 194); _btnDelete.Size = new Size(100, 34);
        _btnClear.Text  = "✖ Clear";          _btnClear.Location  = new Point(342, 194); _btnClear.Size  = new Size(100, 34);
        _btnInv.Text    = "🧾 Invoice";        _btnInv.Location    = new Point(450, 194); _btnInv.Size    = new Size(120, 34);
        _btnExp.Text    = "📄 Export PDF";     _btnExp.Location    = new Point(578, 194); _btnExp.Size    = new Size(130, 34);
        _btnMon.Text    = "📊 Monthly Report"; _btnMon.Location    = new Point(716, 194); _btnMon.Size    = new Size(160, 34);
        _btnAdd.FlatStyle    = FlatStyle.Flat; _btnAdd.ForeColor    = Color.White; _btnAdd.Font    = new Font("Segoe UI", 9F, FontStyle.Bold); _btnAdd.Cursor    = Cursors.Hand; _btnAdd.FlatAppearance.BorderSize    = 0; _btnAdd.BackColor    = AppColors.Primary;
        _btnUpdate.FlatStyle = FlatStyle.Flat; _btnUpdate.ForeColor = Color.White; _btnUpdate.Font = new Font("Segoe UI", 9F, FontStyle.Bold); _btnUpdate.Cursor = Cursors.Hand; _btnUpdate.FlatAppearance.BorderSize = 0; _btnUpdate.BackColor = AppColors.Warning;
        _btnDelete.FlatStyle = FlatStyle.Flat; _btnDelete.ForeColor = Color.White; _btnDelete.Font = new Font("Segoe UI", 9F, FontStyle.Bold); _btnDelete.Cursor = Cursors.Hand; _btnDelete.FlatAppearance.BorderSize = 0; _btnDelete.BackColor = AppColors.Danger;
        _btnClear.FlatStyle  = FlatStyle.Flat; _btnClear.ForeColor  = Color.White; _btnClear.Font  = new Font("Segoe UI", 9F, FontStyle.Bold); _btnClear.Cursor  = Cursors.Hand; _btnClear.FlatAppearance.BorderSize  = 0; _btnClear.BackColor  = AppColors.TextLight;
        _btnInv.FlatStyle    = FlatStyle.Flat; _btnInv.ForeColor    = Color.White; _btnInv.Font    = new Font("Segoe UI", 9F, FontStyle.Bold); _btnInv.Cursor    = Cursors.Hand; _btnInv.FlatAppearance.BorderSize    = 0; _btnInv.BackColor    = Color.FromArgb(76, 175, 80);
        _btnExp.FlatStyle    = FlatStyle.Flat; _btnExp.ForeColor    = Color.White; _btnExp.Font    = new Font("Segoe UI", 9F, FontStyle.Bold); _btnExp.Cursor    = Cursors.Hand; _btnExp.FlatAppearance.BorderSize    = 0; _btnExp.BackColor    = Color.FromArgb(67, 97, 238);
        _btnMon.FlatStyle    = FlatStyle.Flat; _btnMon.ForeColor    = Color.White; _btnMon.Font    = new Font("Segoe UI", 9F, FontStyle.Bold); _btnMon.Cursor    = Cursors.Hand; _btnMon.FlatAppearance.BorderSize    = 0; _btnMon.BackColor    = Color.FromArgb(156, 39, 176);

        // Grid label (y = 52+240+10 = 302)
        _gLabel.AutoSize = false; _gLabel.BackColor = AppColors.ContentBg;
        _gLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold); _gLabel.ForeColor = AppColors.TextDark;
        _gLabel.Location = new Point(0, 302); _gLabel.Size = new Size(400, 26); _gLabel.Text = "All Rent Records";

        // Grid (y = 302+30 = 332)
        _grid.AllowUserToAddRows = false; _grid.AllowUserToDeleteRows = false; _grid.ReadOnly = true;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect; _grid.BorderStyle = BorderStyle.None;
        _grid.BackgroundColor = Color.White; _grid.RowHeadersVisible = false;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _grid.Location = new Point(0, 332); _grid.Size = new Size(960, 360);

        _card.Controls.AddRange(new Control[] { _l1, _cboApt, _l2, _cboTen, _l3, _txtAmt, _l4, _dtp, _lblMsg, _btnAdd, _btnUpdate, _btnDelete, _btnClear, _btnInv, _btnExp, _btnMon });
        Controls.AddRange(new Control[] { _titleLbl, _card, _gLabel, _grid });
        ResumeLayout(false);
    }

    private Label        _titleLbl = null!, _l1 = null!, _l2 = null!, _l3 = null!, _l4 = null!, _lblMsg = null!, _gLabel = null!;
    private Panel        _card = null!;
    private ComboBox     _cboApt = null!, _cboTen = null!;
    private TextBox      _txtAmt = null!;
    private DateTimePicker _dtp  = null!;
    private Button       _btnAdd = null!, _btnUpdate = null!, _btnDelete = null!, _btnClear = null!, _btnInv = null!, _btnExp = null!, _btnMon = null!;
    private DataGridView _grid   = null!;
}
