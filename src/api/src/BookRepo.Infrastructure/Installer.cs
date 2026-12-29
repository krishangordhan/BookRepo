using BookRepo.Application.Books;
using BookRepo.Infrastructure.Books;
using BookRepo.Infrastructure.Configurations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BookRepo.Infrastructure;

public static class Installer
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("BookRepo");
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
        var retryOptions = configuration.GetRequiredSection("DatabaseRetry").Get<DatabaseRetryOptions>()!;

        services.AddNpgsqlDataSource(connectionString);
        services.AddSingleton(new DatabaseRetry(retryOptions));
        services.AddScoped<IBookRepository, BookRepository>();
        return services;
    }
}
