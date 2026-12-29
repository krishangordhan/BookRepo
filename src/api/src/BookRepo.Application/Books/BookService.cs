using BookRepo.Domain;

namespace BookRepo.Application.Books;

public sealed class BookService(IBookRepository bookRepository)
{
    public Task<IReadOnlyList<Book>> GetAllAsync(CancellationToken cancellationToken) =>
        bookRepository.GetAllAsync(cancellationToken);
}
