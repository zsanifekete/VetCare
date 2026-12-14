
namespace VetCare.Domain.Entities;

public class Breed
{
    public Guid Id { get; private set; } = Guid.NewGuid();

    public Guid SpeciesId { get; set; }

    public string Name { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
}
