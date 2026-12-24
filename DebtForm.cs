namespace Library16;

public class DebtForm : Form
{
    public DebtForm(LibraryController controller, string card)
    {
        Text = "Мой профиль";
        ClientSize = new Size(560, 320);
        MinimumSize = new Size(420, 260);
        StartPosition = FormStartPosition.CenterParent;
        var lblCard = new Label { Text = $"Читательский билет № {card}", Dock = DockStyle.Top, Height = 40, Font = new Font("Segoe UI", 14) };
        var tbBooks = new TextBox { Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical, Dock = DockStyle.Fill, Text = controller.Profile(card) };
        var btnExit = new Button { Text = "Выйти из билета", Dock = DockStyle.Bottom, Height = 60, DialogResult = DialogResult.Abort };
        Controls.AddRange(new Control[] { tbBooks, lblCard, btnExit });
        KeyPreview = true;
        KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) Close(); };
    }
}
