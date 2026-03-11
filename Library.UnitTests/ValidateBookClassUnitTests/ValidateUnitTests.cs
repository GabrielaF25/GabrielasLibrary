using GabrielasLibrary.Entities;
using GabrielasLibrary.ValidateEntities;
using System.ComponentModel.DataAnnotations;

namespace Library.UnitTests.ValidateBookClassUnitTests;

public class ValidateUnitTests
{
    private ValidateBookClass _validateBook;
    [SetUp]
    public void Setup()
    {
        _validateBook = new ValidateBookClass();
    }

    [Test]
    public void ValidateBook_WhenBookIsValid_ReturnsSuccess()
    {

        // Arrange
        var book = new Book("Valid Title", "Valid Author", TypeOfBook.Fantasy, new DateTime(2020, 1, 1));

        // Act
        var result = _validateBook.Validate(book);

        // Assert
        Assert.IsTrue(result.IsValid);
        Assert.That(result.Errors.Count, Is.EqualTo(0));
    }

    [Test]
    public void ValidateBook_WhenBookIsNull_ReturnsFailure()
    {
        // Arrange
        Book? book = null;

        // Act
        var result = _validateBook.Validate(book!);

        // Assert
        Assert.IsFalse(result.IsValid);
        Assert.Multiple(() =>
        {
            Assert.That(result.Errors.Count, Is.EqualTo(1));
            Assert.That(result.Errors[0].ErrorMessage, Is.EqualTo("Book object cannot be null"));
        });

    }

    [Test]
    public void ValidateBook_WhenTitleIsEmpty_ReturnsFailure()
    {
        // Arrange
        var book = new Book("", "Valid Author", TypeOfBook.Fantasy, new DateTime(2020, 1, 1));

        // Act
        var result = _validateBook.Validate(book);

        // Assert
        Assert.IsFalse(result.IsValid);
        Assert.Multiple(() =>
        {
            Assert.That(result.Errors.Count, Is.EqualTo(2));
            Assert.That(result.Errors[0].ErrorMessage, Is.EqualTo("Title cannot be empty!"));
            Assert.That(result.Errors[1].ErrorMessage, Is.EqualTo("Title must be between 3 and 100 characters."));
        });
    }

    [Test]
    public void ValidateBook_WhenTitleIsUnder3Characters_ReturnsFailure()
    {
        // Arrange
        var book = new Book("aa", "Valid Author", TypeOfBook.Fantasy, new DateTime(2020, 1, 1));

        // Act
        var result = _validateBook.Validate(book);

        // Assert
        Assert.IsFalse(result.IsValid);
        Assert.Multiple( () => 
        {
            Assert.That(result.Errors.Count, Is.EqualTo(1));
            Assert.That(result.Errors[0].ErrorMessage, Is.EqualTo("Title must be between 3 and 100 characters."));
        });
    }

    [Test]
    public void ValidateBook_WhenTitleIsAbove100Characters_ReturnsFailure()
    {
        // Arrange
        var longString = new string('a', 101);
        var book = new Book(longString, "Valid Author", TypeOfBook.Fantasy, new DateTime(2020, 1, 1));

        // Act
        var result = _validateBook.Validate(book);

        // Assert
        Assert.IsFalse(result.IsValid);
        Assert.Multiple(() =>
        {
            Assert.That(result.Errors.Count, Is.EqualTo(1));
            Assert.That(result.Errors[0].ErrorMessage, Is.EqualTo("Title must be between 3 and 100 characters."));
        });
    }

    [Test]
    public void ValidateBook_WhenAuthorIsEmpty_ReturnsFailure()
    {
        // Arrange
        var book = new Book("Valid Title", "", TypeOfBook.Fantasy, new DateTime(2020, 1, 1));

        // Act
        var result = _validateBook.Validate(book);

        // Assert
        Assert.IsFalse(result.IsValid);
        Assert.Multiple(() =>
        {
            Assert.That(result.Errors.Count, Is.EqualTo(3));
            Assert.That(result.Errors[0].ErrorMessage, Is.EqualTo("Author cannot be empty!"));
            Assert.That(result.Errors[1].ErrorMessage, Is.EqualTo("Author name must contain only letters, spaces and '-'."));
            Assert.That(result.Errors[2].ErrorMessage, Is.EqualTo("Author name must be between 3 and 50 characters."));
        });

    }

    [Test]
    public void ValidateBook_WhenAuthorHasDigits_ReturnsFailure()
    {
        // Arrange
        var book = new Book("Valid Title", "Author1", TypeOfBook.Fantasy, new DateTime(2020, 1, 1));

        // Act
        var result = _validateBook.Validate(book);

        // Assert
        Assert.IsFalse(result.IsValid);
        Assert.Multiple(() =>
        {
            Assert.That(result.Errors.Count, Is.EqualTo(1));
            Assert.That(result.Errors[0].ErrorMessage, Is.EqualTo("Author name must contain only letters, spaces and '-'."));
        });

    }

    [Test]
    public void ValidateBook_WhenAuthorIsUnder3Characters_ReturnsFailure()
    {
        // Arrange
        var book = new Book("Valid Title", "A", TypeOfBook.Fantasy, new DateTime(2020, 1, 1));

        // Act
        var result = _validateBook.Validate(book);

        // Assert
        Assert.IsFalse(result.IsValid);
        Assert.Multiple(() =>
        {
            Assert.That(result.Errors.Count, Is.EqualTo(1));
            Assert.That(result.Errors[0].ErrorMessage, Is.EqualTo("Author name must be between 3 and 50 characters."));
        });
    }

    [Test]
    public void ValidateBook_WhenAuthorIsAbove50Characters_ReturnsFailure()
    {
        // Arrange
        var longString = new string('a', 51);
        var book = new Book("Valid Title", longString, TypeOfBook.Fantasy, new DateTime(2020, 1, 1));

        // Act
        var result = _validateBook.Validate(book);

        // Assert
        Assert.IsFalse(result.IsValid);
        Assert.Multiple(() =>
        {
            Assert.That(result.Errors.Count, Is.EqualTo(1));
            Assert.That(result.Errors[0].ErrorMessage, Is.EqualTo("Author name must be between 3 and 50 characters."));
        });
    }

    [Test]
    public void ValidateBook_WhenTypeOfBookIsInvalid_ReturnsFailure()
    {
        // Arrange
        var book = new Book("Valid Title", "Valid Author", (TypeOfBook)999, new DateTime(2020, 1, 1));

        // Act
        var result = _validateBook.Validate(book);

        // Assert
        Assert.IsFalse(result.IsValid);
        Assert.Multiple(() =>
        {
            Assert.That(result.Errors.Count, Is.EqualTo(1));
            Assert.That(result.Errors[0].ErrorMessage, Is.EqualTo("Type of book must be a valid enum value."));
        });
    }

    [Test]

    public void ValidateBook_WhenReleaseDateIsInFuture_ReturnsFailure()
    {
        // Arrange
        var futureDate = DateTime.Now.AddDays(1);
        var book = new Book("Valid Title", "Valid Author",TypeOfBook.Fantasy, futureDate);

        // Act
        var result = _validateBook.Validate(book);

        // Assert
        Assert.IsFalse(result.IsValid);
        Assert.Multiple(() =>
        {
            Assert.That(result.Errors.Count, Is.EqualTo(1));
            Assert.That(result.Errors[0].ErrorMessage, Is.EqualTo("Release date cannot be in the future."));
        });
    }
}
