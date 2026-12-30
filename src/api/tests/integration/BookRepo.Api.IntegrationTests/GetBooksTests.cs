using System.Net;
using Shouldly;

namespace BookRepo.Api.IntegrationTests;

[Collection(nameof(ApiCollection))]
public sealed class GetBooksTests(ApiFixture fixture) : IAsyncLifetime
{
    public Task InitializeAsync() => fixture.ResetDatabaseAsync();

    public Task DisposeAsync() => Task.CompletedTask;

    [Fact]
    public async Task GetBooks_WhenThereAreNoBooks_ShouldReturnAnEmptyList()
    {
        var response = await fixture.Client.GetAsync("/books");

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var body = await response.Content.ReadAsStringAsync();
        body.ShouldBe("[]");
    }

    [Fact]
    public async Task GetBooks_WhenABookHasAllDetails_ShouldReturnThemAll()
    {
        await fixture.ExecuteSqlAsync(
            """
            insert into books (title, isbn, cover_url, page_count)
            values ('Good Omens', '9780060853983', 'https://example.com/good-omens.jpg', 432);
            insert into authors (name) values ('Terry Pratchett'), ('Neil Gaiman');
            insert into book_authors (book_id, author_id) values (1, 1), (1, 2);
            insert into reads (book_id, started_on, ended_on, outcome)
            values (1, '2026-01-01', '2026-02-01', 'finished');
            """);

        var response = await fixture.Client.GetAsync("/books");

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var body = await response.Content.ReadAsStringAsync();
        body.ShouldBe("""[{"id":1,"title":"Good Omens","authors":["Neil Gaiman","Terry Pratchett"],"isbn":"9780060853983","coverUrl":"https://example.com/good-omens.jpg","pageCount":432,"status":"finished"}]""");
    }

    [Fact]
    public async Task GetBooks_WhenABookOnlyHasATitle_ShouldReturnNullsForTheRest()
    {
        await fixture.ExecuteSqlAsync("insert into books (title) values ('Dune');");

        var response = await fixture.Client.GetAsync("/books");

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var body = await response.Content.ReadAsStringAsync();
        body.ShouldBe("""[{"id":1,"title":"Dune","authors":[],"isbn":null,"coverUrl":null,"pageCount":null,"status":"wantToRead"}]""");
    }

    [Fact]
    public async Task GetBooks_WhenTheDatabaseFailsTwice_ShouldRetryAndReturnTheBooks()
    {
        await fixture.ExecuteSqlAsync(
            """
            insert into books (title) values ('Dune');

            create sequence attempts;
            create function fail_twice() returns boolean language plpgsql as $$
            begin
                if nextval('attempts') <= 2 then
                    raise exception 'Temporary failure' using errcode = 'serialization_failure';
                end if;
                return true;
            end $$;

            drop table reads;
            create view reads as
            select 1::bigint as id, 1::bigint as book_id, date '2026-01-01' as started_on,
                   date '2026-02-01' as ended_on, 'finished' as outcome
            where fail_twice();
            """);

        var response = await fixture.Client.GetAsync("/books");

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var body = await response.Content.ReadAsStringAsync();
        body.ShouldBe("""[{"id":1,"title":"Dune","authors":[],"isbn":null,"coverUrl":null,"pageCount":null,"status":"finished"}]""");
    }
}
