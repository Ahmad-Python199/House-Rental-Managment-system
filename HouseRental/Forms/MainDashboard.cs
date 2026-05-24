using HouseRental.Helpers;
using HouseRental.Repositories;
using HouseRental.Services;

namespace HouseRental.Forms;

[System.ComponentModel.DesignerCategory("")]
public class MainDashboard : Form
{
    private readonly string _username;
    private Panel   _contentPanel = null!;
    private Panel   _sidebar      = null!;
    private Button  _activeBtn    = null!;
    private Form?   _currentChild;



    public MainDashboard(string username)
    {
        _username = username;
        BuildUI();
        ShowHome();
    }

    private void BuildUI()
    {
        Text            = "House Rental Management System";
        WindowState     = FormWindowState.Maximized;
        MinimumSize     = new Size(1000, 600);
        FormBorderStyle = FormBorderStyle.Sizable;
        BackColor       = AppColors.ContentBg;
        Font            = new Font("Segoe UI", 9.5f);

        // ── SIDEBAR ────────────────────────────────────────────────────────────
        _sidebar = new Panel
        {
            Dock      = DockStyle.Left,
            Width     = 220,
            BackColor = AppColors.Sidebar
        };

        // Sidebar header
        var sideHeader = new Panel
        {
            Dock      = DockStyle.Top,
            Height    = 80,
            BackColor = AppColors.PrimaryDark
        };
        var sideTitle = new Label
        {
            Text      = "🏠 HouseRental",
            Font      = new Font("Segoe UI", 13, FontStyle.Bold),
            ForeColor = Color.White,
            Dock      = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter
        };
        sideHeader.Controls.Add(sideTitle);

        // User info strip
        var userStrip = new Label
        {
            Text      = $"👤  {_username}",
            Font      = new Font("Segoe UI", 9),
            ForeColor = Color.FromArgb(180, 190, 220),
            Dock      = DockStyle.Top,
            Height    = 34,
            TextAlign = ContentAlignment.MiddleCenter,
            BackColor = AppColors.Sidebar
        };

        // Nav buttons
        var btnDash       = NavButton("  🏠   Dashboard");
        var btnLandlords  = NavButton("  🧑‍💼  Landlords");
        var btnTenants    = NavButton("  👥   Tenants");
        var btnApartments = NavButton("  🏢   Apartments");
        var btnRents      = NavButton("  💳   Rents");

        // Logout at bottom
        var btnLogout = new Button
        {
            Text      = "  ⬅   Logout",
            Dock      = DockStyle.Bottom,
            Height    = 46,
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(80, 0, 20),
            ForeColor = Color.White,
            Font      = new Font("Segoe UI", 10, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft,
            Cursor    = Cursors.Hand,
            Padding   = new Padding(10, 0, 0, 0)
        };
        btnLogout.FlatAppearance.BorderSize = 0;
        btnLogout.Click += (s, e) => Close();

        btnDash.Click       += (s, e) => { SetActive(btnDash);       ShowHome(); };
        btnLandlords.Click  += (s, e) => { SetActive(btnLandlords);  ShowChild(new LandlordsForm()); };
        btnTenants.Click    += (s, e) => { SetActive(btnTenants);    ShowChild(new TenantsForm()); };
        btnApartments.Click += (s, e) => { SetActive(btnApartments); ShowChild(new ApartmentsForm()); };
        btnRents.Click      += (s, e) => { SetActive(btnRents);      ShowChild(new RentsForm()); };

        _sidebar.Controls.Add(btnLogout);
        _sidebar.Controls.Add(btnRents);
        _sidebar.Controls.Add(btnApartments);
        _sidebar.Controls.Add(btnTenants);
        _sidebar.Controls.Add(btnLandlords);
        _sidebar.Controls.Add(btnDash);
        _sidebar.Controls.Add(userStrip);
        _sidebar.Controls.Add(sideHeader);

        // ── TOP BAR ────────────────────────────────────────────────────────────
        var topBar = new Panel
        {
            Dock      = DockStyle.Top,
            Height    = 54,
            BackColor = AppColors.HeaderBg,
            Padding   = new Padding(20, 0, 20, 0)
        };
        topBar.Paint += (s, e) =>
        {
            e.Graphics.DrawLine(new Pen(AppColors.Border), 0, topBar.Height - 1, topBar.Width, topBar.Height - 1);
        };

        var topTitle = new Label
        {
            Text      = "House Rental Management System",
            Font      = new Font("Segoe UI", 14, FontStyle.Bold),
            ForeColor = AppColors.TextDark,
            Dock      = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft
        };
        var topDate = new Label
        {
            Text      = DateTime.Now.ToString("dddd, dd MMM yyyy"),
            Font      = new Font("Segoe UI", 9),
            ForeColor = AppColors.TextLight,
            Dock      = DockStyle.Right,
            Width     = 200,
            TextAlign = ContentAlignment.MiddleRight
        };
        topBar.Controls.Add(topDate);
        topBar.Controls.Add(topTitle);

        // ── CONTENT PANEL ──────────────────────────────────────────────────────
        _contentPanel = new Panel
        {
            Dock      = DockStyle.Fill,
            BackColor = AppColors.ContentBg,
            Padding   = new Padding(20)
        };

        Controls.Add(_contentPanel);
        Controls.Add(topBar);
        Controls.Add(_sidebar);

        _activeBtn = btnDash;
        SetActive(btnDash);
    }

    private Button NavButton(string text)
    {
        var btn = new Button
        {
            Text      = text,
            Dock      = DockStyle.Top,
            Height    = 48,
            FlatStyle = FlatStyle.Flat,
            BackColor = AppColors.Sidebar,
            ForeColor = Color.FromArgb(200, 210, 240),
            Font      = new Font("Segoe UI", 10),
            TextAlign = ContentAlignment.MiddleLeft,
            Cursor    = Cursors.Hand,
            Padding   = new Padding(14, 0, 0, 0)
        };
        btn.FlatAppearance.BorderSize = 0;
        btn.FlatAppearance.MouseOverBackColor = AppColors.SidebarHover;
        return btn;
    }

    private void SetActive(Button btn)
    {
        if (_activeBtn != null)
        {
            _activeBtn.BackColor = AppColors.Sidebar;
            _activeBtn.ForeColor = Color.FromArgb(200, 210, 240);
            _activeBtn.Font      = new Font("Segoe UI", 10);
        }
        _activeBtn = btn;
        btn.BackColor = AppColors.SidebarHover;
        btn.ForeColor = Color.White;
        btn.Font      = new Font("Segoe UI", 10, FontStyle.Bold);
    }

    // ── SHOW CHILD FORM (embedded) ─────────────────────────────────────────────
    private void ShowChild(Form form)
    {
        _currentChild?.Close();
        _currentChild?.Dispose();
        _currentChild = form;

        _contentPanel.Controls.Clear();

        form.TopLevel          = false;
        form.FormBorderStyle   = FormBorderStyle.None;
        form.Dock              = DockStyle.Fill;
        form.BackColor         = AppColors.ContentBg;

        _contentPanel.Controls.Add(form);
        form.Show();
        form.BringToFront();
    }

    // ── HOME DASHBOARD ─────────────────────────────────────────────────────────
    private void ShowHome()
    {
        _currentChild?.Close();
        _currentChild?.Dispose();
        _currentChild = null;

        _contentPanel.Controls.Clear();

        var home = new Panel { Dock = DockStyle.Fill, BackColor = AppColors.ContentBg };

        var title = new Label
        {
            Text      = $"Welcome back, {_username}! 👋",
            Font      = new Font("Segoe UI", 18, FontStyle.Bold),
            ForeColor = AppColors.TextDark,
            Location  = new Point(0, 10),
            Size      = new Size(900, 38),
            BackColor = AppColors.ContentBg
        };
        var sub = new Label
        {
            Text      = "Here's a quick overview of your rental system.",
            Font      = new Font("Segoe UI", 10),
            ForeColor = AppColors.TextLight,
            Location  = new Point(0, 50),
            Size      = new Size(900, 24),
            BackColor = AppColors.ContentBg
        };

        home.Controls.Add(title);
        home.Controls.Add(sub);

        // Stats cards row
        var cardsPanel = new FlowLayoutPanel
        {
            Location    = new Point(0, 90),
            Size        = new Size(900, 150),
            BackColor   = AppColors.ContentBg,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false
        };

        var lr = new LandlordRepository();
        var tr = new TenantRepository();
        var ar = new ApartmentRepository();
        var rr = new RentRepository();

        cardsPanel.Controls.Add(StatCard("Landlords",  lr.GetCount().ToString(), AppColors.Primary,    "🧑‍💼"));
        cardsPanel.Controls.Add(StatCard("Tenants",    tr.GetCount().ToString(), AppColors.PrimaryDark,"👥"));
        cardsPanel.Controls.Add(StatCard("Apartments", ar.GetCount().ToString(), Color.FromArgb(76,175,80),"🏢"));
        cardsPanel.Controls.Add(StatCard("Rent Collected", $"PKR {rr.GetTotalCollected():N0}", Color.FromArgb(255,152,0),"💳"));

        home.Controls.Add(cardsPanel);

        // Recent rents
        var tblLabel = new Label
        {
            Text      = "Recent Rent Transactions",
            Font      = new Font("Segoe UI", 12, FontStyle.Bold),
            ForeColor = AppColors.TextDark,
            Location  = new Point(0, 260),
            Size      = new Size(700, 28),
            BackColor = AppColors.ContentBg
        };
        home.Controls.Add(tblLabel);

        var grid = MakeGrid();
        grid.Location = new Point(0, 295);
        grid.Size     = new Size(900, 250);
        var rs = new RentService();
        var rents = rs.GetAll().Take(10).ToList();
        grid.DataSource = rents.Select(r => new
        {
            r.Id,
            Apartment = r.ApartmentName,
            Tenant    = r.TenantName,
            Amount    = $"PKR {r.Amount:N2}",
            Date      = r.Date.ToString("dd MMM yyyy")
        }).ToList();

        home.Controls.Add(grid);
        _contentPanel.Controls.Add(home);
    }

    private Panel StatCard(string label, string value, Color color, string icon)
    {
        var card = new Panel
        {
            Size      = new Size(200, 120),
            Margin    = new Padding(0, 0, 16, 0),
            BackColor = Color.White
        };
        card.Paint += (s, e) =>
        {
            var g = e.Graphics;
            using var brush = new SolidBrush(color);
            g.FillRectangle(brush, 0, 0, 6, card.Height);
            using var pen = new Pen(AppColors.Border, 1);
            g.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
        };

        var lblIcon = new Label
        {
            Text      = icon,
            Font      = new Font("Segoe UI Emoji", 22),
            Location  = new Point(14, 14),
            Size      = new Size(46, 46),
            BackColor = Color.Transparent
        };
        var lblVal = new Label
        {
            Text      = value,
            Font      = new Font("Segoe UI", 16, FontStyle.Bold),
            ForeColor = color,
            Location  = new Point(14, 58),
            Size      = new Size(180, 28),
            BackColor = Color.Transparent
        };
        var lblLbl = new Label
        {
            Text      = label,
            Font      = new Font("Segoe UI", 9),
            ForeColor = AppColors.TextLight,
            Location  = new Point(14, 88),
            Size      = new Size(180, 20),
            BackColor = Color.Transparent
        };
        card.Controls.AddRange(new Control[] { lblIcon, lblVal, lblLbl });
        return card;
    }

    public static DataGridView MakeGrid()
    {
        var grid = new DataGridView
        {
            AllowUserToAddRows    = false,
            AllowUserToDeleteRows = false,
            ReadOnly              = true,
            SelectionMode         = DataGridViewSelectionMode.FullRowSelect,
            BorderStyle           = BorderStyle.None,
            BackgroundColor       = Color.White,
            RowHeadersVisible     = false,
            AutoSizeColumnsMode   = DataGridViewAutoSizeColumnsMode.Fill,
            Font                  = new Font("Segoe UI", 9.5f),
            CellBorderStyle       = DataGridViewCellBorderStyle.SingleHorizontal,
            GridColor             = AppColors.Border,
            ColumnHeadersHeight   = 38,
            RowTemplate           = { Height = 34 }
        };
        grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = AppColors.GridHeader,
            ForeColor = Color.White,
            Font      = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Alignment = DataGridViewContentAlignment.MiddleCenter,
            Padding   = new Padding(4)
        };
        grid.DefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor         = Color.White,
            ForeColor         = AppColors.TextDark,
            SelectionBackColor= Color.FromArgb(232, 236, 255),
            SelectionForeColor= AppColors.TextDark,
            Padding           = new Padding(4)
        };
        grid.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor          = Color.FromArgb(245, 247, 255),
            SelectionBackColor = Color.FromArgb(232, 236, 255),
            SelectionForeColor = AppColors.TextDark
        };
        return grid;
    }
}
