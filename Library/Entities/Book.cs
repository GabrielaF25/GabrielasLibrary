
namespace GabrielasLibrary.Entities;

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public TypeOfBook TypeBook { get; set; } = TypeOfBook.Unknown;
    public string Author { get; set; } = string.Empty;
    public bool Borrowed { get; set; } = false;
    public DateTime ReleaseDate { get; set; }

    public Book(string title, string author,TypeOfBook typeBook, DateTime releaseDate)
    {
        Title = title;
        Author = author;
        TypeBook = typeBook;
        ReleaseDate = releaseDate;
    }
}
