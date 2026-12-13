using FluentValidation;
using VetCare.Application.DTOs.Owners;

namespace VetCare.Application.Validators.Owners;

public class UpdateOwnerRequestValidator
    : AbstractValidator<UpdateOwnerRequestDto>
{
    public UpdateOwnerRequestValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.LastName)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.PhoneNumber)
            .MaximumLength(20)
            .When(x => !string.IsNullOrWhiteSpace(x.PhoneNumber));
    }
}