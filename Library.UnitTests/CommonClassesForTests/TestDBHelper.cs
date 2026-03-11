using GabrielasLibrary.DatabaseLibrary;
using Microsoft.EntityFrameworkCore;

namespace Library.UnitTests.CommonClassesForTests;

public static class TestDBHelper
{
    public static LibraryDB CreateInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<LibraryDB>()
                       .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                       .Options;

        return new LibraryDB(options);
    }
}
