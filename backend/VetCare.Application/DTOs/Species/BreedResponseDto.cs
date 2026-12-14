
namespace VetCare.Application.DTOs.Species;

public class BreedResponseDto
{
    public Guid Id { get; set; }

    public Guid SpeciesId { get; set; }

    public string Name { get; set; } = string.Empty;

    public bool IsActive { get; set; }
}
