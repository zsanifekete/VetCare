
using FluentValidation;
using VetCare.Application.DTOs.Pets;
using VetCare.Domain.Enums;

namespace VetCare.Application.Validators.Pets;

public class CreatePetRequestValidator : AbstractValidator<CreatePetRequestDto>
{
    public CreatePetRequestValidator()
    {
        RuleFor(p => p.Name)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(p => p.SpeciesId)
            .NotEmpty()
            .WithMessage("Species is required.");

        RuleFor(p => p.BreedId)
            .Must(id => !id.HasValue || id.Value != Guid.Empty)
            .WithMessage("Invalid breed ID.");

        RuleFor(p => p.Gender)
            .IsInEnum();

        RuleFor(p => p.DateOfBirth)
            .Must(date => !date.HasValue ||
                date.Value <= DateOnly.FromDateTime(DateTime.UtcNow))
            .WithMessage("Date of birth cannot be in the future.");

        RuleFor(p => p.Weight)
            .GreaterThan(0)
            .When(p => p.Weight.HasValue);

        RuleFor(p => p.Color)
            .MaximumLength(50);

        RuleFor(p => p.MicrochipNumber)
            .MaximumLength(50);

        RuleFor(p => p.OwnerId)
            .NotEmpty()
            .When(p => p.OwnerId is not null);
    }
}
