using BookRepo.Api;
using BookRepo.Application;
using BookRepo.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHealthChecks();
builder.Services.AddControllers().AddJsonConfiguration();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration.GetConnectionString("BookRepo")!);

var app = builder.Build();

app.MapHealthChecks("/health");
app.MapControllers();

app.Run();
