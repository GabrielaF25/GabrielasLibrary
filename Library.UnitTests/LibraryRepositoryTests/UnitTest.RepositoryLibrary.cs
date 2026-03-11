using GabrielasLibrary.DatabaseLibrary;
using GabrielasLibrary.Entities;
using GabrielasLibrary.Repositories;
using Library.UnitTests.CommonClassesForTests;
using Microsoft.EntityFrameworkCore;
namespace Library.UnitTests.LibraryRepositoryTests;

public class UnitTestRepositoryLibrary
{
    private LibraryDB _context = null!;
    private LibraryRepositories _libraryRepository = null!;

    [SetUp]
    public void Setup()
    {
        _context = TestDBHelper.CreateInMemoryContext();
        _libraryRepository = new LibraryRepositories(_context);
    }

    [TearDown]
    public void TearDown() // Dispose of the context after each test
    {
        _context.Dispose();
    }

    #region GetAllBooks

    [TestCaseSource(typeof(DataTestCase), nameof(DataTestCase.TestCaseDataEmptyListBook))]
    [TestCaseSource(typeof(DataTestCase), nameof(DataTestCase.TestCaseDataListBook))]
    public async Task GetAllBooks_WhenCalled_ReturnsAllBooks(List<Book> listFromParameter)
    {
        //Arrange  
        _context.AddRange(listFromParameter);
        _context.SaveChanges();

        //Act
        var booksFromRepo = await _libraryRepository.GetAllBooks();

        //Assert
        CollectionAssert.AreEqual(booksFromRepo, listFromParameter);
        Assert.That(booksFromRepo.Count, Is.EqualTo(listFromParameter.Count));
    }
    #endregion

    #region AddBook
    [TestCaseSource(typeof(DataTestCase), nameof(DataTestCase.TestCaseDataEmptyListBook))]
    [TestCaseSource(typeof(DataTestCase), nameof(DataTestCase.TestCaseDataListBook))]
    public async Task AddBook_WhenCalled_AddBookToDB(List<Book> booksFromParameter)
    {
        //Arrange
        Book bookToAdd = new Book("Test Book", "Test Author", TypeOfBook.Fantasy, new DateTime(2023, 10, 1));
        _context.Books.AddRange(booksFromParameter);

        //Act
        await _libraryRepository.AddBook(bookToAdd);

        //Assert
        var booksFromRepo = _context.Books.ToList();
        Assert.Contains(bookToAdd, booksFromRepo);
        Assert.That(booksFromRepo.Count, Is.EqualTo(booksFromParameter.Count + 1));
    }

    [TestCaseSource(typeof(DataTestCase), nameof(DataTestCase.TestCaseDataListBook))]
    public async Task AddBook_WhenBookWithExistingIdIsAdded_ReturnException(List<Book> booksFromParameter)
    {
        //Arrange
        Book bookToAdd = new Book("Test Book", "Test Author", TypeOfBook.Fantasy,
            new DateTime(2023, 10, 1)) { Id = 1 };
        await _context.Books.AddRangeAsync(booksFromParameter);

        //Act
        Assert.ThrowsAsync<InvalidOperationException>(async () =>  await _libraryRepository.AddBook(bookToAdd));
    }
    #endregion

    # region  RemoveBook
    [TestCaseSource(typeof(DataTestCase), nameof(DataTestCase.TestCaseDataListBook))]
    public async Task RemoveBook_WhenCalled_RemoveBookFromDB(List<Book> booksFromParameter)
    {
        //Arrange
        _context.Books.AddRange(booksFromParameter);
        _context.SaveChanges();

        var bookToRemove = booksFromParameter[0];

        //Act
        await _libraryRepository.RemoveBook(bookToRemove);

        //Assert
        var result = _context.Books.ToList();
        Assert.That(result, Does.Not.Contain(bookToRemove));
        Assert.That(result.Count, Is.EqualTo(booksFromParameter.Count - 1));
    }

    [TestCaseSource(typeof(DataTestCase), nameof(DataTestCase.TestCaseDataListBook))]
    public async Task RemoveBook_WhenNullBooks_ThrowDbUpdateConcurrencyException(List<Book> booksFromParameter)
    {
        //Arrange
        await _context.Books.AddRangeAsync(booksFromParameter);
       await  _context.SaveChangesAsync();

        var bookToRemove = new Book("Test Title Book1", "TestAuthor", 
            TypeOfBook.Fantasy, new DateTime(1999, 12, 12)) { Id = 7 };

        //Assert
         Assert.ThrowsAsync<DbUpdateConcurrencyException>(async () =>
                                              await _libraryRepository.RemoveBook(bookToRemove, default));
    }

    [Test]
    public async Task  RemoveBook_WhenNullBooks_ThrowArgumentNullException()
    {
         Assert.ThrowsAsync<ArgumentNullException>(async () => await _libraryRepository.RemoveBook(null!));
    }
    #endregion

    # region UpdateBook
    [TestCaseSource(typeof(DataTestCase), nameof(DataTestCase.TestCaseDataListBook))]
    public async Task UpdateBook_WhenCalled_UpdateABookFromDB(List<Book> listFromParameter)
    {
        //Arrange
        await _context.Books.AddRangeAsync(listFromParameter);
        await _context.SaveChangesAsync();

        var bookToUpdate = new Book("Updated Test Book", "Updated Author",
                                TypeOfBook.HistoricalLiterature, new DateTime(1996, 12, 12))
        {
            Id = 1,
            Description = "Updated Description"
        };

        //Act
        await _libraryRepository.UpdateBook(bookToUpdate);

        //Assert
        var updatedBook = _context.Books.FirstOrDefault(b => b.Id == bookToUpdate.Id);

        Assert.IsNotNull(updatedBook);
        Assert.Multiple(() =>
        {
            Assert.That(updatedBook.Title, Is.EqualTo(bookToUpdate.Title));
            Assert.That(updatedBook.Author, Is.EqualTo(bookToUpdate.Author));
            Assert.That(updatedBook.TypeBook, Is.EqualTo(bookToUpdate.TypeBook));
            Assert.That(updatedBook.ReleaseDate, Is.EqualTo(bookToUpdate.ReleaseDate));
            Assert.That(updatedBook.Description, Is.EqualTo(bookToUpdate.Description));
        });

        var unchangedBook = listFromParameter.Skip(1);
        foreach (var book in unchangedBook)
        {
            var bookFromDb = _context.Books.FirstOrDefault( b => b.Id == book.Id );
            Assert.That(bookFromDb?.Title, Is.EqualTo(book.Title));
        }
    }

    [TestCaseSource(typeof(DataTestCase), nameof(DataTestCase.TestCaseDataListBook))]
    public async Task UpdateBook_WhenBookDoesNotExist_ThrowsNullReferenceException(List<Book> listFromParameter)
    {
        //Arrange
        await _context.Books.AddRangeAsync(listFromParameter);
        await _context.SaveChangesAsync();
        var bookToUpdate = new Book("Test Title Book4", "TestAuthor", 
            TypeOfBook.Horror, new DateTime(2014, 12, 12)) { Id = 7 };

        //Act
        bookToUpdate.Title = "Updated Test Book";

        //Assert
        Assert.ThrowsAsync<NullReferenceException>(async() => await _libraryRepository.UpdateBook(bookToUpdate));
    }

    [Test]
    public async Task UpdateBook_WhenNullBook_ThrowsInvalidOperationException()
    {
        //Assert
        Assert.ThrowsAsync<InvalidOperationException>(async () => await _libraryRepository.UpdateBook(null!));
    }
    #endregion
}
