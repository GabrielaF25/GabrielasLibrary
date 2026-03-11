using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace GabrielasLibrary.DatabaseLibrary;

public class LibraryDbFactory : IDesignTimeDbContextFactory<LibraryDB>
{
    public LibraryDB CreateDbContext(string[] args)
    {
        var config = new ConfigurationBuilder()
             .SetBasePath(Directory.GetCurrentDirectory())
             .AddJsonFile("appsettings.json")
             .Build();

        var optionsBuilder = new DbContextOptionsBuilder<LibraryDB>();

        optionsBuilder.UseSqlServer(config.GetConnectionString("LibraryDB"));

        return new LibraryDB(optionsBuilder.Options);
    }
}
