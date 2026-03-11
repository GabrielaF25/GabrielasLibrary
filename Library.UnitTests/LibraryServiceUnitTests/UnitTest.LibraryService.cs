using FluentValidation;
using FluentValidation.Results;
using GabrielasLibrary.CommonClasses;
using GabrielasLibrary.Entities;
using GabrielasLibrary.Repositories;
using GabrielasLibrary.Services;
using Library.UnitTests.CommonClassesForTests;
using Moq;
using System.Runtime.CompilerServices;

namespace Library.UnitTests.LibraryServiceUnitTests;

public class UnitTestLibraryService
{
    private LibraryService _libraryService = null!;
    private Mock<ILibraryRepositories> mockRepo = null!;
    private Mock<IValidator<Book?>> mockValidator = null!;

    [SetUp]
    public void Setup()
    {
        mockRepo = new Mock<ILibraryRepositories>();
        mockValidator = new Mock<IValidator<Book?>>();
        _libraryService = new LibraryService(mockRepo.Object, mockValidator.Object);
    }
    #region GetAllBooks
    [TestCaseSource(typeof(DataTestCase), nameof(DataTestCase.TestCaseDataEmptyListBook))]
    [TestCaseSource(typeof(DataTestCase), nameof(DataTestCase.TestCaseDataListBook))]
    public async Task GetAllBooks_WhenCalled_ReturnsAllBooks(List<Book> listFromParameter)
    {
        // Arrange
        mockRepo.Setup(repo => repo.GetAllBooks(default)).ReturnsAsync(listFromParameter);

        // Act
        var result = await _libraryService.GetAllBooks(default);

        // Assert
        Assert.That(result, Is.EqualTo(listFromParameter));
        mockRepo.Verify(repo => repo.GetAllBooks(default), Times.Once);
    }
    #endregion

    #region AddBook
    [Test]
    public async Task AddBook_WhenCalled_ValidatesAndAddsBook()
    {
        // Arrange

        var bookToAdd = new Book("New Book", "New Author", TypeOfBook.ScienceFiction, DateTime.Now);

        mockValidator
            .Setup(validator => validator.Validate(bookToAdd))
            .Returns(new ValidationResult());

        // Act
        ResultResponse<Book> resultFromAddingBook = await _libraryService.AddBook(bookToAdd);

        // Assert,
        mockValidator.Verify(validator => validator.Validate(bookToAdd), Times.Once);
        mockRepo.Verify(repo => repo.AddBook(bookToAdd, default), Times.Once);
        Assert.That(resultFromAddingBook.Status, Is.True);
    }

    [Test]
    public async Task AddBook_WhenCalled_InValidatesAndReturnFailed()
    {
        // Arrange

        var bookToAdd = new Book("", "New Author", TypeOfBook.ScienceFiction, DateTime.Now);

        mockValidator
            .Setup(validator => validator.Validate(bookToAdd))
            .Returns(new ValidationResult(new List<ValidationFailure>
            {
            new ValidationFailure("Title", "Title is required"),
            }));

        // Act
        ResultResponse<Book> resultFromAddingBook = await _libraryService.AddBook(bookToAdd);

        // Assert
        mockValidator.Verify(validator => validator.Validate(bookToAdd), Times.Once);
        mockRepo.Verify(repo => repo.AddBook(bookToAdd, default), Times.Never);

        Assert.Multiple(() =>
        {
            Assert.That(resultFromAddingBook.Status, Is.False);
            Assert.That(resultFromAddingBook.Reason, Is.EqualTo("Book is not valid. Please check all the fields! Title is required "));
        });
    }
    #endregion

    #region RemoveBook

    [TestCaseSource(typeof(DataTestCase), nameof(DataTestCase.TestCaseDataListBook))]
    public async Task RemoveBook_WhenCalled_RemoveBookFromDb(List<Book> listFromParameter)
    {
        //Arrange
        mockRepo.Setup(x => x.GetAllBooks(default)).ReturnsAsync(listFromParameter);

        var bookToRemove = listFromParameter[0];

        //Act
        ResultResponse<Book> resultFromRemove = await _libraryService.RemoveBook(bookToRemove.Id);

        //Assert
        mockRepo.Verify(repo => repo.GetAllBooks(default), Times.Once);
        mockRepo.Verify(repo => repo.RemoveBook(bookToRemove, default), Times.Once);
        Assert.That(resultFromRemove.Status, Is.True);
    }

