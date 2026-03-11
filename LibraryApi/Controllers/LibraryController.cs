using AutoMapper;
using GabrielasLibrary.Entities;
using LibraryApi.DTO;
using LibraryApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibraryApi.Controllers;

[Route("api/Library")]
[ApiController]
public class LibraryController : ControllerBase
{
    private readonly ILibraryApiService _libraryService;

    public LibraryController(ILibraryApiService libraryService)
    {
        _libraryService = libraryService ?? 
            throw new ArgumentNullException(nameof(libraryService));
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<BookDto>>> GetBooks(CancellationToken ct = default)
    {
        var booksToRetun = await _libraryService.GetAllBooksDto(ct);

        return Ok(booksToRetun);
    }

    [HttpGet("ByAuthorAndTitle")]
    public async Task<ActionResult<IEnumerable<BookDto>>> GetBooksByAuthorAndTitle(string author, string title, CancellationToken ct = default)
    {
        var booksToRetun = await _libraryService.GetBooksDtoByAuthorAndTitle(author, title, ct);

        return Ok(booksToRetun);
    }

    [HttpGet("ByGenre")]
    public async Task<ActionResult<IEnumerable<BookDto>>> GetBooksByGenre(TypeOfBook genre, CancellationToken ct = default)
    {
        var booksToRetun = await _libraryService.GetBooksByGenre(genre, ct);

        return Ok(booksToRetun);
    }

    [HttpPut("Borrow/{id}")]
    public async Task<ActionResult> BorrowBook(int id, CancellationToken ct = default)
    {
       await _libraryService.BorrowBook(id, ct);

        return NoContent(); 
    }

    [HttpPut("Return/{id}")]
    public async Task<ActionResult> ReturnBook(int id, CancellationToken ct = default)
    {
        await _libraryService.ReturnBook(id, ct);

        return NoContent();
    }
}
