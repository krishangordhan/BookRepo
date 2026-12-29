using BookRepo.Application.Books;
using Microsoft.AspNetCore.Mvc;

namespace BookRepo.Api.Books;

[ApiController]
[Route("books")]
public sealed class BooksController(BookService bookService) : ControllerBase
{
    /// <summary>Gets all books.</summary>
    [HttpGet]
    [ProducesResponseType<IEnumerable<BookResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<BookResponse>>> GetAll(CancellationToken cancellationToken)
    {
        var books = await bookService.GetAllAsync(cancellationToken);
        return Ok(books.Select(BookResponse.From));
    }
}
