
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Moq;
using VetCare.API.Services;
using VetCare.Application.DTOs.Pets;
using VetCare.Application.Exceptions;
using VetCare.Application.Validators.Pets;
using VetCare.Domain.Entities;
using VetCare.Domain.Enums;
using VetCare.Infrastructure.Identity;
using VetCare.Tests.Helpers;

namespace VetCare.Tests.Unit.Services;

public class PetServiceTests : IDisposable
{
    private readonly DatabaseFixture _database;
    private readonly Mock<UserManager<ApplicationUser>> _userManagerMock;
    private readonly PetService _service;

    private const string OwnerId = "test-owner-id";

    public PetServiceTests()
    {
        _database = new DatabaseFixture();

        var userStoreMock = new Mock<IUserStore<ApplicationUser>>();

        _userManagerMock = new Mock<UserManager<ApplicationUser>>(
            userStoreMock.Object,
            null!, null!, null!, null!, null!, null!, null!, null!);

        IValidator<CreatePetRequestDto> createValidator =
            new CreatePetRequestValidator();

        IValidator<UpdatePetRequestDto> updateValidator =
            new UpdatePetRequestValidator();

        _service = new PetService(
            _database.Context,
            _userManagerMock.Object,
            createValidator,
            updateValidator);
    }

    private static CreatePetRequestDto CreateValidRequest()
    {
        return new CreatePetRequestDto
        {
            Name = "Bodri",
            Species = Enum.GetValues<PetSpecies>().First(),
            Gender = PetGender.Unknown,
            Breed = "Labrador",
            DateOfBirth = new DateOnly(2020, 5, 10),
            Weight = 25.5m,
            Color = "Golden",
            MicrochipNumber = "123456789012345"
        };
    }

    private async Task SetupValidOwner()
    {
        var owner = new ApplicationUser
        {
            Id = OwnerId,
            UserName = "owner@test.com",
            Email = "owner@test.com",
            FirstName = "Test",
            LastName = "Owner",
            IsActive = true
        };

        _database.Context.Users.Add(owner);
        await _database.Context.SaveChangesAsync();

        _userManagerMock
            .Setup(x => x.FindByIdAsync(OwnerId))
            .ReturnsAsync(owner);

        _userManagerMock
            .Setup(x => x.IsInRoleAsync(owner, "PetOwner"))
            .ReturnsAsync(true);
    }

    [Fact]
    public async Task CreatePetAsync_ValidRequest_ShouldCreatePet()
    {
        // Arrange
        await SetupValidOwner();

        var request = CreateValidRequest();

        // Act
        var result = await _service.CreatePetAsync(request, OwnerId);

        // Assert
        Assert.NotEqual(Guid.Empty, result.Id);
        Assert.Equal(OwnerId, result.OwnerId);
        Assert.Equal("Bodri", result.Name);
        Assert.True(result.IsActive);

        var savedPet = await _database.Context.Pets.FindAsync(result.Id);

        Assert.NotNull(savedPet);
        Assert.Equal("Bodri", savedPet.Name);
    }

    [Fact]
    public async Task CreatePetAsync_OwnerDoesNotExist_ShouldThrowValidationException()
    {
        // Arrange
        _userManagerMock
            .Setup(x => x.FindByIdAsync(OwnerId))
            .ReturnsAsync((ApplicationUser?)null);

        var request = CreateValidRequest();

        // Act
        var act = () => _service.CreatePetAsync(request, OwnerId);

        // Assert
        await Assert.ThrowsAsync<ApplicationValidationException>(act);
    }

    [Fact]
    public async Task CreatePetAsync_OwnerIsInactive_ShouldThrowValidationException()
    {
        // Arrange
        var owner = new ApplicationUser
        {
            Id = OwnerId,
            IsActive = false
        };

        _userManagerMock
            .Setup(x => x.FindByIdAsync(OwnerId))
            .ReturnsAsync(owner);

        var request = CreateValidRequest();

        // Act
        var act = () => _service.CreatePetAsync(request, OwnerId);

        // Assert
        await Assert.ThrowsAsync<ApplicationValidationException>(act);
    }

    [Fact]
    public async Task CreatePetAsync_OwnerDoesNotHavePetOwnerRole_ShouldThrowValidationException()
    {
        // Arrange
        var owner = new ApplicationUser
        {
            Id = OwnerId,
            IsActive = true
        };

        _userManagerMock
            .Setup(x => x.FindByIdAsync(OwnerId))
            .ReturnsAsync(owner);

        _userManagerMock
            .Setup(x => x.IsInRoleAsync(owner, "PetOwner"))
            .ReturnsAsync(false);

        var request = CreateValidRequest();

        // Act
        var act = () => _service.CreatePetAsync(request, OwnerId);

        // Assert
        await Assert.ThrowsAsync<ApplicationValidationException>(act);
    }

