using BookRepo.Application.Books;
using BookRepo.Domain;
using BookRepo.Infrastructure;
using NetArchTest.Rules;
using Shouldly;

namespace BookRepo.ArchitectureTests;

public class ArchitectureTests
{
    [Fact]
    public void Domain_WhenCheckingDependencies_ShouldNotDependOnOtherLayers()
    {
        var domain = typeof(Book).Assembly;

        var result = Types.InAssembly(domain)
            .ShouldNot()
            .HaveDependencyOnAny("BookRepo.Application", "BookRepo.Infrastructure", "BookRepo.Api", "Npgsql")
            .GetResult();

        result.IsSuccessful.ShouldBeTrue();
    }

    [Fact]
    public void Application_WhenCheckingDependencies_ShouldOnlyDependOnDomain()
    {
        var application = typeof(BookService).Assembly;

        var result = Types.InAssembly(application)
            .ShouldNot()
            .HaveDependencyOnAny("BookRepo.Infrastructure", "BookRepo.Api", "Npgsql")
            .GetResult();

        result.IsSuccessful.ShouldBeTrue();
    }

    [Fact]
    public void Infrastructure_WhenCheckingDependencies_ShouldNotDependOnApi()
    {
        var infrastructure = typeof(Installer).Assembly;

        var result = Types.InAssembly(infrastructure)
            .ShouldNot()
            .HaveDependencyOnAny("BookRepo.Api")
            .GetResult();

        result.IsSuccessful.ShouldBeTrue();
    }
}
