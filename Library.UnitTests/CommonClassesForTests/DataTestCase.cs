using GabrielasLibrary.Entities;

namespace Library.UnitTests.CommonClassesForTests;

public static class DataTestCase
{
    public static IEnumerable<TestCaseData> TestCaseDataEmptyListBook()
    {
        yield return new TestCaseData(
           new List<Book>() { }
        );
    }
    public static IEnumerable<TestCaseData> TestCaseDataListBook()
    {
        yield return new TestCaseData(
             new List<Book>()
             {
                new Book("Test Title Book1", "Test Author", TypeOfBook.Fantasy, new DateTime(1999, 12, 12)),
                new Book("Test Title Book2", "Test Author", TypeOfBook.Romance, new DateTime(2002, 12, 12)),
                new Book("Test Title Book3", "Test Author", TypeOfBook.Horror, new DateTime(2014, 12, 12)),
                new Book("Test Title Book4", "Test Author", TypeOfBook.Horror, new DateTime(2015, 12, 12)),
             }
        );
    }

    public static IEnumerable<TestCaseData> TestCaseDataUpdateLibraryService()
    {
        yield return new TestCaseData(new Book("", "Updated Author", TypeOfBook.Fantasy, new DateTime(1999, 12, 12)) { Id = 1 },
            "Old Title", "Updated Author", TypeOfBook.Fantasy, new DateTime(1999, 12, 12));
        yield return new TestCaseData(new Book("Test Title", "", TypeOfBook.Fantasy, new DateTime(1999, 12, 12)) { Id = 1 },
            "Test Title", "Old Author", TypeOfBook.Fantasy, new DateTime(1999, 12, 12));
        yield return new TestCaseData(new Book("Test Title", "Updated Author", TypeOfBook.Unknown, new DateTime(1999, 12, 17)) { Id = 1 },
            "Test Title", "Updated Author", TypeOfBook.Romance, new DateTime(1999, 12, 17));
        DateTime releaseDate = default;
        yield return new TestCaseData(new Book("Test Title", "Updated Author", TypeOfBook.Fantasy, releaseDate) { Id = 1 },
            "Test Title", "Updated Author", TypeOfBook.Fantasy, new DateTime(1999, 12, 12));
        yield return new TestCaseData(new Book("", "", TypeOfBook.Unknown, releaseDate) { Id = 1 },
            "Old Title", "Old Author", TypeOfBook.Romance, new DateTime(1999, 12, 12));
    }

}