    [TestCaseSource(typeof(DataTestCase), nameof(DataTestCase.TestCaseDataEmptyListBook))]
    public async Task RemoveBook_WhenCalled_ReturnFailed(List<Book> listFromParameter)
    {
        //Arrange
        mockRepo.Setup(x => x.GetAllBooks(default)).ReturnsAsync(listFromParameter);

        var bookToRemove = new Book("Title3", "Author3", TypeOfBook.Romance, DateTime.Now) { Id = 5 };

        //Act
        ResultResponse<Book> resultFromRemove = await _libraryService.RemoveBook(bookToRemove.Id);

        //Assert
        mockRepo.Verify(repo => repo.GetAllBooks(default), Times.Once);
        mockRepo.Verify(repo => repo.RemoveBook(bookToRemove, default), Times.Never);

        Assert.Multiple(() =>
        {
            Assert.That(resultFromRemove.Status, Is.False);
            Assert.That(resultFromRemove.Reason, Is.EqualTo("Book is null."));
        });
    }
    #endregion

    #region UpdateBook
    [Test]
    public async Task UpdateBook_WhenCalled_UpdatesBookInDB()
    {
        // Arrange
        var bookToUpdate = new Book("Updated Title", "Updated Author", TypeOfBook.Fantasy, DateTime.Now) { Id = 1 };

        var existingBook = new Book("Old Title", "Old Author", TypeOfBook.Romance, DateTime.Now) { Id = 1 };

        mockRepo.Setup(repo => repo.GetAllBooks(default)).ReturnsAsync(new List<Book> { existingBook });

        // Act
        ResultResponse<Book> resultFromUpdate = await _libraryService.UpdateBook(bookToUpdate);

        // Assert
        mockRepo.Verify(repo => repo.GetAllBooks(default), Times.Once);
        mockRepo.Verify(repo => repo.UpdateBook(It.IsAny<Book>(), default), Times.Once);
        Assert.That(resultFromUpdate.Status, Is.True);
    }

    [TestCaseSource(typeof(DataTestCase), nameof(DataTestCase.TestCaseDataUpdateLibraryService))]
    public async Task UpdateBook_WhenCalled_UpdatesBookWithEmptyFields(Book bookFromParameter, string expectedTitle,
        string expectedAuthor, TypeOfBook expectedTypeOfBook, DateTime expectedDateTime)
    {
        // Arrange
        var existingBook = new Book("Old Title", "Old Author", TypeOfBook.Romance, new DateTime(1999, 12, 12)) { Id = 1 };

        mockRepo.Setup(repo => repo.GetAllBooks(default)).ReturnsAsync(new List<Book> { existingBook });

        // Act
        ResultResponse<Book> resultFromUpdate = await _libraryService.UpdateBook(bookFromParameter);

        // Assert
        mockRepo.Verify(repo => repo.GetAllBooks(default), Times.Once);
        mockRepo.Verify(repo => repo.UpdateBook(It.IsAny<Book>(), default), Times.Once);

        Assert.That(resultFromUpdate.Status, Is.True);
        Assert.Multiple(() =>
        {
            Assert.That(bookFromParameter.Title, Is.EqualTo(expectedTitle));
            Assert.That(bookFromParameter.Author, Is.EqualTo(expectedAuthor));
            Assert.That(bookFromParameter.TypeBook, Is.EqualTo(expectedTypeOfBook));
            Assert.That(bookFromParameter.ReleaseDate, Is.EqualTo(expectedDateTime));
        });
    }

    [Test]
    public async Task UpdateBook_WhenCalledNull_ReturnFailedStatus()
    {
        // Arrange
        var existingBook = new Book("Old Title", "Old Author", TypeOfBook.Romance, DateTime.Now) { Id = 1 };

        mockRepo.Setup(repo => repo.GetAllBooks(default)).ReturnsAsync(new List<Book> { existingBook });

        // Act
        ResultResponse<Book> resultFromUpdate = await _libraryService.UpdateBook(null);

        // Assert
        mockRepo.Verify(repo => repo.GetAllBooks(default), Times.Never);
        mockRepo.Verify(repo => repo.UpdateBook(It.IsAny<Book>(), default), Times.Never);
        Assert.Multiple(() =>
        {
            Assert.That(resultFromUpdate.Status, Is.False);
            Assert.That(resultFromUpdate.Reason, Is.EqualTo("Book for update is null!"));
        });
    }

    [Test]
    public async Task UpdateBook_WhenCalledInexistentBook_ReturnFailedStatus()
    {
        // Arrange
        var bookToUpdate = new Book("Test Title", "Updated Author", TypeOfBook.Fantasy, DateTime.Now) { Id = 2 };
        var existingBook = new Book("Test Title", "Old Author", TypeOfBook.Romance, DateTime.Now) { Id = 1 };

        mockRepo.Setup(repo => repo.GetAllBooks(default)).ReturnsAsync(new List<Book> { existingBook });

        // Act
        ResultResponse<Book> resultFromUpdate = await _libraryService.UpdateBook(bookToUpdate);

        // Assert
        mockRepo.Verify(repo => repo.GetAllBooks(default), Times.Once);
        mockRepo.Verify(repo => repo.UpdateBook(It.IsAny<Book>(), default), Times.Never);
        Assert.Multiple(() =>
        {
            Assert.That(resultFromUpdate.Status, Is.False);
            Assert.That(resultFromUpdate.Reason, Is.EqualTo("Book with id: 2 not found."));
        });
    }
    #endregion

