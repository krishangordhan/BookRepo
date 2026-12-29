using BookRepo.Application.Books;
using BookRepo.Infrastructure.Books;
using Microsoft.Extensions.DependencyInjection;

namespace BookRepo.Infrastructure;

public static class Installer
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
        services.AddNpgsqlDataSource(connectionString);
        services.AddScoped<IBookRepository, BookRepository>();
        return services;
    }
}
