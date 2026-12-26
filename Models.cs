using System.Text.Json;
namespace Library16;

public record Book(string Code, string Author, string Title, int Copies, string Note)
{
    public override string ToString() => $"{Code}  {Author} «{Title}»";
}
public record Loan(string Code, string Card, DateTime Until, bool Issued);

public class BookCatalog
{
    private static readonly string DataFile = Path.Combine(AppContext.BaseDirectory, "books.json");
    private readonly List<Book> books;
    public BookCatalog()
    {
        if (File.Exists(DataFile))
        {
            try { books = JsonSerializer.Deserialize<List<Book>>(File.ReadAllText(DataFile)) ?? Defaults(); }
            catch { books = Defaults(); }
        }
        else books = Defaults();
    }
    private static List<Book> Defaults() => new()
    {
        new("101","Пушкин А.С.","Капитанская дочка",3,"Повесть о Петре Гринёве и Маше Мироновой во время восстания Пугачёва."),
        new("102","Гоголь Н.В.","Мёртвые души",2,"Чичиков ездит по помещикам и скупает умерших крестьян."),
        new("103","Толстой Л.Н.","Война и мир",2,"Роман о нескольких семьях во время войн с Наполеоном."),
        new("104","Чехов А.П.","Вишнёвый сад",0,"Пьеса о продаже имения и вишнёвого сада."),
        new("105","Пушкин А.С.","Евгений Онегин",1,"Роман в стихах о Евгении Онегине и Татьяне Лариной."),
        new("106","Достоевский Ф.М.","Преступление и наказание",2,"Студент Раскольников совершает убийство и мучается совестью."),
        new("107","Лермонтов М.Ю.","Герой нашего времени",1,"История офицера Печорина на Кавказе."),
        new("108","Булгаков М.А.","Мастер и Маргарита",1,"Дьявол со свитой появляется в Москве 1930-х годов."),
        new("109","Тургенев И.С.","Отцы и дети",2,"Спор поколений на примере нигилиста Базарова."),
        new("110","Жюль Верн","Дети капитана Гранта",1,"Поиски пропавшего капитана по трём океанам."),
        new("111","Дюма А.","Три мушкетёра",2,"Приключения д’Артаньяна и его друзей."),
        new("112","Дефо Д.","Робинзон Крузо",0,"Моряк много лет живёт на необитаемом острове."),
        new("113","Конан Дойл А.","Собака Баскервилей",1,"Шерлок Холмс расследует легенду о чудовище."),
        new("114","Оруэлл Дж.","1984",1,"Антиутопия о государстве тотальной слежки.")
    };
    public Book? Find(string code) => books.Find(b => b.Code == code);
    public IEnumerable<Book> All => books;
    public bool Add(Book book)
    {
        if (Find(book.Code) != null) return false;
        books.Add(book);
        File.WriteAllText(DataFile, JsonSerializer.Serialize(books, new JsonSerializerOptions { WriteIndented = true }));
        return true;
    }
}
public class Reservation
{
    public List<Book> Items { get; } = new();
    public bool Add(Book book) { if (Items.Contains(book)) return false; Items.Add(book); return true; }
}
