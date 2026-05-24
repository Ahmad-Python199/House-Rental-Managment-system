using HouseRental.Helpers;
using HouseRental.Services;

namespace HouseRental.Forms;

public partial class LandlordsForm : Form
{
    private readonly LandlordService _svc = new();
    private readonly PdfService      _pdf = new();
    private int  _selectedId        = 0;
    private bool _suppressSelection = false;

    public LandlordsForm()
    {
        InitializeComponent();

        // ── Grid Styles ─────────────────────────────────────────────────────
        _grid.Font            = new Font("Segoe UI", 9.5F);
        _grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        _grid.GridColor       = AppColors.Border;
        _grid.ColumnHeadersHeight     = 38;
        _grid.RowTemplate.Height      = 34;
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
            var r          = _grid.SelectedRows[0];
            _selectedId    = Convert.ToInt32(r.Cells["Id"].Value);
            _txtName.Text  = r.Cells["Name"].Value?.ToString()   ?? "";
            _txtPhone.Text = r.Cells["Phone"].Value?.ToString()  ?? "";
            _cboGender.Text= r.Cells["Gender"].Value?.ToString() ?? "Male";
        };

        // ── Button Events ────────────────────────────────────────────────────
        _btnAdd.Click += (s, e) =>
        {
            var (ok, msg) = _svc.Add(_txtName.Text, _txtPhone.Text, _cboGender.Text);
            if (ok) { Clear(); ShowMsg(msg, true); }
            else    { ShowMsg(msg, false); }
        };

        _btnUpdate.Click += (s, e) =>
        {
            if (_selectedId == 0) { ShowMsg("Select a row first.", false); return; }
            var (ok, msg) = _svc.Update(_selectedId, _txtName.Text, _txtPhone.Text, _cboGender.Text);
            if (ok) { Clear(); ShowMsg(msg, true); }
            else    { ShowMsg(msg, false); }
        };

        _btnDelete.Click += (s, e) =>
        {
            if (_selectedId == 0) { ShowMsg("Select a row first.", false); return; }
            if (MessageBox.Show("Delete this landlord?", "Confirm",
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
            using var d = new SaveFileDialog { Filter = "PDF|*.pdf", FileName = "Landlords.pdf" };
            if (d.ShowDialog() == DialogResult.OK)
            {
                _pdf.ExportLandlords(_svc.GetAll(), d.FileName);
                MessageBox.Show("Saved!", "PDF", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        };

        LoadLandlords();
    }

    // ── Data Loading ─────────────────────────────────────────────────────────
    private void LoadLandlords()
    {
        _suppressSelection   = true;
        _grid.DataSource     = null;
        _grid.DataSource     = _svc.GetAll()
                                   .Select(x => new { x.Id, x.Name, x.Phone, x.Gender })
                                   .ToList();
        _grid.ClearSelection();
        _suppressSelection   = false;
    }

    // ── Clear / Reset ─────────────────────────────────────────────────────────
    private void Clear()
    {
        // 1. Reset all input fields
        _txtName.Clear();
        _txtPhone.Clear();
        _cboGender.SelectedIndex = 0;

        // 2. Reset state
        _selectedId  = 0;
        _lblMsg.Text = "";

        // 3. Reload grid fresh (DataSource = null first, then reload)
        LoadLandlords();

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
