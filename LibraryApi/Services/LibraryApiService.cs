using AutoMapper;
using GabrielasLibrary.CommonClasses;
using GabrielasLibrary.Entities;
using GabrielasLibrary.Services;
using LibraryApi.DTO;
using LibraryApi.LibraryApiExceptionHandler;

namespace LibraryApi.Services;

public class LibraryApiService : ILibraryApiService
{
    private readonly ILibraryService _libraryService;
    private readonly IMapper _mapper;

    public LibraryApiService(ILibraryService libraryService, IMapper mapper)
    {
        _libraryService = libraryService ??
            throw new ArgumentNullException(nameof(ILibraryService));
        _mapper = mapper ??
            throw new ArgumentNullException(nameof(IMapper));
    }

    public async Task UpdateBook(BookForCreationDto bookForUpdate, int id, CancellationToken ct = default)
    {
        var searchBook = await _libraryService.FindBookById(id, ct)
            ?? throw new BookNotFoundException($"The book with id: {id} was not found.");

        _mapper.Map(bookForUpdate, searchBook);

        ResultResponse<Book> result = await _libraryService.UpdateBook(searchBook, ct);
        if (!result.Status) throw new BadRequestException(result.Reason);
    }

    public async Task DeleteBook(int id, CancellationToken ct = default)
    {
        ResultResponse<Book> result = await _libraryService.RemoveBook(id, ct);
        if (!result.Status) throw new BadRequestException(result.Reason);    
    }

    public async Task<BookDto?> AddBook(BookForCreationDto bookFromParameter, CancellationToken ct = default)
    {
        if(bookFromParameter == null)
        {
            throw new BookNotFoundException("Sorry! Book for adding is null");
        }
        var bookForDB = _mapper.Map<Book>(bookFromParameter);

        ResultResponse<Book> result = await _libraryService.AddBook(bookForDB, ct);

        if (!result.Status) throw new BadRequestException(result.Reason);

        BookDto book = _mapper.Map<BookDto>(result.Data);

        return book;
    }

    public async Task<BookDto> GetBookById(int id, CancellationToken ct = default)
    {
        var bookFromDB = await _libraryService.FindBookById(id, ct)
            ?? throw new BookNotFoundException($"The book with id: {id} was not found.");

        var booksToRetun = _mapper.Map<BookDto>(bookFromDB);

        return booksToRetun;
    }

    public async Task<IEnumerable<BookDto>> GetAllBooksDto(CancellationToken ct = default)
    {
        var books = await _libraryService.GetAllBooks(ct);

        if (!books.Any()) throw new BookNotFoundException("No books found in the list");

        var booksToRetun = _mapper.Map<IEnumerable<BookDto>>(books);

        return booksToRetun;
    }

    public async Task<IEnumerable<BookDto>> GetBooksDtoByAuthorAndTitle(string author, string title, CancellationToken ct = default)
    {
        var books = await _libraryService.FindBookByAuthorAndTitle(author, title, ct);

        if (!books.Any()) throw new BookNotFoundException($"No books found in the list with title: {title} by {author}.");

        var booksToRetun = _mapper.Map<IEnumerable<BookDto>>(books);

        return booksToRetun;
    }

    public async Task<IEnumerable<BookDto>> GetBooksByGenre(TypeOfBook genre, CancellationToken ct = default)
    {
        var books = await _libraryService.ChooseBookByGenre(genre, ct);

        if (!books.Any()) throw new BookNotFoundException($"No books found in the list with genre: {genre}.");

        var booksToRetun = _mapper.Map<IEnumerable<BookDto>>(books);

        return booksToRetun;

    }

    public async Task BorrowBook(int id, CancellationToken ct = default)
    {
        ResultResponse<Book> result = await _libraryService.BorrowBook(id, ct);

        if (!result.Status) throw new BadRequestException(result.Reason);
    }

    public async Task ReturnBook(int id, CancellationToken ct = default)
    {
        ResultResponse<Book> result = await _libraryService.ReturnBook(id, ct);

        if (!result.Status) throw new BadRequestException(result.Reason);
    }

}
