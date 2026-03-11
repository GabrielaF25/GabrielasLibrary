using GabrielasLibrary.DatabaseLibrary;
using GabrielasLibrary.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
class Program
{
    static void Main(string[] args)
    {
        var config = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json")
            .Build();

        var services = new ServiceCollection();

        services.AddDbContext<LibraryDB>(option =>
            option.UseSqlServer(config.GetConnectionString("LibraryDB")));

        services.LibraryRegistrations();

        var serviceProvider = services.BuildServiceProvider();

    }
}