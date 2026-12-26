namespace Library16;

// маленькое окно ввода: номер билета читателя или пароль сотрудника
public class LoginForm : Form
{
    private readonly TextBox tbValue = new() { Bounds = new(20, 20, 300, 27) };
    public string Value => tbValue.Text.Trim();

    public LoginForm(string title, string hint, bool secret = false)
    {
        Text = title;
        ClientSize = new Size(340, 140);
        StartPosition = FormStartPosition.CenterParent;
        tbValue.PlaceholderText = hint;
        tbValue.UseSystemPasswordChar = secret;
        if (!secret)
            tbValue.KeyPress += (_, e) => e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        var btnOk = new Button { Text = "Войти", Bounds = new(20, 62, 300, 60) };
        btnOk.Click += (_, _) => { if (Value != "") DialogResult = DialogResult.OK; };
        Controls.AddRange(new Control[] { tbValue, btnOk });
        AcceptButton = btnOk;
        KeyPreview = true;
        KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) Close(); };
    }
}
