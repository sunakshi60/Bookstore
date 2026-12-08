using Microsoft.EntityFrameworkCore;
using Models.Entities;

namespace RepositoryLayer.Context;

public class BookStoreDbContext : DbContext
{
    public BookStoreDbContext(
        DbContextOptions<BookStoreDbContext> options)
        : base(options)
    {
    }

    public DbSet<Book> Books => Set<Book>();
}