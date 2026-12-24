namespace Library16;

public class StaffForm : Form
{
    private readonly LibraryController controller;
    private readonly TextBox tbCode = Field("Код книги", 20), tbCard = Field("Номер билета", 55),
        tbAuthor = Field("Автор (новая книга)", 90), tbTitle = Field("Название (новая книга)", 125);
    private readonly Label lblResult = new() { Bounds = new(20, 240, 440, 30) };

    private static TextBox Field(string hint, int y) => new() { PlaceholderText = hint, Bounds = new(20, y, 440, 27) };

    public StaffForm(LibraryController controller)
    {
        this.controller = controller;
        Text = "Окно сотрудника";
        ClientSize = new Size(480, 280);
        StartPosition = FormStartPosition.CenterParent;
        var btnIssue = new Button { Text = "Выдать", Bounds = new(20, 165, 135, 60) };
        var btnReturn = new Button { Text = "Принять", Bounds = new(170, 165, 135, 60) };
        var btnAdd = new Button { Text = "Добавить книгу", Bounds = new(320, 165, 140, 60) };
        btnIssue.Click += btnIssue_Click;
        btnReturn.Click += btnReturn_Click;
        btnAdd.Click += btnAdd_Click;
        Controls.AddRange(new Control[] { tbCode, tbCard, tbAuthor, tbTitle, btnIssue, btnReturn, btnAdd, lblResult });
        KeyPreview = true;
        KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) Close(); };
    }

    private void btnIssue_Click(object? sender, EventArgs e) =>
        lblResult.Text = controller.Issue(tbCode.Text.Trim(), tbCard.Text.Trim());

    private void btnReturn_Click(object? sender, EventArgs e) =>
        lblResult.Text = controller.Return(tbCode.Text.Trim(), tbCard.Text.Trim());

    private void btnAdd_Click(object? sender, EventArgs e) =>
        lblResult.Text = controller.AddBook(tbCode.Text.Trim(), tbAuthor.Text.Trim(), tbTitle.Text.Trim()) ? "Книга добавлена в каталог" : "Заполните поля; код должен быть новым";
}
