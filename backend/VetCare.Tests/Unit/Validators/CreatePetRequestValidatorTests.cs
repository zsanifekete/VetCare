
using FluentValidation;
using VetCare.Application.DTOs.Pets;
using VetCare.Application.Validators.Pets;
using VetCare.Domain.Enums;

namespace VetCare.Tests.Unit.Validators;

public class CreatePetRequestValidatorTests
{
    private readonly CreatePetRequestValidator _validator = new();

    private static CreatePetRequestDto CreateValidDto()
    {
        return new CreatePetRequestDto
        {
            OwnerId = null,
            Name = "Bodri",
            Species = Enum.GetValues<PetSpecies>().First(),
            Gender = Enum.GetValues<PetGender>().First(),
            Breed = "Labrador",
            DateOfBirth = new DateOnly(2020, 5, 10),
            Weight = 25.5m,
            Color = "Golden",
            MicrochipNumber = "123456789012345"
        };
    }

    [Fact]
    public void Validate_ValidRequest_ShouldNotHaveErrors()
    {
        // Arrange
        var dto = CreateValidDto();

        // Act
        var result = _validator.Validate(dto);

        // Assert
        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validate_EmptyName_ShouldHaveError()
    {
        var dto = CreateValidDto();
        dto.Name = string.Empty;

        var result = _validator.Validate(dto);

        Assert.Contains(result.Errors, error => error.PropertyName == nameof(dto.Name));
    }

    [Fact]
    public void Validate_NameExceedsMaximumLength_ShouldHaveError()
    {
        var dto = CreateValidDto();
        dto.Name = new string('A', 101);

        var result = _validator.Validate(dto);

        Assert.Contains(result.Errors, error => error.PropertyName == nameof(dto.Name));
    }

    [Fact]
    public void Validate_InvalidSpecies_ShouldHaveError()
    {
        var dto = CreateValidDto();
        dto.Species = (PetSpecies)999;

        var result = _validator.Validate(dto);

        Assert.Contains(result.Errors, error => error.PropertyName == nameof(dto.Species));
    }

    [Fact]
    public void Validate_InvalidGender_ShouldHaveError()
    {
        var dto = CreateValidDto();
        dto.Gender = (PetGender)999;

        var result = _validator.Validate(dto);

        Assert.Contains(result.Errors, error => error.PropertyName == nameof(dto.Gender));
    }

    [Fact]
    public void Validate_FutureDateOfBirth_ShouldHaveError()
    {
        var dto = CreateValidDto();
        dto.DateOfBirth = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(1);

        var result = _validator.Validate(dto);

        Assert.Contains(result.Errors, error => error.PropertyName == nameof(dto.DateOfBirth));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Validate_InvalidWeight_ShouldHaveError(decimal weight)
    {
        var dto = CreateValidDto();
        dto.Weight = weight;

        var result = _validator.Validate(dto);

        Assert.Contains(result.Errors, error => error.PropertyName == nameof(dto.Weight));
    }

    [Fact]
    public void Validate_NullWeight_ShouldNotHaveErrors()
    {
        var dto = CreateValidDto();
        dto.Weight = null;

        var result = _validator.Validate(dto);

        Assert.DoesNotContain(result.Errors, error => error.PropertyName == nameof(dto.Weight));
    }

    [Fact]
    public void Validate_OwnerIdIsNull_ShouldNotHaveErrors()
    {
        var dto = CreateValidDto();
        dto.OwnerId = null;

        var result = _validator.Validate(dto);

        Assert.DoesNotContain(result.Errors, error => error.PropertyName == nameof(dto.OwnerId));
    }

    [Fact]
    public void Validate_EmptyOwnerId_ShouldHaveError()
    {
        var dto = CreateValidDto();
        dto.OwnerId = string.Empty;

        var result = _validator.Validate(dto);

        Assert.Contains(result.Errors, error => error.PropertyName == nameof(dto.OwnerId));
    }
}
