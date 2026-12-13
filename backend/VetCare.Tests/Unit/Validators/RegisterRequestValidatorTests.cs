
using VetCare.Application.DTOs.Authentication;
using VetCare.Application.Validators.Authentication;

namespace VetCare.Tests.Unit.Validators;

public class RegisterRequestValidatorTests
{
    private readonly RegisterRequestValidator _validator = new();

    private static RegisterRequestDto CreateValidRequest()
    {
        return new RegisterRequestDto
        {
            FirstName = "John",
            LastName = "Doe",
            Email = "john.doe@example.com",
            Password = "Password123!",
            ConfirmPassword = "Password123!",
            Role = "PetOwner"
        };
    }

    [Fact]
    public void Validate_ValidRequest_ShouldPass()
    {
        var request = CreateValidRequest();

        var result = _validator.Validate(request);

        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validate_EmptyFirstName_ShouldFail()
    {
        var request = CreateValidRequest();
        request.FirstName = string.Empty;

        var result = _validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error =>
            error.PropertyName == nameof(request.FirstName));
    }

    [Fact]
    public void Validate_InvalidEmail_ShouldFail()
    {
        var request = CreateValidRequest();
        request.Email = "invalid-email";

        var result = _validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error =>
            error.PropertyName == nameof(request.Email));
    }

    [Fact]
    public void Validate_MismatchedPasswords_ShouldFail()
    {
        var request = CreateValidRequest();
        request.ConfirmPassword = "DifferentPassword123!";

        var result = _validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error =>
            error.PropertyName == nameof(request.ConfirmPassword));
    }

    [Fact]
    public void Validate_AdminRole_ShouldFail()
    {
        var request = CreateValidRequest();
        request.Role = "Admin";

        var result = _validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error =>
            error.PropertyName == nameof(request.Role));
    }

    [Fact]
    public void Validate_AssistantRole_ShouldPass()
    {
        var request = CreateValidRequest();
        request.Role = "Assistant";

        var result = _validator.Validate(request);

        Assert.True(result.IsValid);
    }
}
