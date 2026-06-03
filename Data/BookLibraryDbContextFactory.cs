using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace BookLibrary.Data;

public class BookLibraryDbContextFactory : IDesignTimeDbContextFactory<BookLibraryDbContext>
{
    public BookLibraryDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<BookLibraryDbContext>();
        
       
        optionsBuilder.UseSqlServer(
            @"Server=IN05N002WM;Database=BookLibraryDB;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
        );

        return new BookLibraryDbContext(optionsBuilder.Options);
    }
}
