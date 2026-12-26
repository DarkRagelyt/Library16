namespace Library16;

public partial class MainForm : Form
{
    private int blinks;
    private string card = "";
    private readonly LibraryController controller = new();
    private readonly AudioNotifier audio = new();
    private readonly AnimationManager animation;
    private readonly DocViewer viewer;

    public MainForm()
    {
        InitializeComponent();
        ApplyTheme();
        animation = new AnimationManager(picHint, tmrAnimation);
        viewer = new DocViewer(rtfDoc);
        Shown += (_, _) => { audio.PlayWelcome(); Login(); };
    }

    private void Login()
    {
        using var window = new LoginForm("Вход читателя", "Номер читательского билета");
        if (window.ShowDialog(this) != DialogResult.OK) { Close(); return; }
        card = window.Value;
    }

    // кнопка администратора: только добавление книг
    private void btnStaff_Click(object? sender, EventArgs e)
    {
        using var password = new LoginForm("Вход администратора", "Пароль", true);
        if (password.ShowDialog(this) != DialogResult.OK) return;
        if (password.Value != "1234") { Report("Неверный пароль администратора"); audio.PlayError(); return; }
        using var window = new AdminForm(controller);
        window.ShowDialog(this);
    }

    private void btnEmployee_Click(object? sender, EventArgs e)
    {
        using var password = new LoginForm("Вход сотрудника", "Пароль", true);
        if (password.ShowDialog(this) != DialogResult.OK) return;
        if (password.Value != "1234") { Report("Неверный пароль сотрудника"); audio.PlayError(); return; }
        using var window = new StaffForm(controller);
        window.ShowDialog(this);
    }

    private void ApplyTheme()
    {
        BackColor = Color.FromArgb(235, 243, 249);
        ForeColor = Color.FromArgb(35, 54, 72);
        lblStatus.BackColor = Color.FromArgb(35, 78, 112);
        lblStatus.ForeColor = Color.White;
        lblStatus.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        lblStatus.TextAlign = ContentAlignment.MiddleLeft;
        lblStatus.Padding = new Padding(10, 0, 0, 0);
        tbCode.BackColor = Color.White;
        tbCode.ForeColor = Color.FromArgb(35, 54, 72);
        lbItems.BackColor = Color.White;
        lbItems.ForeColor = Color.FromArgb(35, 54, 72);
        lbItems.BorderStyle = BorderStyle.FixedSingle;
        lblTotal.ForeColor = Color.FromArgb(36, 75, 110);
        lblTotal.Font = new Font("Segoe UI", 16, FontStyle.Bold);
        picHint.BackColor = Color.FromArgb(218, 231, 241);
        rtfDoc.BackColor = Color.FromArgb(248, 251, 253);
        rtfDoc.ForeColor = Color.FromArgb(45, 65, 82);
        StyleButton(btnSearch, Color.FromArgb(40, 125, 165));
        StyleButton(btnBook, Color.FromArgb(55, 145, 115));
        StyleButton(btnRemove, Color.FromArgb(190, 105, 75));
        StyleButton(btnDebt, Color.FromArgb(92, 111, 160));
        StyleButton(btnHelp, Color.FromArgb(105, 125, 145));
        StyleButton(btnStaff, Color.FromArgb(126, 91, 155));
        btnStaff.Text = "Администратор";
        StyleButton(btnEmployee, Color.FromArgb(70, 120, 145));
        pnlButtons.BackColor = Color.FromArgb(235, 243, 249);
    }

    private static void StyleButton(Button button, Color color)
    {
        button.BackColor = color;
        button.ForeColor = Color.White;
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
        button.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        button.Cursor = Cursors.Hand;
    }

    private void btnSearch_Click(object? sender, EventArgs e)
    {
        if (tbCode.Text == "") { viewer.Show(controller.CatalogText()); Report("Весь каталог"); return; }
        var book = controller.Search(tbCode.Text);
        if (book == null) { Report("Книга не найдена"); audio.PlayError(); return; }
        int free = controller.Available(book);
        var status = free > 0 ? $"В наличии: {free}" : "Нет в наличии";
        viewer.Show($"{book.Title}\n{book.Author}\n{status}\n\n{book.Note}");
        tbCode.Clear();
        if (free == 0) { Report($"«{book.Title}»: нет в наличии"); audio.PlayError(); return; }
        if (!controller.Reservation.Add(book)) { Report("Эта книга уже в списке"); return; }
        animation.Start();
        audio.PlayBeep();
        UpdateView();
        Report("Книга добавлена в список");
    }

    private void btnBook_Click(object? sender, EventArgs e)
    {
        var message = controller.Confirm(card, out bool ok);
        Report(message);
        if (!ok) { audio.PlayError(); return; }
        UpdateView();
        blinks = 0;
        tmrBlink.Start();
        audio.PlayWelcome();
    }

    private void btnRemove_Click(object? sender, EventArgs e)
    {
        controller.Remove(lbItems.SelectedIndex);
        UpdateView();
    }

    private void btnDebt_Click(object? sender, EventArgs e)
    {
        using var window = new DebtForm(controller, card);
        if (window.ShowDialog(this) != DialogResult.Abort) return;
        controller.Reservation.Items.Clear();
        animation.Stop();
        picHint.Image = null;
        viewer.Close();
        tbCode.Clear();
        UpdateView();
        Report("Введите код книги и нажмите Enter");
        Login();
    }

    private void btnHelp_Click(object? sender, EventArgs e)
    {
        if (viewer.Current == "instruction.txt") viewer.Close();
        else viewer.ShowFile("instruction.txt");
    }

    private void tbCode_KeyPress(object? sender, KeyPressEventArgs e) =>
        e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);

    private void MainForm_KeyDown(object? sender, KeyEventArgs e)
    {
        switch (e.KeyCode)
        {
            case Keys.Enter: btnSearch_Click(sender, e); break;
            case Keys.Delete: btnRemove_Click(sender, e); break;
            case Keys.F1: btnHelp_Click(sender, e); break;
            case Keys.F3: viewer.ShowFile("rules.txt"); break;
            case Keys.F2: btnBook_Click(sender, e); break;
            case Keys.Escape: viewer.Close(); tbCode.Clear(); animation.Stop(); break;
            default: return;
        }
        e.Handled = e.SuppressKeyPress = true;
    }

    private void tmrAnimation_Tick(object? sender, EventArgs e) => animation.NextFrame();

    private void tmrBlink_Tick(object? sender, EventArgs e)
    {
        lblStatus.Visible = !lblStatus.Visible;
        if (++blinks >= 6) tmrBlink.Stop();
    }

    private void Report(string text) => lblStatus.Text = text;

    private void UpdateView()
    {
        lbItems.DataSource = null;
        lbItems.DataSource = controller.Reservation.Items.ToList();
        lblTotal.Text = $"Книг в брони: {controller.Reservation.Items.Count}";
    }
}
