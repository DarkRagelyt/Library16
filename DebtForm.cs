namespace Library16;

public class DebtForm : Form
{
    public DebtForm(LibraryController controller)
    {
        Text = "Задолженность читателя";
        ClientSize = new Size(420, 170);
        StartPosition = FormStartPosition.CenterParent;
        var tbCard = new TextBox { Bounds = new(20, 20, 200, 30), PlaceholderText = "Номер билета" };
        var btnCheck = new Button { Text = "Проверить", Bounds = new(240, 15, 150, 60) };
        var lblResult = new Label { Bounds = new(20, 90, 380, 60) };
        btnCheck.Click += (_, _) => lblResult.Text = controller.Debt(tbCard.Text.Trim());
        Controls.AddRange(new Control[] { tbCard, btnCheck, lblResult });
        AcceptButton = btnCheck;
        KeyPreview = true;
        KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) Close(); };
    }
}
