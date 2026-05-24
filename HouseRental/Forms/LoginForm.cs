using HouseRental.Services;

namespace HouseRental.Forms;

public partial class LoginForm : Form
{
    private readonly UserService _svc = new();

    public LoginForm()
    {
        InitializeComponent();
        _btnLogin.Click  += BtnLogin_Click;
        _btnSignup.Click += (_, __) => { using var f = new SignupForm(); f.ShowDialog(this); };
        _card.Paint += (_, e) =>
        {
            using var pen = new Pen(Color.FromArgb(222, 226, 230));
            e.Graphics.DrawRectangle(pen, 0, 0, _card.Width - 1, _card.Height - 1);
        };
    }

    private void BtnLogin_Click(object? s, EventArgs e)
    {
        _lblErr.Text = "";
        string u = _txtUser.Text.Trim();
        string p = _txtPass.Text;
        if (string.IsNullOrEmpty(u) || string.IsNullOrEmpty(p))
        {
            _lblErr.Text = "⚠ Please enter username and password.";
            return;
        }
        if (_svc.Login(u, p))
        {
            Hide();
            new MainDashboard(u).ShowDialog();
            Show();
            _txtUser.Clear();
            _txtPass.Clear();
        }
        else
        {
            _lblErr.Text = "⚠ Invalid username or password.";
        }
    }
}