    [Fact]
    public async Task CreatePetAsync_DuplicateMicrochipNumber_ShouldThrowConflictException()
    {
        // Arrange
        await SetupValidOwner();

        var existingPet = new Pet
        {
            OwnerId = OwnerId,
            Name = "Morzsi",
            Species = Enum.GetValues<PetSpecies>().First(),
            MicrochipNumber = "123456789012345"
        };

        _database.Context.Pets.Add(existingPet);
        await _database.Context.SaveChangesAsync();

        var request = CreateValidRequest();

        // Act
        var act = () => _service.CreatePetAsync(request, OwnerId);

        // Assert
        await Assert.ThrowsAsync<ConflictException>(act);
    }

    public void Dispose()
    {
        _database.Dispose();
    }


    [Fact]
    public async Task GetPetsAsync_ShouldReturnOnlyActivePets()
    {
        // Arrange
        await SetupValidOwner();

        var activePet = new Pet
        {
            OwnerId = OwnerId,
            Name = "Bodri",
            Species = Enum.GetValues<PetSpecies>().First(),
            IsActive = true
        };

        var inactivePet = new Pet
        {
            OwnerId = OwnerId,
            Name = "Morzsi",
            Species = Enum.GetValues<PetSpecies>().First(),
            IsActive = false
        };

        _database.Context.Pets.AddRange(activePet, inactivePet);
        await _database.Context.SaveChangesAsync();

        // Act
        var result = await _service.GetPetsAsync(null);

        // Assert
        Assert.Single(result);
        Assert.Equal("Bodri", result[0].Name);
    }

    [Fact]
    public async Task GetPetsAsync_WithOwnerId_ShouldReturnOnlyPetsOfSpecifiedOwner()
    {
        // Arrange
        await SetupValidOwner();

        const string anotherOwnerId = "another-owner-id";

        var anotherOwner = new ApplicationUser
        {
            Id = anotherOwnerId,
            UserName = "another@test.com",
            Email = "another@test.com",
            FirstName = "Another",
            LastName = "Owner",
            IsActive = true
        };

        _database.Context.Users.Add(anotherOwner);
        await _database.Context.SaveChangesAsync();

        var firstPet = new Pet
        {
            OwnerId = OwnerId,
            Name = "Bodri",
            Species = Enum.GetValues<PetSpecies>().First()
        };

        var secondPet = new Pet
        {
            OwnerId = anotherOwnerId,
            Name = "Morzsi",
            Species = Enum.GetValues<PetSpecies>().First()
        };

        _database.Context.Pets.AddRange(firstPet, secondPet);
        await _database.Context.SaveChangesAsync();

        // Act
        var result = await _service.GetPetsAsync(OwnerId);

        // Assert
        Assert.Single(result);
        Assert.Equal("Bodri", result[0].Name);
        Assert.Equal(OwnerId, result[0].OwnerId);
    }


