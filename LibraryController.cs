namespace Library16;

public class LibraryController
{
    public BookCatalog Catalog { get; } = new();
    public Reservation Reservation { get; } = new();

    public Book? Search(string code) => Catalog.Find(code.Trim());

    public void Remove(int index)
    {
        if (index >= 0 && index < Reservation.Items.Count) Reservation.Items.RemoveAt(index);
    }

    public bool Confirm()
    {
        if (Reservation.Items.Count == 0) return false;
        Reservation.Items.Clear();
        return true;
    }

    // учебные данные: долг есть только у билета 7
    public string Debt(string card) =>
        card == "7" ? "Не сдана книга «Евгений Онегин», просрочка 5 дней." : "Задолженности нет.";
}
