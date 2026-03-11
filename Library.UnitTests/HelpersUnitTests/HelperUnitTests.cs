namespace Library.UnitTests.HelpersUnitTests;

public class HelperUnitTests
{
    [Test]
    public void GetBookType_ValidInput_ReturnsCorrectEnum()
    {
        // Arrange
        string input = "Fantasy";

        // Act
        var result = GabrielasLibrary.Helpers.HelperMethods.GetBookType(input);

        // Assert
        Assert.That(result, Is.EqualTo(GabrielasLibrary.Entities.TypeOfBook.Fantasy));
    }

    [Test]
    public void GetBookType_InvalidInput_ThrowsArgumentException()
    {
        // Arrange
        string input = "InvalidType";

        // Act & Assert
        var ex = Assert.Throws<ArgumentException>(() => GabrielasLibrary.Helpers.HelperMethods.GetBookType(input));
        Assert.That(ex.Message, Is.EqualTo($"Invalid book type: {input}."));
    }

    [Test]
    public void GetIdFromString_ValidInput_ReturnsInteger()
    {
        // Arrange
        string input = "123";

        // Act
        var result = GabrielasLibrary.Helpers.HelperMethods.GetIdFromString(input);

        // Assert
        Assert.That(result, Is.EqualTo(123));
    }

    [Test]
    public void GetIdFromString_InvalidInput_ThrowsArgumentException()
    {
        // Arrange
        string input = "abc";

        // Act & Assert
        var ex = Assert.Throws<ArgumentException>(() => GabrielasLibrary.Helpers.HelperMethods.GetIdFromString(input));
        Assert.That(ex.Message, Is.EqualTo($"Invalid ID: {input}. Please enter a valid integer."));
    }

    [Test]
    public void GetReleaseDate_ValidInput_ReturnsDateTime()
    {
        // Arrange
        string input = "2023-10-05";

        // Act
        var result = GabrielasLibrary.Helpers.HelperMethods.GetReleaseDate(input);

        // Assert
        Assert.That(result, Is.EqualTo(new DateTime(2023, 10, 5)));

    }
    [Test]
    public void GetReleaseDate_InvalidInput_ThrowsArgumentException()
    {
        // Arrange
        string input = "invalid-date";

        // Act & Assert
        var ex = Assert.Throws<ArgumentException>(() => GabrielasLibrary.Helpers.HelperMethods.GetReleaseDate(input));
        Assert.That(ex.Message, Is.EqualTo($"Invalid date: {input}. Please enter a valid date in the format MM/DD/YYYY."));
    }
}
