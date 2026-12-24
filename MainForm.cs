namespace Library16;

public class MainForm : Form
{
    private readonly ListBox lbItems = new() { Bounds = new(20, 110, 480, 250) };
    private readonly TextBox tbCode = new() { Bounds = new(20, 60, 200, 30), PlaceholderText = "Код книги" };
    private readonly Label lblTotal = new() { Bounds = new(20, 370, 480, 40), Font = new Font("Segoe UI", 18), Text = "Книг в брони: 0" };
    private readonly Label lblStatus = new() { Bounds = new(20, 15, 850, 30), Text = "Введите код книги (101–104) и нажмите Enter" };
    private readonly Button btnSearch = Make("Найти", 20), btnBook = Make("Забронировать", 190),
        btnRemove = Make("Удалить", 360), btnDebt = Make("Задолженность", 530), btnHelp = Make("Справка", 700);
    private readonly PictureBox picHint = new() { Bounds = new(520, 60, 350, 160) };
    private readonly RichTextBox rtfDoc = new() { Bounds = new(520, 230, 350, 180), ReadOnly = true, Visible = false };
    private readonly System.Windows.Forms.Timer tmrAnimation = new() { Interval = 300 };

    private readonly System.Windows.Forms.Timer tmrBlink = new() { Interval = 300 };
    private int blinks;

    private readonly LibraryController controller = new();
    private readonly AudioNotifier audio = new();
    private readonly AnimationManager animation;
    private readonly DocViewer viewer;

    private static Button Make(string text, int x) => new() { Text = text, Bounds = new(x, 430, 160, 65) };

    public MainForm()
    {
        Text = "Городская библиотека им. Пушкина";
        ClientSize = new Size(890, 515);
        Font = new Font("Segoe UI", 11);
        KeyPreview = true;
        Controls.AddRange(new Control[] { lblStatus, tbCode, lbItems, lblTotal, picHint, rtfDoc,
            btnSearch, btnBook, btnRemove, btnDebt, btnHelp });
        animation = new AnimationManager(picHint, tmrAnimation);
        viewer = new DocViewer(rtfDoc);

        btnSearch.Click += btnSearch_Click;
        btnBook.Click += btnBook_Click;
        btnRemove.Click += btnRemove_Click;
        btnDebt.Click += btnDebt_Click;
        btnHelp.Click += btnHelp_Click;
        tbCode.KeyPress += tbCode_KeyPress;
        KeyDown += MainForm_KeyDown;
        tmrAnimation.Tick += tmrAnimation_Tick;
        tmrBlink.Tick += tmrBlink_Tick;
    }

    private void btnSearch_Click(object? sender, EventArgs e)
    {
        var book = controller.Search(tbCode.Text);
        if (book == null) { Report("Книга не найдена"); audio.PlayError(); return; }
        controller.Reservation.Add(book);
        viewer.Show($"{book.Title}\n{book.Author}\n\n{book.Note}");
        tbCode.Clear();
        animation.Start();
        audio.PlayBeep();
        UpdateView();
        Report("Книга добавлена в список");
    }

    private void btnBook_Click(object? sender, EventArgs e)
    {
        if (!controller.Confirm()) { Report("Список пуст"); audio.PlayError(); return; }
        UpdateView();
        Report("Бронь подтверждена");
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
        using var window = new DebtForm(controller);
        window.ShowDialog(this);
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
