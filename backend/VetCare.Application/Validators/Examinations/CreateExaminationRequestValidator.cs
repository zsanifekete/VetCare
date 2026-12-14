
using FluentValidation;
using VetCare.Application.DTOs.Examinations;
using VetCare.Domain.Enums;

namespace VetCare.Application.Validators.Examinations;

public class CreateExaminationRequestValidator
    : AbstractValidator<CreateExaminationRequestDto>
{
    public CreateExaminationRequestValidator()
    {
        RuleFor(e => e.PetId)
            .NotEmpty();

        RuleFor(e => e.ExaminationDate)
            .NotEmpty()
            .Must(date => date.Kind == DateTimeKind.Utc)
            .WithMessage("Examination date must be in UTC.")
            .Must(date => date <= DateTime.UtcNow)
            .WithMessage("Examination date cannot be in the future.");

        RuleFor(e => e.ExaminationType)
            .IsInEnum();

        RuleFor(e => e.Diagnosis)
            .MaximumLength(2000);

        RuleFor(e => e.Treatment)
            .MaximumLength(2000);

        RuleFor(e => e.Notes)
            .MaximumLength(4000);
    }
}
