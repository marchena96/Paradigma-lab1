using HackerRank1.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HackerRank1.Infrastructure.Data;

public class LibraryContext : DbContext
{
    public LibraryContext(DbContextOptions<LibraryContext> options)
        : base(options)
    { }

    public DbSet<Library> Libraries { get; set; }
    public DbSet<Book> Books { get; set; }
}
