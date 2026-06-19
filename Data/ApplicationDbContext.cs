using AspNetLearning.Models;
using Microsoft.EntityFrameworkCore;

namespace AspNetLearning.Data;

public class ApplicationDbContext
    : DbContext
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Book> Books { get; set; }
}