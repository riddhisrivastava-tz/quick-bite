using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using QuickBite.Api.ErrorHandling;
using QuickBite.Api.Orders;
using QuickBite.Application;
using QuickBite.Infrastructure;
using QuickBite.Infrastructure.Persistence;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration.GetConnectionString("QuickBite"));
builder.Services.AddOptions<DeliveryOptions>()
    .BindConfiguration(DeliveryOptions.Section)
    .ValidateDataAnnotations()
    .ValidateOnStart();
builder.Services.AddSingleton(provider => provider.GetRequiredService<IOptions<DeliveryOptions>>().Value.ToPolicy());
// Enums travel as words, such as "MainCourse". The second call makes the API docs say the same.
builder.Services.AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));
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
        var db = scope.ServiceProvider.GetRequiredService<QuickBiteDbContext>();
        await db.Database.MigrateAsync();
        await SampleData.AddMissingAsync(db);
    }

    app.Logger.LogInformation("Database is ready. API docs: /scalar");

    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapControllers();

app.Run();
