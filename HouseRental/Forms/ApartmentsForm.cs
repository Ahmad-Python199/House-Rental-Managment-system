using HouseRental.Helpers;
using HouseRental.Models;
using HouseRental.Services;

namespace HouseRental.Forms;

public partial class ApartmentsForm : Form
{
    private readonly ApartmentService _svc  = new();
    private readonly LandlordService  _lSvc = new();
    private readonly PdfService       _pdf  = new();
    private int  _selectedId        = 0;
    private bool _suppressSelection = false;
    private List<Landlord> _landlords = new();

    public ApartmentsForm()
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
            var apt = _svc.GetById(_selectedId);
            if (apt == null) return;
            _txtName.Text    = apt.Name;
            _txtAddress.Text = apt.Address;
            _cboType.Text    = apt.Type;
            _txtCost.Text    = apt.Cost.ToString("N2");
            int idx = _landlords.FindIndex(l => l.Id == apt.OwnerId);
            _cboOwner.SelectedIndex = idx >= 0 ? idx + 1 : 0;
        };

        // ── Button Events ────────────────────────────────────────────────────
        _btnAdd.Click += (s, e) =>
        {
            var (ok, msg) = _svc.Add(_txtName.Text, _txtAddress.Text,
                                     _cboType.Text, _txtCost.Text, GetOwner());
            if (ok) { Clear(); ShowMsg(msg, true); }
            else    { ShowMsg(msg, false); }
        };

        _btnUpdate.Click += (s, e) =>
        {
            if (_selectedId == 0) { ShowMsg("Select a row first.", false); return; }
            var (ok, msg) = _svc.Update(_selectedId, _txtName.Text, _txtAddress.Text,
                                         _cboType.Text, _txtCost.Text, GetOwner());
            if (ok) { Clear(); ShowMsg(msg, true); }
            else    { ShowMsg(msg, false); }
        };

        _btnDelete.Click += (s, e) =>
        {
            if (_selectedId == 0) { ShowMsg("Select a row first.", false); return; }
            if (MessageBox.Show("Delete this apartment?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                var (ok, msg) = _svc.Delete(_selectedId);
                if (ok) { Clear(); ShowMsg(msg, true); }
                else    { ShowMsg(msg, false); }
            }
        };

        _btnClear.Click += (s, e) => Clear();

        _btnPdf.Click += (s, e) =>
        {
            using var d = new SaveFileDialog { Filter = "PDF|*.pdf", FileName = "Apartments.pdf" };
            if (d.ShowDialog() == DialogResult.OK)
            {
                _pdf.ExportApartments(_svc.GetAll(), d.FileName);
                MessageBox.Show("Saved!", "PDF", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        };

        LoadOwners();
        LoadApartments();
    }

    // ── Data Loading ─────────────────────────────────────────────────────────
    private void LoadOwners()
    {
        _landlords = _lSvc.GetAll();
        _cboOwner.Items.Clear();
        _cboOwner.Items.Add("-- None --");
        foreach (var l in _landlords)
            _cboOwner.Items.Add(l.Name);
        _cboOwner.SelectedIndex = 0;
    }

    private void LoadApartments()
    {
        _suppressSelection = true;
        _grid.DataSource   = null;
        _grid.DataSource   = _svc.GetAll()
                                 .Select(a => new
                                 {
                                     a.Id, a.Name, a.Address, a.Type,
                                     Cost  = $"PKR {a.Cost:N2}",
                                     Owner = a.OwnerName
                                 }).ToList();
        _grid.ClearSelection();
        _suppressSelection = false;
    }

    // ── Helpers ──────────────────────────────────────────────────────────────
    private int GetOwner()
    {
        int i = _cboOwner.SelectedIndex - 1;
        return i >= 0 && i < _landlords.Count ? _landlords[i].Id : 0;
    }

    // ── Clear / Reset ─────────────────────────────────────────────────────────
    private void Clear()
    {
        // 1. Reset all input fields
        _txtName.Clear();
        _txtAddress.Clear();
        _txtCost.Clear();
        _cboType.SelectedIndex  = 0;
        _cboOwner.SelectedIndex = 0;

        // 2. Reset state
        _selectedId  = 0;
        _lblMsg.Text = "";

        // 3. Reload owners dropdown + grid fresh
        LoadOwners();
        LoadApartments();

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
}
