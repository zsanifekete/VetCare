using FluentValidation;
using VetCare.Application.DTOs.Pets;

namespace VetCare.Application.Validators.Pets;

public class UpdatePetRequestValidator : AbstractValidator<UpdatePetRequestDto>
{
    public UpdatePetRequestValidator()
    {
        RuleFor(p => p.Name)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(p => p.Species)
            .IsInEnum();

        RuleFor(p => p.Breed)
            .MaximumLength(100);

        RuleFor(p => p.Gender)
            .IsInEnum();

        RuleFor(p => p.DateOfBirth)
            .Must(date => !date.HasValue || date.Value <= DateOnly.FromDateTime(DateTime.UtcNow))
            .WithMessage("Date of birth cannot be in the future.");

        RuleFor(p => p.Weight)
            .GreaterThan(0)
            .When(p => p.Weight.HasValue);

        RuleFor(p => p.Color)
            .MaximumLength(50);

        RuleFor(p => p.MicrochipNumber)
            .MaximumLength(50);
    }
}