
using FluentValidation;
using VetCare.Application.DTOs.MedicalRecords;
using VetCare.Domain.Enums;

namespace VetCare.Application.Validators.MedicalRecords;

public class CreateMedicalRecordRequestValidator
    : AbstractValidator<CreateMedicalRecordRequestDto>
{
    public CreateMedicalRecordRequestValidator()
    {
        RuleFor(x => x.PetId)
            .NotEmpty()
            .WithMessage("Pet ID is required.");

        RuleFor(x => x.RecordType)
            .IsInEnum()
            .WithMessage("Invalid medical record type.");

        RuleFor(x => x.Title)
            .NotEmpty()
            .WithMessage("Title is required.")
            .MaximumLength(200)
            .WithMessage("Title cannot exceed 200 characters.");

        RuleFor(x => x.Description)
            .NotEmpty()
            .WithMessage("Description is required.")
            .MaximumLength(4000)
            .WithMessage("Description cannot exceed 4000 characters.");

        RuleFor(x => x.RecordedAt)
            .Must(date => date.Kind == DateTimeKind.Utc)
            .WithMessage("Recorded date must be in UTC.")
            .Must(date => date <= DateTime.UtcNow)
            .WithMessage("Recorded date cannot be in the future.");
    }
}
