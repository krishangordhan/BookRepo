namespace BookRepo.Infrastructure.Configurations;

internal sealed record DatabaseRetryOptions(int MaxRetryAttempts, int DelayMilliseconds);
