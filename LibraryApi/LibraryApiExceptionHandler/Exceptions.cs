namespace LibraryApi.LibraryApiExceptionHandler;

public class BookNotFoundException : Exception
{
    public BookNotFoundException(string message) : base(message) { }
}

public class BadRequestException : Exception
{
    public BadRequestException(string message) : base(message) { }
}
