namespace HouseRental.Forms;

partial class SignupForm
{
    private System.ComponentModel.IContainer? components = null;
    protected override void Dispose(bool disposing) { if (disposing && components != null) components.Dispose(); base.Dispose(disposing); }

    private void InitializeComponent()
    {
        _card       = new Panel();
        _title      = new Label();
        _divider    = new Panel();
        _lblUser    = new Label();
        _txtUser    = new TextBox();
        _lblPass    = new Label();
        _txtPass    = new TextBox();
        _lblConfirm = new Label();
        _txtConfirm = new TextBox();
        _lblMsg     = new Label();
        _btnReg     = new Button();
        SuspendLayout();

        // Form
        AutoScaleMode   = AutoScaleMode.Font;
        ClientSize      = new Size(424, 510);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox     = false;
        StartPosition   = FormStartPosition.CenterParent;
        Text            = "Create Account";
        BackColor       = Color.FromArgb(240, 244, 255);
        Font            = new Font("Segoe UI", 10F);

        // Card
        _card.BackColor = Color.White; _card.Location = new Point(40, 40); _card.Name = "card"; _card.Size = new Size(360, 434); _card.TabStop = false;

        // Title
        _title.AutoSize = false; _title.BackColor = Color.White; _title.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        _title.ForeColor = Color.FromArgb(29, 43, 78); _title.Location = new Point(0, 22); _title.Name = "titleLbl";
        _title.Size = new Size(360, 32); _title.Text = "Create New Account"; _title.TextAlign = ContentAlignment.MiddleCenter;

        // Divider
        _divider.BackColor = Color.FromArgb(222, 226, 230); _divider.Location = new Point(30, 64); _divider.Name = "divider"; _divider.Size = new Size(300, 1); _divider.TabStop = false;

        // Username Label
        _lblUser.AutoSize = false; _lblUser.BackColor = Color.White; _lblUser.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblUser.ForeColor = Color.FromArgb(43, 45, 66); _lblUser.Location = new Point(30, 78); _lblUser.Name = "lblUser"; _lblUser.Size = new Size(300, 26); _lblUser.Text = "Username";

        // Username TextBox
        _txtUser.BackColor = Color.White; _txtUser.BorderStyle = BorderStyle.FixedSingle; _txtUser.Font = new Font("Segoe UI", 11F);
        _txtUser.ForeColor = Color.FromArgb(43, 45, 66); _txtUser.Location = new Point(30, 110); _txtUser.Name = "txtUser"; _txtUser.Size = new Size(300, 26); _txtUser.TabIndex = 0;

        // Password Label
        _lblPass.AutoSize = false; _lblPass.BackColor = Color.White; _lblPass.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblPass.ForeColor = Color.FromArgb(43, 45, 66); _lblPass.Location = new Point(30, 162); _lblPass.Name = "lblPass"; _lblPass.Size = new Size(300, 26); _lblPass.Text = "Password";

        // Password TextBox
        _txtPass.BackColor = Color.White; _txtPass.BorderStyle = BorderStyle.FixedSingle; _txtPass.Font = new Font("Segoe UI", 11F);
        _txtPass.ForeColor = Color.FromArgb(43, 45, 66); _txtPass.Location = new Point(30, 194); _txtPass.Name = "txtPass";
        _txtPass.Size = new Size(300, 26); _txtPass.TabIndex = 1; _txtPass.UseSystemPasswordChar = true;

        // Confirm Label
        _lblConfirm.AutoSize = false; _lblConfirm.BackColor = Color.White; _lblConfirm.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblConfirm.ForeColor = Color.FromArgb(43, 45, 66); _lblConfirm.Location = new Point(30, 246); _lblConfirm.Name = "lblConfirm"; _lblConfirm.Size = new Size(300, 26); _lblConfirm.Text = "Confirm Password";

        // Confirm TextBox
        _txtConfirm.BackColor = Color.White; _txtConfirm.BorderStyle = BorderStyle.FixedSingle; _txtConfirm.Font = new Font("Segoe UI", 11F);
        _txtConfirm.ForeColor = Color.FromArgb(43, 45, 66); _txtConfirm.Location = new Point(30, 278); _txtConfirm.Name = "txtConfirm";
        _txtConfirm.Size = new Size(300, 26); _txtConfirm.TabIndex = 2; _txtConfirm.UseSystemPasswordChar = true;

        // Message Label
        _lblMsg.AutoSize = false; _lblMsg.BackColor = Color.White; _lblMsg.Font = new Font("Segoe UI", 9F);
        _lblMsg.Location = new Point(30, 322); _lblMsg.Name = "lblMsg"; _lblMsg.Size = new Size(300, 22);

        // Register Button
        _btnReg.BackColor = Color.FromArgb(67, 97, 238); _btnReg.Cursor = Cursors.Hand; _btnReg.FlatStyle = FlatStyle.Flat;
        _btnReg.FlatAppearance.BorderSize = 0; _btnReg.Font = new Font("Segoe UI", 10F, FontStyle.Bold); _btnReg.ForeColor = Color.White;
        _btnReg.Location = new Point(30, 352); _btnReg.Name = "btnReg"; _btnReg.Size = new Size(300, 42); _btnReg.TabIndex = 3; _btnReg.Text = "REGISTER";

        // Hierarchy
        _card.Controls.AddRange(new Control[] { _title, _divider, _lblUser, _txtUser, _lblPass, _txtPass, _lblConfirm, _txtConfirm, _lblMsg, _btnReg });
        Controls.Add(_card);
        AcceptButton = _btnReg;
        ResumeLayout(false);
    }

    private Panel   _card = null!;
    private Label   _title = null!, _lblUser = null!, _lblPass = null!, _lblConfirm = null!, _lblMsg = null!;
    private Panel   _divider = null!;
    private TextBox _txtUser = null!, _txtPass = null!, _txtConfirm = null!;
    private Button  _btnReg = null!;
}
