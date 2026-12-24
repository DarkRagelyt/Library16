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

    private void btnStaff_Click(object? sender, EventArgs e)
    {
        using var password = new LoginForm("Вход для сотрудника", "Пароль", true);
        if (password.ShowDialog(this) != DialogResult.OK) return;
        if (password.Value != "1234") { Report("Неверный пароль"); audio.PlayError(); return; }
        using var window = new StaffForm(controller);
        window.ShowDialog(this);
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
