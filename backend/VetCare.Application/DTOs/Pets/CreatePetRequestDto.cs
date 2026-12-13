using VetCare.Domain.Enums;

namespace VetCare.Application.DTOs.Pets;

public class CreatePetRequestDto
{
    public string? OwnerId { get; set; }

    public string Name { get; set; } = string.Empty;

    public PetSpecies Species { get; set; }

    public string? Breed { get; set; }

    public PetGender Gender { get; set; } = PetGender.Unknown;

    public DateOnly? DateOfBirth { get; set; }

    public decimal? Weight { get; set; }

    public string? Color { get; set; }

    public string? MicrochipNumber { get; set; }
}