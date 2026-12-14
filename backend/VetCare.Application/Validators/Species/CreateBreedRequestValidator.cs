
using FluentValidation;
using VetCare.Application.DTOs.Species;

namespace VetCare.Application.Validators.Species;

public class CreateBreedRequestValidator
    : AbstractValidator<CreateBreedRequestDto>
{
    public CreateBreedRequestValidator()
    {
        RuleFor(x => x.SpeciesId)
            .NotEmpty();

        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(150);
    }
}
