using AspNetLearning.Models;
using AspNetLearning.Services;
using AspNetLearning.Settings;
using AspNetLearning.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddScoped<
    IBookService,
    BookService>();
builder.Services.Configure<LibrarySettings>(
    builder.Configuration.GetSection(
        "LibrarySettings"));
builder.Host.UseDefaultServiceProvider(options =>
{
    options.ValidateScopes = true;
    options.ValidateOnBuild = true;
});

builder.Services.AddDbContext<ApplicationDbContext>(
    options =>
        options.UseNpgsql(
            builder.Configuration.GetConnectionString(
                "DefaultConnection")));

var maximumBooks =
    builder.Configuration.GetValue<int>(
        "LibrarySettings:MaximumBooksAllowed");

var libraryName =
    builder.Configuration.GetValue<string>(
        "LibrarySettings:LibraryName");

Console.WriteLine(
    $"Max Books: {maximumBooks}");

Console.WriteLine(
    $"Library Name: {libraryName}");

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();


app.MapGet("/", () => "Learning ASP.NET Core Web API with Minimal APIs");

app.MapGet("/books", async (IBookService service) =>
{
    return await service.GetAllAsync();
});

app.MapGet("/books/{id}", async (Guid id, IBookService service) =>
{
    
    var book =
        await service.GetByIdAsync(id);

    return book is null
        ? Results.NotFound()
        : Results.Ok(book);
});

app.MapPost("/books",
async (
    CreateBookRequest request,
    IBookService service
) =>
{
    if (string.IsNullOrWhiteSpace(request.Title))
    {
        return Results.BadRequest(
            "Title is required."
        );
    }

    if (string.IsNullOrWhiteSpace(request.Author))
    {
        return Results.BadRequest(
            "Author is required."
        );
    }

    if (request.PublishedYear <= 0 || request.PublishedYear > DateTime.Now.Year)
    {
        return Results.BadRequest(
            "Published year must be a positive integer."
        );
    }

    var book = await service.CreateAsync(request);

    return Results.Created(
        $"/books/{book.Id}",
        book
    );
});

app.Run();

