using BookRepo.Domain;

namespace BookRepo.Api.Books;

public sealed record BookResponse(
    long Id,
    string Title,
    IReadOnlyList<string> Authors,
    string? Isbn,
    string? CoverUrl,
    int? PageCount,
    BookStatus Status)
{
    public static BookResponse From(Book book) =>
        new(book.Id, book.Title, book.Authors, book.Isbn, book.CoverUrl, book.PageCount, book.Status);
}
