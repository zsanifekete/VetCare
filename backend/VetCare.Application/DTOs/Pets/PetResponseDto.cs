
using VetCare.Domain.Enums;

namespace VetCare.Application.DTOs.Pets;

public class PetResponseDto
{
    public Guid Id { get; set; }

    public string OwnerId { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public Guid SpeciesId { get; set; }

    public string SpeciesName { get; set; } = string.Empty;

    public Guid? BreedId { get; set; }

    public string? BreedName { get; set; }

    public PetGender Gender { get; set; }

    public DateOnly? DateOfBirth { get; set; }

    public decimal? Weight { get; set; }

    public string? Color { get; set; }

    public string? MicrochipNumber { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}
