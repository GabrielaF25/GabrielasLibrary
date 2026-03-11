using FluentValidation;
using GabrielasLibrary.CommonClasses;
using GabrielasLibrary.Entities;
using GabrielasLibrary.Repositories;

namespace GabrielasLibrary.Services;

public class LibraryService : ILibraryService
{
    private readonly ILibraryRepositories _library;
    private readonly IValidator<Book?> _validator;

    public LibraryService(ILibraryRepositories library, IValidator<Book?> validator)
    {
        _library = library ?? throw new ArgumentNullException(nameof(library));
        _validator = validator ?? throw new ArgumentNullException(nameof(validator));
    }

    public async Task<IEnumerable<Book>> GetAllBooks(CancellationToken ct = default)
    {
        var books = await _library.GetAllBooks(ct);
        return books;
    }

    public async Task<ResultResponse<Book>> AddBook(Book? bookInput, CancellationToken ct = default)
    {
        var result = _validator.Validate(bookInput);
        if (!result.IsValid)
        {
            var errorMessage = result.Errors;
            return ResultResponse<Book>.Failed($"Book is not valid. Please check all the fields! {errorMessage[0].ErrorMessage} ");
        }

        await _library.AddBook(bookInput!, ct);
        return ResultResponse<Book>.Success(bookInput);
    }

    public async Task<ResultResponse<Book>> RemoveBook(int id, CancellationToken ct = default)
    {
        var bookToRemove = await FindBookById(id, ct);
        if (bookToRemove == null) 
        { 
            return ResultResponse<Book>.Failed("Book is null."); 
        }

        await _library.RemoveBook(bookToRemove, ct);
        return ResultResponse<Book>.Success(null);
    }

    public async Task<ResultResponse<Book>> UpdateBook(Book? bookForUpdate, CancellationToken ct = default)
    {
        if (bookForUpdate == null) return ResultResponse<Book>.Failed("Book for update is null!");

        var bookToUpdate = await FindBookById(bookForUpdate.Id, ct);
        if (bookToUpdate == null) return ResultResponse<Book>.Failed($"Book with id: {bookForUpdate.Id} not found.");

        bookForUpdate.Id = bookToUpdate.Id;

        if (String.IsNullOrEmpty(bookForUpdate.Title)) bookForUpdate.Title = bookToUpdate.Title;

        if (String.IsNullOrEmpty(bookForUpdate.Author)) bookForUpdate.Author = bookToUpdate.Author;

        if (String.IsNullOrEmpty(bookForUpdate.Description)) bookForUpdate.Description = bookToUpdate.Description;

        if (bookForUpdate.TypeBook == TypeOfBook.Unknown) bookForUpdate.TypeBook = bookToUpdate.TypeBook;

        if (bookForUpdate.ReleaseDate == default) bookForUpdate.ReleaseDate = bookToUpdate.ReleaseDate;
        var result = _validator.Validate(bookForUpdate);
        if (!result.IsValid)
        {
            var errorMessage = result.Errors;
            return ResultResponse<Book>.Failed($"{errorMessage[0].ErrorMessage} ");
        }
        await _library.UpdateBook(bookForUpdate, ct);
        return ResultResponse<Book>.Success(null);
    }

    public async Task< Book?> FindBookById(int id, CancellationToken ct = default)
    {
        var list = await _library.GetAllBooks(ct);

        return list.FirstOrDefault(b => b.Id == id);
    }

    public async Task<IEnumerable<Book>> FindBookByAuthorAndTitle(string author, string title, CancellationToken ct = default)
    {
        var booksByAuthorAndTitle = await _library.GetAllBooks(ct);

        var booksToReturn = booksByAuthorAndTitle.Where(b =>
                                                b.Title.Equals(title.Trim(), StringComparison.OrdinalIgnoreCase) &&
                                                b.Author.Equals(author.Trim(), StringComparison.OrdinalIgnoreCase))
                                            .ToList();
        return booksToReturn;
    }

    public async Task<ResultResponse<Book>> BorrowBook(int id, CancellationToken ct = default)
    {
        var book = await FindBookById(id, ct);
        if (book == null) return ResultResponse<Book>.Failed("Book not found.");


        if (book.Borrowed) return ResultResponse<Book>.Failed("The Book is already borrowed!");

        book.Borrowed = true;
        await _library.UpdateBook(book, ct);
        return ResultResponse<Book>.Success(null);
    }

    public async Task<ResultResponse<Book>> ReturnBook(int id, CancellationToken ct = default)
    {
        var book = await FindBookById(id, ct);
        if (book == null) return ResultResponse<Book>.Failed("Book not found.");

        if (!book.Borrowed) return ResultResponse<Book>.Failed("The Book is already returned!");

        book.Borrowed = false;
        await _library.UpdateBook(book, ct);
        return ResultResponse<Book>.Success(null);
    }

    public async Task<IEnumerable<Book>> ChooseBookByGenre(TypeOfBook typeOfBook, CancellationToken ct = default)
    {
        var booksByGenre = await _library.GetAllBooks(ct);

        var booksToReturn = booksByGenre.Where(b => b.TypeBook == typeOfBook)
                                        .ToList();
        return booksToReturn;
    }
}