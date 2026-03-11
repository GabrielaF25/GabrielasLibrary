using GabrielasLibrary.DatabaseLibrary;
using GabrielasLibrary.Entities;
using Microsoft.EntityFrameworkCore;

namespace GabrielasLibrary.Repositories;

public class LibraryRepositories : ILibraryRepositories
{
    private readonly LibraryDB _context;
    public LibraryRepositories(LibraryDB context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context), "LibraryDB cannot be null");
    }

    public async Task<IEnumerable<Book>> GetAllBooks(CancellationToken ct = default)
    {
        return await _context.Books.ToListAsync(ct);
    }

    public async Task AddBook(Book book, CancellationToken ct = default)
    {
        await _context.Books.AddAsync(book, ct);
        _context.SaveChanges();
    }

    public async Task RemoveBook(Book book, CancellationToken ct = default)
    {
        _context.Books.Remove(book);
        await _context.SaveChangesAsync(ct);
    }

    public async Task UpdateBook(Book book, CancellationToken ct = default)
    {
        Book? bookToModify = _context.Books.FirstOrDefault(b => b.Id == book.Id);
        bookToModify!.Title = book.Title;
        bookToModify.Author = book.Author;
        bookToModify.Description = book.Description;
        bookToModify.ReleaseDate = book.ReleaseDate;
        bookToModify.TypeBook = book.TypeBook;
        bookToModify.Borrowed = book.Borrowed;

        await _context.SaveChangesAsync(ct);
    }
}
