using AspNetLearning.Models;
namespace AspNetLearning.Services;

public interface IBookService
{
    Task<List<Book>> GetAllAsync();

    Task<Book?> GetByIdAsync(Guid id);

    Task<Book> CreateAsync(
        CreateBookRequest request);
}