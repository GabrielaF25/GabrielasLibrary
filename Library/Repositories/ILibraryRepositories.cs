using GabrielasLibrary.Entities;

namespace GabrielasLibrary.Repositories;

public interface ILibraryRepositories
{
    Task<IEnumerable<Book>> GetAllBooks(CancellationToken ct = default);
    Task AddBook(Book book, CancellationToken ct = default);
    Task RemoveBook(Book book, CancellationToken ct = default);
    Task UpdateBook(Book book, CancellationToken ct = default);
}
