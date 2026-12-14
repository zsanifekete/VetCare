
using FluentValidation;
using VetCare.Application.DTOs.Appointments;

namespace VetCare.Application.Validators.Appointments;

public class UpdateAppointmentStatusRequestValidator
    : AbstractValidator<UpdateAppointmentStatusRequestDto>
{
    public UpdateAppointmentStatusRequestValidator()
    {
        RuleFor(x => x.Status)
            .IsInEnum()
            .WithMessage("Invalid appointment status.");
    }
}
