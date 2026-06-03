using BookLibrary.Data;
using Microsoft.EntityFrameworkCore;

namespace BookLibrary;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("BookLibrary - Database Migration Setup");
        Console.WriteLine("======================================\n");

        // Create DbContext with SQL Server connection
        var optionsBuilder = new DbContextOptionsBuilder<BookLibraryDbContext>();
        
        // Connection string for your SQL Server (IN05N002WM)
        optionsBuilder.UseSqlServer(
            @"Server=IN05N002WM;Database=BookLibraryDB;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
        );

        using (var context = new BookLibraryDbContext(optionsBuilder.Options))
        {
            try
            {
                // Test connection
                Console.WriteLine("Testing database connection...");
                var canConnect = context.Database.CanConnect();
                
                if (canConnect)
                {
                    Console.WriteLine("✅ Connection successful!");
                    Console.WriteLine($"Database: {context.Database.GetDbConnection().Database}");
                }
                else
                {
                    Console.WriteLine("❌ Cannot connect to database.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
            }
        }

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}
