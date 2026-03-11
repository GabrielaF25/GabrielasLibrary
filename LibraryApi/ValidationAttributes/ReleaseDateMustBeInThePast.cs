using System.ComponentModel.DataAnnotations;

namespace LibraryApi.ValidationAttributes;

public class ReleaseDateMustBeInThePast : ValidationAttribute
{
    public ReleaseDateMustBeInThePast() {
        ErrorMessage = "The release date must be in the past! ";
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if(value is DateTime releaseDate)
        {
            if(releaseDate.Date > DateTime.UtcNow.Date)
            {
                return new ValidationResult(ErrorMessage);
            }
            return  ValidationResult.Success;
        }

        return new ValidationResult("Invalid date format");
    }
}
