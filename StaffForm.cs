namespace Library16;

public class StaffForm : Form
{
    private readonly LibraryController controller;
    private readonly TextBox tbCode = Field("Код книги", 56), tbCard = Field("Номер читательского билета", 100);
    private readonly Label lblResult = new() { Dock = DockStyle.Bottom, Height = 58, TextAlign = ContentAlignment.MiddleCenter };
    private static TextBox Field(string hint, int y) => new() { PlaceholderText = hint, Bounds = new(24, y, 412, 32), Font = new Font("Segoe UI", 11) };

    public StaffForm(LibraryController controller)
    {
        this.controller = controller;
        Text = "Рабочее место сотрудника";
        ClientSize = new Size(460, 278);
        BackColor = Color.FromArgb(239, 245, 250);
        StartPosition = FormStartPosition.CenterParent;
        var heading = new Label { Text = "Операции с книгами", Bounds = new(24, 8, 412, 40), Font = new Font("Segoe UI", 15, FontStyle.Bold), ForeColor = Color.FromArgb(36, 75, 110) };
        var btnIssue = new Button { Text = "Выдать книгу", Bounds = new(24, 152, 195, 54), BackColor = Color.FromArgb(40, 125, 165), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
        var btnReturn = new Button { Text = "Принять возврат", Bounds = new(241, 152, 195, 54), BackColor = Color.FromArgb(55, 145, 115), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
        btnIssue.Click += (_, _) => lblResult.Text = controller.Issue(tbCode.Text.Trim(), tbCard.Text.Trim());
        btnReturn.Click += (_, _) => lblResult.Text = controller.Return(tbCode.Text.Trim(), tbCard.Text.Trim());
        Controls.AddRange(new Control[] { heading, tbCode, tbCard, btnIssue, btnReturn, lblResult });
    }
}
