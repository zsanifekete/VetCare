
using FluentValidation;
using VetCare.Application.DTOs.Species;

namespace VetCare.Application.Validators.Species;

public class CreateSpeciesRequestValidator
    : AbstractValidator<CreateSpeciesRequestDto>
{
    public CreateSpeciesRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(100);
    }
}