    [Fact]
    public async Task GetPetByIdAsync_ExistingPet_ShouldReturnPet()
    {
        // Arrange
        await SetupValidOwner();

        var pet = new Pet
        {
            OwnerId = OwnerId,
            Name = "Bodri",
            Species = Enum.GetValues<PetSpecies>().First()
        };

        _database.Context.Pets.Add(pet);
        await _database.Context.SaveChangesAsync();

        // Act
        var result = await _service.GetPetByIdAsync(pet.Id, OwnerId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(pet.Id, result.Id);
        Assert.Equal("Bodri", result.Name);
    }

    [Fact]
    public async Task GetPetByIdAsync_NonExistingPet_ShouldReturnNull()
    {
        // Arrange
        await SetupValidOwner();

        var petId = Guid.NewGuid();

        // Act
        var result = await _service.GetPetByIdAsync(petId, OwnerId);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetPetByIdAsync_PetBelongsToAnotherOwner_ShouldReturnNull()
    {
        // Arrange
        await SetupValidOwner();

        const string anotherOwnerId = "another-owner-id";

        var anotherOwner = new ApplicationUser
        {
            Id = anotherOwnerId,
            UserName = "another@test.com",
            Email = "another@test.com",
            FirstName = "Another",
            LastName = "Owner",
            IsActive = true
        };

        _database.Context.Users.Add(anotherOwner);
        await _database.Context.SaveChangesAsync();

        var pet = new Pet
        {
            OwnerId = anotherOwnerId,
            Name = "Morzsi",
            Species = Enum.GetValues<PetSpecies>().First()
        };

        _database.Context.Pets.Add(pet);
        await _database.Context.SaveChangesAsync();

        // Act
        var result = await _service.GetPetByIdAsync(pet.Id, OwnerId);

        // Assert
        Assert.Null(result);
    }


    [Fact]
    public async Task UpdatePetAsync_ValidRequest_ShouldUpdatePet()
    {
        // Arrange
        await SetupValidOwner();

        var pet = new Pet
        {
            OwnerId = OwnerId,
            Name = "Bodri",
            Species = Enum.GetValues<PetSpecies>().First()
        };

        _database.Context.Pets.Add(pet);
        await _database.Context.SaveChangesAsync();

        var request = new UpdatePetRequestDto
        {
            Name = "  Morzsi  ",
            Species = Enum.GetValues<PetSpecies>().First(),
            Gender = PetGender.Unknown,
            Breed = "Golden Retriever",
            Weight = 30m,
            Color = "Golden"
        };

        // Act
        var result = await _service.UpdatePetAsync(pet.Id, request, OwnerId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Morzsi", result.Name);
        Assert.Equal("Golden Retriever", result.Breed);
        Assert.Equal(30m, result.Weight);
        Assert.NotNull(result.UpdatedAt);
    }

    [Fact]
    public async Task UpdatePetAsync_PetBelongsToAnotherOwner_ShouldReturnNull()
    {
        // Arrange
        await SetupValidOwner();

        const string anotherOwnerId = "another-owner-id";

        var anotherOwner = new ApplicationUser
        {
            Id = anotherOwnerId,
            UserName = "another@test.com",
            Email = "another@test.com",
            FirstName = "Another",
            LastName = "Owner",
            IsActive = true
        };

        _database.Context.Users.Add(anotherOwner);
        await _database.Context.SaveChangesAsync();

        var pet = new Pet
        {
            OwnerId = anotherOwnerId,
            Name = "Morzsi",
            Species = Enum.GetValues<PetSpecies>().First()
        };

        _database.Context.Pets.Add(pet);
        await _database.Context.SaveChangesAsync();

        var request = new UpdatePetRequestDto
        {
            Name = "Modified",
            Species = Enum.GetValues<PetSpecies>().First()
        };

        // Act
        var result = await _service.UpdatePetAsync(pet.Id, request, OwnerId);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task UpdatePetAsync_DuplicateMicrochipNumber_ShouldThrowConflictException()
    {
        // Arrange
        await SetupValidOwner();

        const string anotherOwnerId = "another-owner-id";

        var anotherOwner = new ApplicationUser
        {
            Id = anotherOwnerId,
            UserName = "another@test.com",
            Email = "another@test.com",
            FirstName = "Another",
            LastName = "Owner",
            IsActive = true
        };

        _database.Context.Users.Add(anotherOwner);
        await _database.Context.SaveChangesAsync();

        var existingPet = new Pet
        {
            OwnerId = OwnerId,
            Name = "Bodri",
            Species = Enum.GetValues<PetSpecies>().First(),
            MicrochipNumber = "111111111111111"
        };

        var anotherPet = new Pet
        {
            OwnerId = anotherOwnerId,
            Name = "Morzsi",
            Species = Enum.GetValues<PetSpecies>().First(),
            MicrochipNumber = "222222222222222"
        };

        _database.Context.Pets.AddRange(existingPet, anotherPet);
        await _database.Context.SaveChangesAsync();

        var request = new UpdatePetRequestDto
        {
            Name = "Bodri",
            Species = Enum.GetValues<PetSpecies>().First(),
            MicrochipNumber = "222222222222222"
        };

        // Act
        var act = () => _service.UpdatePetAsync(existingPet.Id, request, OwnerId);

        // Assert
        await Assert.ThrowsAsync<ConflictException>(act);
    }


    [Fact]
    public async Task DeactivatePetAsync_ExistingPet_ShouldDeactivatePet()
    {
        // Arrange
        await SetupValidOwner();

        var pet = new Pet
        {
            OwnerId = OwnerId,
            Name = "Bodri",
            Species = Enum.GetValues<PetSpecies>().First()
        };

        _database.Context.Pets.Add(pet);
        await _database.Context.SaveChangesAsync();

        // Act
        var result = await _service.DeactivatePetAsync(pet.Id, OwnerId);

        // Assert
        Assert.True(result);

        var deactivatedPet = await _database.Context.Pets.FindAsync(pet.Id);

        Assert.NotNull(deactivatedPet);
        Assert.False(deactivatedPet.IsActive);
        Assert.NotNull(deactivatedPet.UpdatedAt);
    }

    [Fact]
    public async Task DeactivatePetAsync_NonExistingPet_ShouldReturnFalse()
    {
        // Arrange
        await SetupValidOwner();

        // Act
        var result = await _service.DeactivatePetAsync(Guid.NewGuid(), OwnerId);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task DeactivatePetAsync_PetBelongsToAnotherOwner_ShouldReturnFalse()
    {
        // Arrange
        await SetupValidOwner();

        const string anotherOwnerId = "another-owner-id";

        var anotherOwner = new ApplicationUser
        {
            Id = anotherOwnerId,
            UserName = "another@test.com",
            Email = "another@test.com",
            FirstName = "Another",
            LastName = "Owner",
            IsActive = true
        };

        _database.Context.Users.Add(anotherOwner);
        await _database.Context.SaveChangesAsync();

        var pet = new Pet
        {
            OwnerId = anotherOwnerId,
            Name = "Morzsi",
            Species = Enum.GetValues<PetSpecies>().First()
        };

        _database.Context.Pets.Add(pet);
        await _database.Context.SaveChangesAsync();

        // Act
        var result = await _service.DeactivatePetAsync(pet.Id, OwnerId);

        // Assert
        Assert.False(result);

        var unchangedPet = await _database.Context.Pets.FindAsync(pet.Id);

        Assert.NotNull(unchangedPet);
        Assert.True(unchangedPet.IsActive);
    }


}
