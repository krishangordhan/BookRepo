using System.Data;
using BookRepo.Application.Books;
using BookRepo.Domain;
using Npgsql;

namespace BookRepo.Infrastructure.Books;

internal sealed class BookRepository(NpgsqlDataSource dataSource, DatabaseRetry databaseRetry) : IBookRepository
{
    public async Task<IReadOnlyList<Book>> GetAllAsync(CancellationToken cancellationToken) =>
        await databaseRetry.Reads.ExecuteAsync(
            async token => await QueryAllAsync(token), cancellationToken);

    private async Task<IReadOnlyList<Book>> QueryAllAsync(CancellationToken cancellationToken)
    {
        var reads = await GetReadsAsync(cancellationToken);

        await using var command = dataSource.CreateCommand(
            """
            select b.id, b.title, b.isbn, b.cover_url, b.page_count,
                   array(select a.name
                         from book_authors ba
                         join authors a on a.id = ba.author_id
                         where ba.book_id = b.id
                         order by a.name) as authors
            from books b
            order by b.title
            """);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        var books = new List<Book>();
        while (await reader.ReadAsync(cancellationToken))
        {
            var id = reader.GetInt64("id");
            books.Add(new Book(
                id,
                reader.GetString("title"),
                await reader.IsDBNullAsync("isbn", cancellationToken) ? null 
                    : reader.GetString("isbn"),
                await reader.IsDBNullAsync("cover_url", cancellationToken) ? null 
                    : reader.GetString("cover_url"),
                await reader.IsDBNullAsync("page_count", cancellationToken) ? null 
                    : reader.GetInt32("page_count"),
                reader.GetFieldValue<string[]>("authors"),
                [.. reads[id]]));
        }

        return books;
    }

    private async Task<ILookup<long, Read>> GetReadsAsync(CancellationToken cancellationToken)
    {
        await using var command = dataSource.CreateCommand(
            """
            select book_id, id, started_on, ended_on, outcome
            from reads
            order by id
            """);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        var reads = new List<(long BookId, Read Read)>();
        while (await reader.ReadAsync(cancellationToken))
        {
            reads.Add((
                reader.GetInt64("book_id"),
                new Read(
                    reader.GetInt64("id"),
                    await reader.IsDBNullAsync("started_on", cancellationToken) ? null 
                        : reader.GetFieldValue<DateOnly>("started_on"),
                    await reader.IsDBNullAsync("ended_on", cancellationToken) ? null 
                        : reader.GetFieldValue<DateOnly>("ended_on"),
                    ToOutcome(reader.GetString("outcome")))));
        }

        return reads.ToLookup(r => r.BookId, r => r.Read);
    }

    private static ReadOutcome ToOutcome(string value) => value switch
    {
        "in_progress" => ReadOutcome.InProgress,
        "finished" => ReadOutcome.Finished,
        "abandoned" => ReadOutcome.Abandoned,
        _ => throw new InvalidOperationException($"Unknown read outcome '{value}'.")
    };
}
