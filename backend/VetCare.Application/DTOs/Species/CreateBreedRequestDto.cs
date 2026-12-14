
namespace VetCare.Application.DTOs.Species;

public class CreateBreedRequestDto
{
    public Guid SpeciesId { get; set; }

    public string Name { get; set; } = string.Empty;
}
