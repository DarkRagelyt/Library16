namespace Library16;

public class AdminForm : Form
{
    private readonly LibraryController controller;
    private readonly TextBox tbCode = Field("Уникальный код книги"),
        tbAuthor = Field("Автор"),
        tbTitle = Field("Название книги"),
        tbCopies = Field("Количество экземпляров"),
        tbNote = Field("Краткая аннотация");
    private readonly Label lblResult = new() { Dock = DockStyle.Bottom, Height = 44, TextAlign = ContentAlignment.MiddleCenter, ForeColor = Color.FromArgb(35, 100, 75) };

    private static TextBox Field(string hint) => new()
    {
        PlaceholderText = hint, Dock = DockStyle.Top, Height = 38, Font = new Font("Segoe UI", 11),
        BorderStyle = BorderStyle.FixedSingle, Margin = new Padding(0, 7, 0, 7)
    };

    public AdminForm(LibraryController controller)
    {
        this.controller = controller;
        Text = "Панель администратора";
        ClientSize = new Size(490, 390);
        MinimumSize = new Size(490, 390);
        BackColor = Color.FromArgb(239, 245, 250);
        StartPosition = FormStartPosition.CenterParent;
        var heading = new Label { Text = "Добавление новой книги", Dock = DockStyle.Top, Height = 54, TextAlign = ContentAlignment.MiddleLeft, Font = new Font("Segoe UI", 17, FontStyle.Bold), ForeColor = Color.FromArgb(36, 75, 110), Padding = new Padding(18, 0, 0, 0) };
        var fields = new Panel { Dock = DockStyle.Fill, Padding = new Padding(22, 8, 22, 4) };
        fields.Controls.Add(tbNote); fields.Controls.Add(tbCopies); fields.Controls.Add(tbTitle); fields.Controls.Add(tbAuthor); fields.Controls.Add(tbCode);
        var btnAdd = new Button { Text = "Добавить книгу в каталог", Dock = DockStyle.Bottom, Height = 52, BackColor = Color.FromArgb(40, 125, 165), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 11, FontStyle.Bold) };
        btnAdd.Click += AddBook;
        Controls.Add(fields); Controls.Add(lblResult); Controls.Add(btnAdd); Controls.Add(heading);
        AcceptButton = btnAdd;
    }

    private void AddBook(object? sender, EventArgs e)
    {
        if (!int.TryParse(tbCopies.Text, out int copies) || copies < 0)
        {
            lblResult.Text = "Укажите количество экземпляров (0 или больше).";
            return;
        }
        bool added = controller.AddBook(tbCode.Text.Trim(), tbAuthor.Text.Trim(), tbTitle.Text.Trim(), copies, tbNote.Text.Trim());
        lblResult.Text = added ? "Книга добавлена и сохранена в каталоге." : "Проверьте поля: код должен быть уникальным.";
        if (added) { tbCode.Clear(); tbAuthor.Clear(); tbTitle.Clear(); tbCopies.Clear(); tbNote.Clear(); }
    }
}
