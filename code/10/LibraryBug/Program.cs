// LibraryBug: the library, with one bug. Ben can never borrow the book.
Library library = new Library();
library.Add(new Book("Clean Code"));
library.Add(new Book("Refactoring"));
library.Add(new Book("The Pragmatic Programmer"));

Console.WriteLine(library.Borrow("Refactoring", "Ana"));
Console.WriteLine(library.Borrow("Refactoring", "Ben"));
Console.WriteLine(library.Borrow("Design Patterns", "Ben"));
Console.WriteLine(library.Return("Refactoring"));
Console.WriteLine(library.Borrow("Refactoring", "Ben"));
Console.WriteLine();
library.PrintAll();

class Book
{
    public string Title { get; }
    public string? BorrowedBy { get; private set; }
    public bool IsAvailable => BorrowedBy is null;

    public Book(string title) { Title = title; }

    public void LendTo(string person) => BorrowedBy = person;
    public void GiveBack() => BorrowedBy = "";
}

class Library
{
    private readonly List<Book> books = new();

    public void Add(Book book) => books.Add(book);

    public string Borrow(string title, string person)
    {
        Book? book = Find(title);
        if (book is null) return $"Sorry, we don't have \"{title}\".";
        if (!book.IsAvailable) return $"\"{title}\" is already borrowed by {book.BorrowedBy}.";
        book.LendTo(person);
        return $"{person} borrowed \"{title}\".";
    }

    public string Return(string title)
    {
        Book? book = Find(title);
        if (book is null || book.IsAvailable) return $"\"{title}\" wasn't borrowed.";
        string who = book.BorrowedBy!;
        book.GiveBack();
        return $"{who} returned \"{title}\".";
    }

    public void PrintAll()
    {
        foreach (Book b in books.OrderBy(b => b.Title))
        {
            Console.WriteLine($"  {b.Title,-26} {(b.IsAvailable ? "available" : "borrowed by " + b.BorrowedBy)}");
        }
    }

    private Book? Find(string title) =>
        books.FirstOrDefault(b => b.Title.Equals(title, StringComparison.OrdinalIgnoreCase));
}