    #region FindBookById
    [TestCaseSource(typeof(DataTestCase), nameof(DataTestCase.TestCaseDataListBook))]
    public async Task FindBookById_WhenCalled_ReturnsBookById(List<Book> bookFromParameter)
    {
        // Arrange
        mockRepo.Setup(repo => repo.GetAllBooks(default)).ReturnsAsync(bookFromParameter);
        var bookToFind = bookFromParameter[1];
        bookToFind.Id = 2;

        // Act
        var result = await _libraryService.FindBookById(2);

        // Assert
        Assert.That(result, Is.EqualTo(bookToFind));
        mockRepo.Verify(repo => repo.GetAllBooks(default), Times.Once);
    }

    [Test]
    public async Task FindBookById_WhenCalledInexistentBook_ReturnsNull()
    {
        // Arrange
        mockRepo.Setup(repo => repo.GetAllBooks(default)).ReturnsAsync(new List<Book>());

        // Act
        var result = await _libraryService.FindBookById(1);

        // Assert
        Assert.That(result, Is.Null);
        mockRepo.Verify(repo => repo.GetAllBooks(default), Times.Once);
    }

    [TestCaseSource(typeof(DataTestCase), nameof(DataTestCase.TestCaseDataListBook))]
    public async Task FindBookByAuthorAndTitle_WhenCalled_ReturnsBooksByAuthorAndTitle(List<Book> listFromParameter)
    {
        // Arrange
        mockRepo.Setup(repo => repo.GetAllBooks(default)).ReturnsAsync(listFromParameter);

        // Act
        var result = await _libraryService.FindBookByAuthorAndTitle("Test Author", "Test Title Book2");

        // Assert
        Assert.That(result, Is.EqualTo(new List<Book> { listFromParameter[1] }));
        mockRepo.Verify(repo => repo.GetAllBooks(default), Times.Once);
    }

    [Test]
    public async Task FindBookByAuthorAndTitle_WhenCalledInexistentBooks_ReturnsEmptyList()
    {
        // Arrange
        mockRepo.Setup(repo => repo.GetAllBooks(default)).ReturnsAsync(new List<Book>());

        // Act
        var result = await _libraryService.FindBookByAuthorAndTitle("Nonexistent Author", "Nonexistent Title");

        // Assert
        Assert.That(result, Is.Empty);
        mockRepo.Verify(repo => repo.GetAllBooks(default), Times.Once);
    }
    #endregion

