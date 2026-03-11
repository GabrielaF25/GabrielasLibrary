using LibraryApi.DTO;
using LibraryApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibraryApi.Controllers;

[Route("api/book")]
[ApiController]
public class BookController : ControllerBase
{
    private readonly ILibraryApiService _libraryService;

    public BookController(ILibraryApiService libraryService)
    {
        _libraryService = libraryService ??
            throw new ArgumentNullException(nameof(libraryService));
    }

    [HttpGet("{id}", Name = "GetBookById")]
    public async Task<ActionResult<BookDto>> GetBookById(int id, CancellationToken ct = default)
    {
        var bookFromDB = await _libraryService.GetBookById(id, ct);

        return Ok(bookFromDB);
    }

    [HttpPost]
    public async Task<ActionResult> AddBook([FromBody] BookForCreationDto bookFromParameter, CancellationToken ct = default)
    {  
        var result = await _libraryService.AddBook(bookFromParameter, ct);

        return CreatedAtRoute("GetBookById", new { id = result!.Id }, result);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> UpdateBook([FromBody] BookForCreationDto bookFromParameter, int id, CancellationToken ct = default)
    {
        await _libraryService.UpdateBook(bookFromParameter, id, ct);

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteBook(int id, CancellationToken ct = default)
    {
       await _libraryService.DeleteBook(id, ct);

        return NoContent();
    }
}
