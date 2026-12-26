using BookRepo.Domain;

namespace BookRepo.Application.Books;

public interface IBookRepository
{
    Task<IReadOnlyList<Book>> GetAllAsync(CancellationToken cancellationToken);
}
