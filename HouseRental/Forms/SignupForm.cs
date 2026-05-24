using HouseRental.Services;

namespace HouseRental.Forms;

public partial class SignupForm : Form
{
    private readonly UserService _svc = new();

    public SignupForm()
    {
        InitializeComponent();
        _btnReg.Click += (_, __) =>
        {
            var (ok, msg) = _svc.Register(_txtUser.Text.Trim(), _txtPass.Text, _txtConfirm.Text);
            _lblMsg.ForeColor = ok ? Color.FromArgb(76, 175, 80) : Color.FromArgb(244, 67, 54);
            _lblMsg.Text      = (ok ? "✔ " : "⚠ ") + msg;
            if (ok) { MessageBox.Show(msg, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information); Close(); }
        };
        _card.Paint += (_, e) =>
        {
            using var pen = new Pen(Color.FromArgb(222, 226, 230));
            e.Graphics.DrawRectangle(pen, 0, 0, _card.Width - 1, _card.Height - 1);
        };
    }
}
