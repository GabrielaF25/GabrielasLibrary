using GabrielasLibrary.Entities;
using LibraryApi.DTO;

namespace LibraryApi.Services;

public interface ILibraryApiService
{
    Task DeleteBook(int id, CancellationToken ct = default);
    Task UpdateBook(BookForCreationDto bookForUpdate, int id, CancellationToken ct = default);
    Task<BookDto?> AddBook(BookForCreationDto bookFromParameter, CancellationToken ct = default);
    Task<BookDto> GetBookById(int id, CancellationToken ct = default);
    Task<IEnumerable<BookDto>> GetAllBooksDto(CancellationToken ct = default);
    Task<IEnumerable<BookDto>> GetBooksDtoByAuthorAndTitle(string author, string title, CancellationToken ct = default);
    Task<IEnumerable<BookDto>> GetBooksByGenre(TypeOfBook genre, CancellationToken ct = default);
    Task BorrowBook(int id, CancellationToken ct = default);
    Task ReturnBook(int id, CancellationToken ct = default);
}
