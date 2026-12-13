
using FluentValidation;
using VetCare.Application.DTOs.Authentication;

namespace VetCare.Application.Validators.Authentication;

public class RegisterRequestValidator : AbstractValidator<RegisterRequestDto>
{
    public RegisterRequestValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.LastName)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(256);

        RuleFor(x => x.Password)
            .NotEmpty();

        RuleFor(x => x.ConfirmPassword)
            .NotEmpty()
            .Equal(x => x.Password)
            .WithMessage("Passwords do not match.");

        RuleFor(x => x.Role)
            .NotEmpty()
            .Must(role => role == "PetOwner" || role == "Assistant")
            .WithMessage("Only PetOwner and Assistant roles are allowed during registration.");
    }
}
