using System.Text.Json;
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

    // брони и выдачи сохраняются в файл, поэтому сроки действуют и после перезапуска
    private static readonly string DataFile = Path.Combine(AppContext.BaseDirectory, "loans.json");
    private readonly List<Loan> loans = Load();

    private static List<Loan> Load()
    {
        if (File.Exists(DataFile))
            return JsonSerializer.Deserialize<List<Loan>>(File.ReadAllText(DataFile)) ?? new();
        return new() { new("105", "7", DateTime.Today.AddDays(-5), true) };
    }

    private void Save() => File.WriteAllText(DataFile, JsonSerializer.Serialize(loans));

    // неполученная бронь сгорает после срока
    private void Clean() => loans.RemoveAll(l => !l.Issued && l.Until < DateTime.Today);

    public int Available(Book book)
    {
        Clean();
        return Math.Max(0, book.Copies - loans.Count(l => l.Code == book.Code));
    }

    private bool Has(string code, string card) => loans.Any(l => l.Code == code && l.Card == card);

    public string Confirm(string card, out bool ok)
    {
        ok = false;
        if (card == "") return "Введите номер читательского билета";
        if (Reservation.Items.Count == 0) return "Список пуст";
        foreach (var book in Reservation.Items)
        {
            if (Has(book.Code, card)) return $"«{book.Title}» уже есть в вашем профиле";
            if (Available(book) == 0) return $"«{book.Title}»: нет в наличии";
        }
        if (loans.Count(l => l.Card == card) + Reservation.Items.Count > 5) return "Можно держать не больше 5 книг";
        loans.AddRange(Reservation.Items.Select(b => new Loan(b.Code, card, DateTime.Today.AddDays(3), false)));
        Save();
        Reservation.Items.Clear();
        ok = true;
        return "Бронь подтверждена, заберите книги за 3 дня";
    }

    public string Issue(string code, string card)
    {
        var book = Catalog.Find(code);
        if (book == null) return "Нет книги с таким кодом";
        if (card == "") return "Введите номер билета";
        Clean();
        if (loans.Any(l => l.Code == code && l.Card == card && l.Issued)) return "Эта книга уже на руках у читателя";
        bool reserved = Has(code, card);
        if (!reserved && Available(book) == 0) return "Нет в наличии";
        if (!reserved && loans.Count(l => l.Card == card) >= 5) return "Можно держать не больше 5 книг";
        loans.RemoveAll(l => l.Code == code && l.Card == card);
        loans.Add(new Loan(code, card, DateTime.Today.AddDays(14), true));
        Save();
        return "Книга выдана на 14 дней";
    }

    public string Return(string code, string card)
    {
        if (loans.RemoveAll(l => l.Code == code && l.Card == card && l.Issued) == 0) return "У этого читателя такой книги нет";
        Save();
        return "Книга принята";
    }

    public bool AddBook(string code, string author, string title, int copies = 1, string note = "") =>
        code != "" && author != "" && title != "" && copies >= 0 &&
        Catalog.Add(new Book(code, author, title, copies, string.IsNullOrWhiteSpace(note) ? "Аннотация пока не добавлена." : note));

    public string Profile(string card)
    {
        Clean();
        var lines = loans.Where(l => l.Card == card).Select(l =>
        {
            int days = (l.Until - DateTime.Today).Days;
            string title = Catalog.Find(l.Code)!.Title;
            if (days < 0) return $"«{title}»: ЗАДОЛЖЕННОСТЬ, просрочка {-days} дн.";
            string what = l.Issued ? "вернуть" : "забрать";
            return $"«{title}»: {what} до {l.Until:dd.MM.yyyy} (осталось {days} дн.)";
        }).ToList();
        return lines.Count == 0 ? "Книг и задолженности нет." : string.Join(Environment.NewLine + Environment.NewLine, lines);
    }

    public string CatalogText() =>
        string.Join("\n", Catalog.All.Select(b => $"{b}: {(Available(b) > 0 ? "в наличии " + Available(b) : "нет в наличии")}"));
}
