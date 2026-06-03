//dont use System.Data.Entity - its for old version which EF 6 not EF core
using BookLibrary.Data.Configurations;
using BookLibrary.Entities;
using Microsoft.EntityFrameworkCore;

namespace BookLibrary.Data;

public class BookLibraryDbContext : DbContext
{

    public BookLibraryDbContext(DbContextOptions<BookLibraryDbContext> options) : base(options) //ask doubt for this line
    {
    }
    public DbSet<Author> Authors { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Book> Books { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder) 
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(BookLibraryDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
