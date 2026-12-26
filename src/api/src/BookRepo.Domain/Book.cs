namespace BookRepo.Domain;

public sealed record Book(
    long Id,
    string Title,
    string? Isbn,
    string? CoverUrl,
    int? PageCount,
    IReadOnlyList<string> Authors,
    IReadOnlyList<Read> Reads)
{
    public BookStatus Status
    {
        get
        {
            if (Reads.Count == 0) return BookStatus.WantToRead;
            if (Reads.Any(r => r.Outcome == ReadOutcome.InProgress)) return BookStatus.InProgress;

            var latest = Reads.MaxBy(r => r.EndedOn)!;
            return latest.Outcome == ReadOutcome.Finished ? BookStatus.Finished : BookStatus.Abandoned;
        }
    }
}
