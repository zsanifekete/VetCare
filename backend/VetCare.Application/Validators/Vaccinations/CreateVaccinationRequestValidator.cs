using FluentValidation;
using VetCare.Application.DTOs.Vaccinations;

namespace VetCare.Application.Validators.Vaccinations;

public class CreateVaccinationRequestValidator
    : AbstractValidator<CreateVaccinationRequestDto>
{
    public CreateVaccinationRequestValidator()
    {
        RuleFor(x => x.PetId)
            .NotEmpty();

        RuleFor(x => x.VaccineName)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.VaccinationType)
            .IsInEnum();

        RuleFor(x => x.AdministeredAt)
            .NotEmpty()
            .Must(date => date.Kind == DateTimeKind.Utc)
            .WithMessage("The administration date must be in UTC.")
            .Must(date => date <= DateTime.UtcNow)
            .WithMessage("The administration date cannot be in the future.");

        RuleFor(x => x.NextDueDate)
            .Must((request, nextDueDate) =>
                !nextDueDate.HasValue ||
                nextDueDate.Value >= request.AdministeredAt)
            .WithMessage(
                "The next due date cannot be earlier than the administration date.");

        RuleFor(x => x.Notes)
            .MaximumLength(4000);
    }
}
