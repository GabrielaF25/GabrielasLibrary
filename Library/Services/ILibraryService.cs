using GabrielasLibrary.CommonClasses;
using GabrielasLibrary.Entities;

namespace GabrielasLibrary.Services;

public interface ILibraryService
{
    Task<ResultResponse<Book>> AddBook(Book? book, CancellationToken ct = default);
    Task<ResultResponse<Book>> RemoveBook(int id, CancellationToken ct = default);
    Task<ResultResponse<Book>> UpdateBook(Book? book, CancellationToken ct = default);
    Task<Book?> FindBookById(int id, CancellationToken ct = default);
    Task<ResultResponse<Book>> BorrowBook(int id, CancellationToken ct = default);
    Task<ResultResponse<Book>> ReturnBook(int id, CancellationToken ct = default);
    Task<IEnumerable<Book>> ChooseBookByGenre(TypeOfBook typeOfBook, CancellationToken ct = default);
    Task<IEnumerable<Book>> FindBookByAuthorAndTitle(string author, string title, CancellationToken ct = default);
    Task<IEnumerable<Book>> GetAllBooks(CancellationToken ct = default);
}
