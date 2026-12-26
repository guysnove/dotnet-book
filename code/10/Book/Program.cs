// Book: Exercise 1 - a class with properties, a constructor and ToString.
Book a = new Book("The Pragmatic Programmer", "Hunt and Thomas", 1999);
Book b = new Book("Clean Code", "Robert C. Martin", 2008);

Console.WriteLine(a);
Console.WriteLine(b);
Console.WriteLine($"{a.Title} is {a.AgeIn(2026)} years old.");

class Book
{
    public string Title { get; }
    public string Author { get; }
    public int Year { get; }

    public Book(string title, string author, int year)
    {
        Title = title;
        Author = author;
        Year = year;
    }

    public int AgeIn(int year) => year - Year;

    public override string ToString() => $"\"{Title}\" by {Author} ({Year})";
}