    #region BorrowBook
    [Test]
    public async Task BorrowBook_WhenCalled_ReturnSuccessResponse()
    {
        //Arrange
        var bookToBorrow = new Book("Test Title", "Test Author", TypeOfBook.Fantasy, DateTime.Now) { Id = 1 };

        mockRepo.Setup(repo => repo.GetAllBooks(default)).ReturnsAsync(new List<Book> { bookToBorrow });

        //Act
        ResultResponse<Book> resultFromBorrow = await _libraryService.BorrowBook(bookToBorrow.Id);

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(bookToBorrow.Borrowed, Is.True);
            Assert.That(resultFromBorrow.Status, Is.True);
        });
        mockRepo.Verify(repo => repo.UpdateBook(bookToBorrow, default), Times.Once);
    }

    [Test]
    public async Task BorrowBook_WhenCalledInexistentBook_ReturnFailedResponse()
    {
        //Arrange
        var bookToBorrow = new Book("Test Title", "Test Author", TypeOfBook.Fantasy, DateTime.Now) { Id = 1 };

        mockRepo.Setup(repo => repo.GetAllBooks(default)).ReturnsAsync(new List<Book>());

        //Act
        ResultResponse<Book> resultFromBorrow = await _libraryService.BorrowBook(bookToBorrow.Id);

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(bookToBorrow.Borrowed, Is.False);
            Assert.That(resultFromBorrow.Status, Is.False);
            Assert.That(resultFromBorrow.Reason, Is.EqualTo("Book not found."));
        });

        mockRepo.Verify(repo => repo.UpdateBook(bookToBorrow, default), Times.Never);
    }

    [Test]
    public async Task BorrowBook_WhenCalledBorrowedBook_ReturnFailedResponse()
    {
        //Arrange
        var bookToBorrow = new Book("Test Title", "Test Author",
            TypeOfBook.Fantasy, DateTime.Now)
        {
            Id = 1,
            Borrowed = true
        };

        mockRepo.Setup(repo => repo.GetAllBooks(default)).ReturnsAsync(new List<Book> { bookToBorrow });

        //Act
        ResultResponse<Book> resultFromBorrow = await _libraryService.BorrowBook(bookToBorrow.Id);

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(bookToBorrow.Borrowed, Is.True);
            Assert.That(resultFromBorrow.Status, Is.False);
            Assert.That(resultFromBorrow.Reason, Is.EqualTo("The Book is already borrowed!"));
        });

        mockRepo.Verify(repo => repo.UpdateBook(bookToBorrow, default), Times.Never);
    }

    #endregion

    #region ReturnBook
    [Test]
    public async Task ReturnBook_WhenCalled_ReturnSuccessResponse()
    {
        //Arrange
        var bookToReturn = new Book("Test Title", "Test Author",
            TypeOfBook.Fantasy, DateTime.Now)
        {
            Id = 1,
            Borrowed = true
        };

        mockRepo.Setup(repo => repo.GetAllBooks(default)).ReturnsAsync(new List<Book> { bookToReturn });

        //Act
        ResultResponse<Book> resultFromReturn = await _libraryService.ReturnBook(bookToReturn.Id);

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(bookToReturn.Borrowed, Is.False);
            Assert.That(resultFromReturn.Status, Is.True);
        });

        mockRepo.Verify(repo => repo.UpdateBook(bookToReturn, default), Times.Once);
    }

    [Test]
    public async Task ReturnBook_WhenCalledInexistentBook_ReturnFailedResponse()
    {
        //Arrange
        var bookToReturn = new Book("Test Title", "Test Author", TypeOfBook.Fantasy, DateTime.Now)
        {
            Id = 1,
            Borrowed = true
        };

        mockRepo.Setup(repo => repo.GetAllBooks(default)).ReturnsAsync(new List<Book>());

        //Act
        ResultResponse<Book> resultFromReturn = await _libraryService.BorrowBook(bookToReturn.Id);

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(bookToReturn.Borrowed, Is.True);
            Assert.That(resultFromReturn.Status, Is.False);
            Assert.That(resultFromReturn.Reason, Is.EqualTo("Book not found."));
        });

        mockRepo.Verify(repo => repo.UpdateBook(bookToReturn, default), Times.Never);
    }

    [Test]
    public async Task ReturnBook_WhenCalledReturnedBook_ReturnFailedResponse()
    {
        //Arrange
        var bookToReturn = new Book("Test Title", "Test Author",
            TypeOfBook.Fantasy, DateTime.Now)
        {
            Id = 1,
            Borrowed = false
        };

        mockRepo.Setup(repo => repo.GetAllBooks(default)).ReturnsAsync(new List<Book> { bookToReturn });

        //Act
        ResultResponse<Book> resultFromReturn = await _libraryService.ReturnBook(bookToReturn.Id);

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(bookToReturn.Borrowed, Is.False);
            Assert.That(resultFromReturn.Status, Is.False);
            Assert.That(resultFromReturn.Reason, Is.EqualTo("The Book is already returned!"));
        });

        mockRepo.Verify(repo => repo.UpdateBook(bookToReturn, default), Times.Never);
    }
    #endregion

    #region ChooseBothByGenre
    [TestCaseSource(typeof(DataTestCase), nameof(DataTestCase.TestCaseDataListBook))]
    public async Task ChooseBookByGenre_WhenCalled_ReturnsBooksByGenre(List<Book> listFromParameter)
    {
        // Arrange
        mockRepo.Setup(repo => repo.GetAllBooks(default)).ReturnsAsync(listFromParameter);

        // Act
        var result = await _libraryService.ChooseBookByGenre(TypeOfBook.Horror);

        // Assert
        Assert.Multiple(() =>
        {
            Assert.That(result.Count(), Is.EqualTo(2));
            Assert.That(result.All(b => b.TypeBook == TypeOfBook.Horror));
        });
        mockRepo.Verify(repo => repo.GetAllBooks(default), Times.Once);
    }

    [TestCaseSource(typeof(DataTestCase), nameof(DataTestCase.TestCaseDataListBook))]
    public async Task ChooseBookByGenre_WhenCalledInexistentTypeOfBookInDB_ReturnsEmptyList(List<Book> listFromParameter)
    {
        mockRepo.Setup(repo => repo.GetAllBooks(default)).ReturnsAsync(listFromParameter);

        // Act
        var result = await _libraryService.ChooseBookByGenre(TypeOfBook.PsychologicalDrama);

        // Assert
        Assert.Multiple(() =>
        {
            Assert.That(result, Is.Empty);
            Assert.That(result.Count(), Is.EqualTo(0));
        });

        mockRepo.Verify(repo => repo.GetAllBooks(default), Times.Once);
    }
    #endregion
}