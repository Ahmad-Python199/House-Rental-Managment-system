namespace HouseRental.Forms;

partial class LoginForm
{
    private System.ComponentModel.IContainer? components = null;
    protected override void Dispose(bool disposing) { if (disposing && components != null) components.Dispose(); base.Dispose(disposing); }

    private void InitializeComponent()
    {
        _card     = new Panel();
        _icon     = new Label();
        _title    = new Label();
        _sub      = new Label();
        _divider  = new Panel();
        _lblUser  = new Label();
        _txtUser  = new TextBox();
        _lblPass  = new Label();
        _txtPass  = new TextBox();
        _lblErr   = new Label();
        _btnLogin  = new Button();
        _lblOr    = new Label();
        _btnSignup = new Button();
        SuspendLayout();

        // Form
        AutoScaleMode   = AutoScaleMode.Font;
        ClientSize      = new Size(464, 620);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox     = false;
        StartPosition   = FormStartPosition.CenterScreen;
        Text            = "House Rental — Login";
        BackColor       = Color.FromArgb(240, 244, 255);
        Font            = new Font("Segoe UI", 10F);

        // Card
        _card.BackColor = Color.White; _card.Location = new Point(60, 56); _card.Name = "card"; _card.Size = new Size(360, 510); _card.TabStop = false;

        // Icon
        _icon.AutoSize = false; _icon.BackColor = Color.White; _icon.Font = new Font("Segoe UI Emoji", 30F);
        _icon.Location = new Point(0, 20); _icon.Name = "icon"; _icon.Size = new Size(360, 50); _icon.Text = "🏠"; _icon.TextAlign = ContentAlignment.MiddleCenter;

        // Title
        _title.AutoSize = false; _title.BackColor = Color.White; _title.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        _title.ForeColor = Color.FromArgb(29, 43, 78); _title.Location = new Point(0, 78); _title.Name = "titleLbl";
        _title.Size = new Size(360, 32); _title.Text = "House Rental System"; _title.TextAlign = ContentAlignment.MiddleCenter;

        // Subtitle
        _sub.AutoSize = false; _sub.BackColor = Color.White; _sub.Font = new Font("Segoe UI", 10F);
        _sub.ForeColor = Color.FromArgb(108, 117, 125); _sub.Location = new Point(0, 114); _sub.Name = "subLbl";
        _sub.Size = new Size(360, 24); _sub.Text = "Sign in to your account"; _sub.TextAlign = ContentAlignment.MiddleCenter;

        // Divider
        _divider.BackColor = Color.FromArgb(222, 226, 230); _divider.Location = new Point(30, 148); _divider.Name = "divider"; _divider.Size = new Size(300, 1); _divider.TabStop = false;

        // Username Label
        _lblUser.AutoSize = false; _lblUser.BackColor = Color.White; _lblUser.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblUser.ForeColor = Color.FromArgb(43, 45, 66); _lblUser.Location = new Point(30, 162); _lblUser.Name = "lblUser"; _lblUser.Size = new Size(300, 26); _lblUser.Text = "Username";

        // Username TextBox
        _txtUser.BackColor = Color.White; _txtUser.BorderStyle = BorderStyle.FixedSingle; _txtUser.Font = new Font("Segoe UI", 11F);
        _txtUser.ForeColor = Color.FromArgb(43, 45, 66); _txtUser.Location = new Point(30, 194); _txtUser.Name = "txtUser"; _txtUser.Size = new Size(300, 26); _txtUser.TabIndex = 0;

        // Password Label
        _lblPass.AutoSize = false; _lblPass.BackColor = Color.White; _lblPass.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblPass.ForeColor = Color.FromArgb(43, 45, 66); _lblPass.Location = new Point(30, 246); _lblPass.Name = "lblPass"; _lblPass.Size = new Size(300, 26); _lblPass.Text = "Password";

        // Password TextBox
        _txtPass.BackColor = Color.White; _txtPass.BorderStyle = BorderStyle.FixedSingle; _txtPass.Font = new Font("Segoe UI", 11F);
        _txtPass.ForeColor = Color.FromArgb(43, 45, 66); _txtPass.Location = new Point(30, 278); _txtPass.Name = "txtPass";
        _txtPass.Size = new Size(300, 26); _txtPass.TabIndex = 1; _txtPass.UseSystemPasswordChar = true;

        // Error Label
        _lblErr.AutoSize = false; _lblErr.BackColor = Color.White; _lblErr.Font = new Font("Segoe UI", 9F);
        _lblErr.ForeColor = Color.FromArgb(244, 67, 54); _lblErr.Location = new Point(30, 326); _lblErr.Name = "lblErr"; _lblErr.Size = new Size(300, 22);

        // Login Button
        _btnLogin.BackColor = Color.FromArgb(67, 97, 238); _btnLogin.Cursor = Cursors.Hand; _btnLogin.FlatStyle = FlatStyle.Flat;
        _btnLogin.FlatAppearance.BorderSize = 0; _btnLogin.Font = new Font("Segoe UI", 10F, FontStyle.Bold); _btnLogin.ForeColor = Color.White;
        _btnLogin.Location = new Point(30, 354); _btnLogin.Name = "btnLogin"; _btnLogin.Size = new Size(300, 42); _btnLogin.TabIndex = 2; _btnLogin.Text = "LOGIN";

        // Or Label
        _lblOr.AutoSize = false; _lblOr.BackColor = Color.White; _lblOr.Font = new Font("Segoe UI", 8.5F);
        _lblOr.ForeColor = Color.FromArgb(108, 117, 125); _lblOr.Location = new Point(0, 412); _lblOr.Name = "lblOr";
        _lblOr.Size = new Size(360, 22); _lblOr.Text = "— Don't have an account? —"; _lblOr.TextAlign = ContentAlignment.MiddleCenter;

        // Signup Button
        _btnSignup.BackColor = Color.FromArgb(29, 43, 78); _btnSignup.Cursor = Cursors.Hand; _btnSignup.FlatStyle = FlatStyle.Flat;
        _btnSignup.FlatAppearance.BorderSize = 0; _btnSignup.Font = new Font("Segoe UI", 10F, FontStyle.Bold); _btnSignup.ForeColor = Color.White;
        _btnSignup.Location = new Point(30, 440); _btnSignup.Name = "btnSignup"; _btnSignup.Size = new Size(300, 42); _btnSignup.TabIndex = 3; _btnSignup.Text = "CREATE ACCOUNT";

        // Hierarchy
        _card.Controls.AddRange(new Control[] { _icon, _title, _sub, _divider, _lblUser, _txtUser, _lblPass, _txtPass, _lblErr, _btnLogin, _lblOr, _btnSignup });
        Controls.Add(_card);
        AcceptButton = _btnLogin;
        ResumeLayout(false);
    }

    // Field declarations
    private Panel   _card = null!;
    private Label   _icon = null!, _title = null!, _sub = null!, _lblUser = null!, _lblPass = null!, _lblErr = null!, _lblOr = null!;
    private Panel   _divider = null!;
    private TextBox _txtUser = null!, _txtPass = null!;
    private Button  _btnLogin = null!, _btnSignup = null!;
}
