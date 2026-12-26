namespace BookRepo.Domain;

public sealed record Read(
    long Id,
    DateOnly? StartedOn,
    DateOnly? EndedOn,
    ReadOutcome Outcome);
