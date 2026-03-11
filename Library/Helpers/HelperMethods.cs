using GabrielasLibrary.Entities;

namespace GabrielasLibrary.Helpers;

public static class HelperMethods
{
    public static TypeOfBook GetBookType(string typeOfBook)
    {
        if(Enum.TryParse<TypeOfBook>(typeOfBook, out var parsed) && Enum.IsDefined(typeof(TypeOfBook), parsed))
        {
            return parsed;
        }

        throw new ArgumentException($"Invalid book type: {typeOfBook}.");
    }
    public static int GetIdFromString(string input)
    {
        if (int.TryParse(input, out var parsed))
        {
            return parsed;
        }

        throw new ArgumentException($"Invalid ID: {input}. Please enter a valid integer.");
    }
    public static DateTime GetReleaseDate(string input)
    { 
        if (DateTime.TryParse(input, out var date))
        {
            return date;
        }

        throw new ArgumentException($"Invalid date: {input}. Please enter a valid date in the format MM/DD/YYYY.");
    }
}
