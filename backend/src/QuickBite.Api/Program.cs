using Microsoft.EntityFrameworkCore;
using QuickBite.Api.ErrorHandling;
using QuickBite.Infrastructure;
using QuickBite.Infrastructure.Persistence;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration.GetConnectionString("QuickBite"));
builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddOpenApi();

var app = builder.Build();

// First in line, so it catches errors from everything after it.
app.UseExceptionHandler();
// Gives empty error responses, such as an unknown URL, a ProblemDetails body.
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    using (var scope = app.Services.CreateScope())
    {
        await scope.ServiceProvider.GetRequiredService<QuickBiteDbContext>().Database.MigrateAsync();
    }

    app.Logger.LogInformation("Database is ready. API docs: /scalar");

    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapControllers();

app.Run();
