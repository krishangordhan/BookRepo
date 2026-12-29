using Shouldly;

namespace BookRepo.Domain.UnitTests;

public sealed class BookTests
{
    [Fact]
    public void Status_WhenThereAreNoReads_ShouldBeWantToRead()
    {
        var book = new Book(1, "Dune", null, null, null, ["Frank Herbert"], []);

        book.Status.ShouldBe(BookStatus.WantToRead);
    }

    [Fact]
    public void Status_WhenRereadingAFinishedBook_ShouldBeInProgress()
    {
        var book = new Book(1, "Dune", null, null, null, ["Frank Herbert"],
        [
            new Read(1, new DateOnly(2025, 1, 1), new DateOnly(2025, 2, 1), ReadOutcome.Finished),
            new Read(2, new DateOnly(2026, 1, 1), null, ReadOutcome.InProgress)
        ]);

        book.Status.ShouldBe(BookStatus.InProgress);
    }

    [Theory]
    [InlineData(ReadOutcome.Finished, BookStatus.Finished)]
    [InlineData(ReadOutcome.Abandoned, BookStatus.Abandoned)]
    public void Status_WhenAllReadsHaveEnded_ShouldMatchTheLatestRead(ReadOutcome latestOutcome, BookStatus expectedStatus)
    {
        var book = new Book(1, "Dune", null, null, null, ["Frank Herbert"],
        [
            new Read(2, new DateOnly(2026, 1, 1), new DateOnly(2026, 2, 1), latestOutcome),
            new Read(1, new DateOnly(2025, 1, 1), new DateOnly(2025, 2, 1), ReadOutcome.Finished)
        ]);

        book.Status.ShouldBe(expectedStatus);
    }
}
