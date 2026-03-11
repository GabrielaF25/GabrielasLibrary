using GabrielasLibrary.Entities;
using LibraryApi.ValidationAttributes;
using System.ComponentModel.DataAnnotations;

namespace LibraryApi.DTO;

public class BookForCreationDto
{
    [Required]
    [MinLength(3)]
    [MaxLength(50)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MinLength(3)]
    [MaxLength(50)]
    public string Author { get; set; } = string.Empty;

    [MaxLength(300)]
    public string? Description { get; set; }

    [Required]
    public TypeOfBook TypeBook { get; set; } = TypeOfBook.Unknown;
    public bool Borrowed { get; set; } = false;

    [Required]
    
    [ReleaseDateMustBeInThePast]
    public DateTime ReleaseDate { get; set; }

    public BookForCreationDto(string title, string author, TypeOfBook typeBook, DateTime releaseDate)
    {
        Title = title;
        Author = author;
        TypeBook = typeBook;
        ReleaseDate = releaseDate;
    }
}
