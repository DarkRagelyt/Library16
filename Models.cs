namespace Library16;

public record Book(string Code, string Author, string Title, string Note)
{
    public override string ToString() => $"{Code}  {Author} «{Title}»";
}

public class BookCatalog
{
    private readonly List<Book> books = new()
    {
        new("101", "Пушкин А.С.", "Капитанская дочка", "Повесть о Петре Гринёве и Маше Мироновой во время восстания Пугачёва."),
        new("102", "Гоголь Н.В.", "Мёртвые души", "Чичиков ездит по помещикам и скупает умерших крестьян."),
        new("103", "Толстой Л.Н.", "Война и мир", "Роман о нескольких семьях во время войн с Наполеоном."),
        new("104", "Чехов А.П.", "Вишнёвый сад", "Пьеса о продаже имения и вишнёвого сада.")
    };
    public Book? Find(string code) => books.Find(b => b.Code == code);
    public IEnumerable<Book> All => books;
}

public class Reservation
{
    public List<Book> Items { get; } = new();
    public bool Add(Book book)
    {
        if (Items.Contains(book)) return false;
        Items.Add(book);
        return true;
    }
}
