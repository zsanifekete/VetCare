using Microsoft.EntityFrameworkCore;
using VetCare.Domain.Entities;
using VetCare.Infrastructure.Persistence;

namespace VetCare.Tests.Helpers;

public static class PetTestData
{
    public static readonly Guid DogSpeciesId =
        Guid.Parse("10000000-0000-0000-0000-000000000001");

    private static readonly IReadOnlyDictionary<string, Guid> BreedIds =
        new Dictionary<string, Guid>
        {
            ["Beagle"] = Guid.Parse("20000000-0000-0000-0000-000000000001"),
            ["Border Collie"] = Guid.Parse("20000000-0000-0000-0000-000000000002"),
            ["Bulldog"] = Guid.Parse("20000000-0000-0000-0000-000000000003"),
            ["German Shepherd"] = Guid.Parse("20000000-0000-0000-0000-000000000004"),
            ["Golden Retriever"] = Guid.Parse("20000000-0000-0000-0000-000000000005"),
            ["Labrador"] = Guid.Parse("20000000-0000-0000-0000-000000000006"),
            ["Mixed breed"] = Guid.Parse("20000000-0000-0000-0000-000000000007")
        };

    public static Guid GetBreedId(string name) =>
        BreedIds.TryGetValue(name, out var id)
            ? id
            : throw new ArgumentOutOfRangeException(
                nameof(name),
                name,
                "No test breed is configured with this name.");

    public static async Task SeedAsync(ApplicationDbContext context)
    {
        if (!await context.Species.AnyAsync(species =>
                species.Id == DogSpeciesId))
        {
            var species = new Species { Name = "Dog" };
            context.Species.Add(species);
            context.Entry(species).Property(item => item.Id).CurrentValue =
                DogSpeciesId;
        }

        foreach (var (name, id) in BreedIds)
        {
            if (await context.Breeds.AnyAsync(breed => breed.Id == id))
            {
                continue;
            }

            var breed = new Breed
            {
                SpeciesId = DogSpeciesId,
                Name = name
            };

            context.Breeds.Add(breed);
            context.Entry(breed).Property(item => item.Id).CurrentValue = id;
        }

        await context.SaveChangesAsync();
    }
}
