
using FluentValidation;
using VetCare.Application.DTOs.Appointments;

namespace VetCare.Application.Validators.Appointments;

public class CreateAppointmentRequestValidator
    : AbstractValidator<CreateAppointmentRequestDto>
{
    public CreateAppointmentRequestValidator()
    {
        RuleFor(x => x.PetId)
            .NotEmpty()
            .WithMessage("Pet is required.");

        RuleFor(x => x.VeterinarianId)
            .NotEmpty()
            .WithMessage("Veterinarian is required.");

        RuleFor(x => x.StartAt)
            .NotEmpty()
            .WithMessage("Start date is required.")
            .Must(date => date.Kind == DateTimeKind.Utc)
            .WithMessage("Start date must be in UTC.")
            .Must(date => date > DateTime.UtcNow)
            .WithMessage("Start date must be in the future.");

        RuleFor(x => x.EndAt)
            .NotEmpty()
            .WithMessage("End date is required.")
            .Must(date => date.Kind == DateTimeKind.Utc)
            .WithMessage("End date must be in UTC.")
            .GreaterThan(x => x.StartAt)
            .WithMessage("End date must be later than start date.");

        RuleFor(x => x.AppointmentType)
            .IsInEnum()
            .WithMessage("Invalid appointment type.");

        RuleFor(x => x.Reason)
            .MaximumLength(1000)
            .WithMessage("Reason cannot exceed 1000 characters.");
    }
}
