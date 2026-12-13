using VetCare.Domain.Enums;

namespace VetCare.Domain.Entities;

public class Pet
{
    public Guid Id { get; private set; } = Guid.NewGuid();

    public string OwnerId { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public PetSpecies Species { get; set; }

    public string? Breed { get; set; }

    public PetGender Gender { get; set; } = PetGender.Unknown;

    public DateOnly? DateOfBirth { get; set; }

    public decimal? Weight { get; set; }

    public string? Color { get; set; }

    public string? MicrochipNumber { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }
}