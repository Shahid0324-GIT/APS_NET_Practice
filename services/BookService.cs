using AspNetLearning.Data;
using AspNetLearning.Models;
using AspNetLearning.Settings;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace AspNetLearning.Services;

public class BookService : IBookService
{
    private readonly ApplicationDbContext _db;
    private readonly ILogger<BookService> _logger;
    private readonly LibrarySettings _settings;

    public BookService(
        ApplicationDbContext db,
        ILogger<BookService> logger,
        IOptions<LibrarySettings> settings)
    {
        _db = db;
        _logger = logger;
        _settings = settings.Value;
    }

    public async Task<List<Book>> GetAllAsync()
{
    _logger.LogInformation(
        "Fetching all books from library {LibraryName}",
        _settings.LibraryName);

    return await _db.Books.ToListAsync();
}

    public async Task<Book?> GetByIdAsync(
    Guid id)
    {
        _logger.LogInformation(
            "Searching for book {BookId}",
            id);

        var book =
            await _db.Books.FirstOrDefaultAsync(
                b => b.Id == id);

        if (book is null)
        {
            _logger.LogInformation(
                "Book {BookId} was not found",
                id);
        }

        return book;
    }

    public async Task<Book> CreateAsync(
    CreateBookRequest request)
    {
        var currentBookCount =
            await _db.Books.CountAsync();

        if (currentBookCount >=
            _settings.MaximumBooksAllowed)
        {
            _logger.LogWarning(
                "Library limit reached.");

            throw new InvalidOperationException(
                "Library limit reached.");
        }

        var book = new Book
        {
            Id = Guid.NewGuid(),
            Title = request.Title,
            Author = request.Author,
            PublishedYear = request.PublishedYear
        };

        _db.Books.Add(book);

        await _db.SaveChangesAsync();

        return book;
    }
}