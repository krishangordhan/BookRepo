using BookRepo.Infrastructure.Configurations;
using Npgsql;
using Polly;
using Polly.Retry;

namespace BookRepo.Infrastructure;

internal sealed class DatabaseRetry(DatabaseRetryOptions options)
{
    public ResiliencePipeline Reads { get; } = new ResiliencePipelineBuilder()
        .AddRetry(new RetryStrategyOptions
        {
            ShouldHandle = new PredicateBuilder().Handle<NpgsqlException>(e => e.IsTransient),
            MaxRetryAttempts = options.MaxRetryAttempts,
            Delay = TimeSpan.FromMilliseconds(options.DelayMilliseconds),
            BackoffType = DelayBackoffType.Exponential,
            UseJitter = true
        })
        .Build();
}
