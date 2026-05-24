using HouseRental.Helpers;
using HouseRental.Models;
using HouseRental.Services;

namespace HouseRental.Forms;

public partial class RentsForm : Form
{
    private readonly RentService      _svc  = new();
    private readonly ApartmentService _aSvc = new();
    private readonly TenantService    _tSvc = new();
    private readonly PdfService       _pdf  = new();
    private int  _selectedId        = 0;
    private bool _suppressSelection = false;
    private List<Apartment> _apts = new();
    private List<Tenant>    _tens = new();

    public RentsForm()
    {
        InitializeComponent();

        // ── Grid Styles ─────────────────────────────────────────────────────
        _grid.Font            = new Font("Segoe UI", 9.5F);
        _grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        _grid.GridColor       = AppColors.Border;
        _grid.ColumnHeadersHeight = 38;
        _grid.RowTemplate.Height  = 34;
        _grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = AppColors.GridHeader, ForeColor = Color.White,
            Font      = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            Alignment = DataGridViewContentAlignment.MiddleCenter
        };
        _grid.DefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor          = Color.White,
            ForeColor          = AppColors.TextDark,
            SelectionBackColor = Color.FromArgb(232, 236, 255),
            SelectionForeColor = AppColors.TextDark
        };
        _grid.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor          = Color.FromArgb(245, 247, 255),
            SelectionBackColor = Color.FromArgb(232, 236, 255),
            SelectionForeColor = AppColors.TextDark
        };

        _card.Paint += (s, e) =>
        {
            if (s is Panel p)
            {
                using var pen = new Pen(AppColors.Border);
                e.Graphics.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1);
            }
        };

        // ── Grid Events ─────────────────────────────────────────────────────
        _grid.SelectionChanged += (s, e) =>
        {
            if (_suppressSelection || _grid.SelectedRows.Count == 0)
            { _selectedId = 0; return; }
            _selectedId = Convert.ToInt32(_grid.SelectedRows[0].Cells["Id"].Value);
        };

        _grid.CellDoubleClick += (s, e) =>
        {
            if (e.RowIndex < 0 || _grid.SelectedRows.Count == 0) return;
            _selectedId = Convert.ToInt32(_grid.SelectedRows[0].Cells["Id"].Value);
            var rent = _svc.GetById(_selectedId);
            if (rent == null) return;
            int ai = _apts.FindIndex(a => a.Id == rent.ApartmentId);
            int ti = _tens.FindIndex(t => t.Id == rent.TenantId);
            _cboApt.SelectedIndex = ai >= 0 ? ai + 1 : 0;
            _cboTen.SelectedIndex = ti >= 0 ? ti + 1 : 0;
            _txtAmt.Text          = rent.Amount.ToString("N2");
            _dtp.Value            = rent.Date;
        };

        // ── Button Events ────────────────────────────────────────────────────
        _btnAdd.Click += (s, e) =>
        {
            var (ok, msg) = _svc.Add(AptId(), TenId(), _txtAmt.Text, _dtp.Value);
            if (ok) { Clear(); ShowMsg(msg, true); }
            else    { ShowMsg(msg, false); }
        };

        _btnUpdate.Click += (s, e) =>
        {
            if (_selectedId == 0) { ShowMsg("Select a row first.", false); return; }
            var (ok, msg) = _svc.Update(_selectedId, AptId(), TenId(), _txtAmt.Text, _dtp.Value);
            if (ok) { Clear(); ShowMsg(msg, true); }
            else    { ShowMsg(msg, false); }
        };

        _btnDelete.Click += (s, e) =>
        {
            if (_selectedId == 0) { ShowMsg("Select a row first.", false); return; }
            if (MessageBox.Show("Delete this rent record?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                var (ok, msg) = _svc.Delete(_selectedId);
                if (ok) { Clear(); ShowMsg(msg, true); }
                else    { ShowMsg(msg, false); }
            }
        };

        _btnClear.Click += (s, e) => Clear();

        _btnInv.Click += (s, e) =>
        {
            if (_selectedId == 0) { ShowMsg("Select a row first.", false); return; }
            var rent = _svc.GetById(_selectedId);
            if (rent == null) return;
            using var d = new SaveFileDialog
            { Filter = "PDF|*.pdf", FileName = $"Invoice_{_selectedId:D6}.pdf" };
            if (d.ShowDialog() == DialogResult.OK)
            {
                _pdf.GenerateRentInvoice(rent, d.FileName);
                MessageBox.Show("Saved!", "PDF", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        };

        _btnExp.Click += (s, e) =>
        {
            using var d = new SaveFileDialog { Filter = "PDF|*.pdf", FileName = "Rents.pdf" };
            if (d.ShowDialog() == DialogResult.OK)
            {
                _pdf.ExportRents(_svc.GetAll(), d.FileName);
                MessageBox.Show("Saved!", "PDF", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        };

        _btnMon.Click += BtnMonthly;

        LoadDropdowns();
        LoadRents();
    }

    // ── Data Loading ─────────────────────────────────────────────────────────
    private void LoadDropdowns()
    {
        _apts = _aSvc.GetAll();
        _cboApt.Items.Clear();
        _cboApt.Items.Add("-- Select --");
        foreach (var a in _apts) _cboApt.Items.Add(a.Name);
        _cboApt.SelectedIndex = 0;

        _tens = _tSvc.GetAll();
        _cboTen.Items.Clear();
        _cboTen.Items.Add("-- Select --");
        foreach (var t in _tens) _cboTen.Items.Add(t.Name);
        _cboTen.SelectedIndex = 0;
    }

    private void LoadRents()
    {
        _suppressSelection = true;
        _grid.DataSource   = null;
        _grid.DataSource   = _svc.GetAll()
                                 .Select(r => new
                                 {
                                     r.Id,
                                     Apartment = r.ApartmentName,
                                     Tenant    = r.TenantName,
                                     Amount    = $"PKR {r.Amount:N2}",
                                     Date      = r.Date.ToString("dd MMM yyyy")
                                 }).ToList();
        _grid.ClearSelection();
        _suppressSelection = false;
    }

    // ── Helpers ──────────────────────────────────────────────────────────────
    private int AptId() { int i = _cboApt.SelectedIndex - 1; return i >= 0 ? _apts[i].Id : 0; }
    private int TenId() { int i = _cboTen.SelectedIndex - 1; return i >= 0 ? _tens[i].Id : 0; }

    // ── Clear / Reset ─────────────────────────────────────────────────────────
    private void Clear()
    {
        // 1. Reset all input fields
        _cboApt.SelectedIndex = 0;
        _cboTen.SelectedIndex = 0;
        _txtAmt.Clear();
        _dtp.Value = DateTime.Today;

        // 2. Reset state
        _selectedId  = 0;
        _lblMsg.Text = "";

        // 3. Refresh dropdowns + reload grid fresh
        LoadDropdowns();
        LoadRents();

        // 4. Ensure no row stays highlighted after async layout
        BeginInvoke(new Action(() =>
        {
            _suppressSelection = true;
            _grid.ClearSelection();
            _suppressSelection = false;
        }));
    }

    private void ShowMsg(string m, bool ok)
    {
        _lblMsg.Text      = m;
        _lblMsg.ForeColor = ok ? AppColors.Success : AppColors.Danger;
    }

    // ── Monthly Report ────────────────────────────────────────────────────────
    private void BtnMonthly(object? s, EventArgs e)
    {
        using var f = new Form
        {
            Text            = "Select Month",
            Size            = new Size(300, 160),
            StartPosition   = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox     = false
        };
        var lbl = new Label
        {
            Text     = "Select Month:",
            Location = new Point(50, 14),
            Size     = new Size(200, 20),
            Font     = new Font("Segoe UI", 9)
        };
        var dtp = new DateTimePicker
        {
            Location     = new Point(50, 38),
            Size         = new Size(200, 28),
            Format       = DateTimePickerFormat.Custom,
            CustomFormat = "MMMM yyyy",
            ShowUpDown   = true,
            Value        = DateTime.Today
        };
        var ok2 = new Button
        {
            Text         = "Generate",
            Location     = new Point(80, 84),
            Size         = new Size(130, 36),
            DialogResult = DialogResult.OK,
            FlatStyle    = FlatStyle.Flat,
            BackColor    = AppColors.Primary,
            ForeColor    = Color.White,
            Font         = new Font("Segoe UI", 9, FontStyle.Bold)
        };
        ok2.FlatAppearance.BorderSize = 0;
        f.Controls.AddRange(new Control[] { lbl, dtp, ok2 });
        f.AcceptButton = ok2;

        if (f.ShowDialog(this) == DialogResult.OK)
        {
            var rents = _svc.GetByMonth(dtp.Value.Year, dtp.Value.Month);
            using var d = new SaveFileDialog
            { Filter = "PDF|*.pdf", FileName = $"Monthly_{dtp.Value:yyyy_MM}.pdf" };
            if (d.ShowDialog() == DialogResult.OK)
            {
                _pdf.GenerateMonthlyReport(rents, dtp.Value.Year, dtp.Value.Month, d.FileName);
                MessageBox.Show("Saved!", "PDF", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
