using FluentValidation;
using FluentValidation.Results;
using GabrielasLibrary.Entities;

namespace GabrielasLibrary.ValidateEntities;

public class ValidateBookClass : AbstractValidator<Book?>
{
    protected override bool PreValidate(ValidationContext<Book?> context, ValidationResult result)
    {
        if(context.InstanceToValidate is null)
        {
            result.Errors.Add(new ValidationFailure(nameof(Book), "Book object cannot be null"));
            return false;
        }
        return true;
    }

    public ValidateBookClass()
    {
            RuleFor(book => book!.Title)
                .NotEmpty()
                .WithMessage("Title cannot be empty!")
                .Length(3, 100)
                .WithMessage("Title must be between 3 and 100 characters.");

            RuleFor(book => book!.Author)
                .NotEmpty()
                .WithMessage("Author cannot be empty!")
                .Matches(@"^[\p{L}\s\-\.]+$")
                .WithMessage("Author name must contain only letters, spaces, '.' and '-'.")
                .Length(3, 50)
                .WithMessage("Author name must be between 3 and 50 characters.");

            RuleFor(book => book!.TypeBook)
                .IsInEnum()
                .WithMessage("Type of book must be a valid enum value.");

            RuleFor(book => book!.ReleaseDate)
                .LessThanOrEqualTo(_ => DateTime.Now)
                .WithMessage("Release date cannot be in the future.");

            RuleFor(book => book!.Description)
                .Length(0,300)
                .WithMessage("Description must be less than 300 characters.");
    }
}
