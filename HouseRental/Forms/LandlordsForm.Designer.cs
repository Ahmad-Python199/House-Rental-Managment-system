using HouseRental.Helpers;

namespace HouseRental.Forms;

partial class LandlordsForm
{
    private System.ComponentModel.IContainer? components = null;
    protected override void Dispose(bool disposing) { if (disposing && components != null) components.Dispose(); base.Dispose(disposing); }

    private void InitializeComponent()
    {
        _titleLbl  = new Label(); _card      = new Panel();
        _l1        = new Label(); _txtName   = new TextBox();
        _l2        = new Label(); _txtPhone  = new TextBox();
        _l3        = new Label(); _cboGender = new ComboBox();
        _lblMsg    = new Label();
        _btnAdd    = new Button(); _btnUpdate = new Button(); _btnDelete = new Button(); _btnClear = new Button(); _btnPdf = new Button();
        _gLabel    = new Label(); _grid      = new DataGridView();
        SuspendLayout();

        AutoScaleMode = AutoScaleMode.Font; ClientSize = new Size(800, 720);
        Text = "Landlord Management"; BackColor = AppColors.ContentBg; Font = new Font("Segoe UI", 9.5F); AutoScroll = true;

        _titleLbl.AutoSize = false; _titleLbl.BackColor = AppColors.ContentBg;
        _titleLbl.Font = new Font("Segoe UI", 15F, FontStyle.Bold); _titleLbl.ForeColor = AppColors.TextDark;
        _titleLbl.Location = new Point(0, 8); _titleLbl.Size = new Size(780, 36); _titleLbl.Text = "🧑‍💼  Landlord Management";

        // Card — buttons at y=126+34=160, so height=170 ✓
        _card.BackColor = Color.White; _card.Location = new Point(0, 52); _card.Name = "card"; _card.Size = new Size(760, 170); _card.TabStop = false;

        _l1.AutoSize = false; _l1.BackColor = Color.White; _l1.Font = new Font("Segoe UI", 9F, FontStyle.Bold); _l1.ForeColor = AppColors.TextDark;
        _l1.Location = new Point(18, 14); _l1.Size = new Size(200, 22); _l1.Text = "Full Name *";
        _txtName.BorderStyle = BorderStyle.FixedSingle; _txtName.Font = new Font("Segoe UI", 10F);
        _txtName.Location = new Point(18, 46); _txtName.Size = new Size(200, 28); _txtName.TabIndex = 0;

        _l2.AutoSize = false; _l2.BackColor = Color.White; _l2.Font = new Font("Segoe UI", 9F, FontStyle.Bold); _l2.ForeColor = AppColors.TextDark;
        _l2.Location = new Point(236, 14); _l2.Size = new Size(160, 22); _l2.Text = "Phone";
        _txtPhone.BorderStyle = BorderStyle.FixedSingle; _txtPhone.Font = new Font("Segoe UI", 10F);
        _txtPhone.Location = new Point(236, 46); _txtPhone.Size = new Size(160, 28); _txtPhone.TabIndex = 1;

        _l3.AutoSize = false; _l3.BackColor = Color.White; _l3.Font = new Font("Segoe UI", 9F, FontStyle.Bold); _l3.ForeColor = AppColors.TextDark;
        _l3.Location = new Point(414, 14); _l3.Size = new Size(140, 22); _l3.Text = "Gender";
        _cboGender.DropDownStyle = ComboBoxStyle.DropDownList; _cboGender.Font = new Font("Segoe UI", 10F);
        _cboGender.Items.AddRange(new object[] { "Male", "Female", "Other" });
        _cboGender.Location = new Point(414, 46); _cboGender.SelectedIndex = 0; _cboGender.Size = new Size(140, 28); _cboGender.TabIndex = 2;

        _lblMsg.AutoSize = false; _lblMsg.BackColor = Color.White; _lblMsg.Font = new Font("Segoe UI", 9F);
        _lblMsg.Location = new Point(18, 90); _lblMsg.Size = new Size(600, 22);

        _btnAdd.Text    = "➕ Add";        _btnAdd.Location    = new Point(18, 126);  _btnAdd.Size    = new Size(100, 34);
        _btnUpdate.Text = "✏ Update";      _btnUpdate.Location = new Point(126, 126); _btnUpdate.Size = new Size(100, 34);
        _btnDelete.Text = "🗑 Delete";     _btnDelete.Location = new Point(234, 126); _btnDelete.Size = new Size(100, 34);
        _btnClear.Text  = "✖ Clear";      _btnClear.Location  = new Point(342, 126); _btnClear.Size  = new Size(100, 34);
        _btnPdf.Text    = "📄 Export PDF"; _btnPdf.Location    = new Point(450, 126); _btnPdf.Size    = new Size(130, 34);
        _btnAdd.FlatStyle    = FlatStyle.Flat; _btnAdd.ForeColor    = Color.White; _btnAdd.Font    = new Font("Segoe UI", 9F, FontStyle.Bold); _btnAdd.Cursor    = Cursors.Hand; _btnAdd.FlatAppearance.BorderSize    = 0; _btnAdd.BackColor    = AppColors.Primary;
        _btnUpdate.FlatStyle = FlatStyle.Flat; _btnUpdate.ForeColor = Color.White; _btnUpdate.Font = new Font("Segoe UI", 9F, FontStyle.Bold); _btnUpdate.Cursor = Cursors.Hand; _btnUpdate.FlatAppearance.BorderSize = 0; _btnUpdate.BackColor = AppColors.Warning;
        _btnDelete.FlatStyle = FlatStyle.Flat; _btnDelete.ForeColor = Color.White; _btnDelete.Font = new Font("Segoe UI", 9F, FontStyle.Bold); _btnDelete.Cursor = Cursors.Hand; _btnDelete.FlatAppearance.BorderSize = 0; _btnDelete.BackColor = AppColors.Danger;
        _btnClear.FlatStyle  = FlatStyle.Flat; _btnClear.ForeColor  = Color.White; _btnClear.Font  = new Font("Segoe UI", 9F, FontStyle.Bold); _btnClear.Cursor  = Cursors.Hand; _btnClear.FlatAppearance.BorderSize  = 0; _btnClear.BackColor  = AppColors.TextLight;
        _btnPdf.FlatStyle    = FlatStyle.Flat; _btnPdf.ForeColor    = Color.White; _btnPdf.Font    = new Font("Segoe UI", 9F, FontStyle.Bold); _btnPdf.Cursor    = Cursors.Hand; _btnPdf.FlatAppearance.BorderSize    = 0; _btnPdf.BackColor    = Color.FromArgb(76, 175, 80);

        // Grid label (52+170+10 = 232)
        _gLabel.AutoSize = false; _gLabel.BackColor = AppColors.ContentBg;
        _gLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold); _gLabel.ForeColor = AppColors.TextDark;
        _gLabel.Location = new Point(0, 232); _gLabel.Size = new Size(400, 26); _gLabel.Text = "All Landlords";

        _grid.AllowUserToAddRows = false; _grid.AllowUserToDeleteRows = false; _grid.ReadOnly = true;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect; _grid.BorderStyle = BorderStyle.None;
        _grid.BackgroundColor = Color.White; _grid.RowHeadersVisible = false;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _grid.Location = new Point(0, 262); _grid.Size = new Size(760, 380);

        _card.Controls.AddRange(new Control[] { _l1, _txtName, _l2, _txtPhone, _l3, _cboGender, _lblMsg, _btnAdd, _btnUpdate, _btnDelete, _btnClear, _btnPdf });
        Controls.AddRange(new Control[] { _titleLbl, _card, _gLabel, _grid });
        ResumeLayout(false);
    }

    private Label        _titleLbl = null!, _l1 = null!, _l2 = null!, _l3 = null!, _lblMsg = null!, _gLabel = null!;
    private Panel        _card     = null!;
    private TextBox      _txtName  = null!, _txtPhone = null!;
    private ComboBox     _cboGender = null!;
    private Button       _btnAdd = null!, _btnUpdate = null!, _btnDelete = null!, _btnClear = null!, _btnPdf = null!;
    private DataGridView _grid   = null!;
}
