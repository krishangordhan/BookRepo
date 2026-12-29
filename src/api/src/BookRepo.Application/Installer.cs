using BookRepo.Application.Books;
using Microsoft.Extensions.DependencyInjection;

namespace BookRepo.Application;

public static class Installer
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<BookService>();
        return services;
    }
}
