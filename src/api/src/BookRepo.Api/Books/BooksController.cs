using BookRepo.Application.Books;
using Microsoft.AspNetCore.Mvc;

namespace BookRepo.Api.Books;

[ApiController]
[Route("books")]
public sealed class BooksController(BookService bookService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<BookResponse>>> GetAll(CancellationToken cancellationToken)
    {
        var books = await bookService.GetAllAsync(cancellationToken);
        return Ok(books.Select(BookResponse.From));
    }
}
