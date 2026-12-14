
namespace VetCare.Application.DTOs.Species;

public class SpeciesResponseDto
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public bool IsActive { get; set; }
}
