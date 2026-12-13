
using VetCare.Application.DTOs.Authentication;
using VetCare.Application.Validators.Authentication;

namespace VetCare.Tests.Unit.Validators;

public class LoginRequestValidatorTests
{
    private readonly LoginRequestValidator _validator = new();

    private static LoginRequestDto CreateValidRequest()
    {
        return new LoginRequestDto
        {
            Email = "john.doe@example.com",
            Password = "Password123!"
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
    public void Validate_EmptyEmail_ShouldFail()
    {
        var request = CreateValidRequest();
        request.Email = string.Empty;

        var result = _validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error =>
            error.PropertyName == nameof(request.Email));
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
    public void Validate_EmptyPassword_ShouldFail()
    {
        var request = CreateValidRequest();
        request.Password = string.Empty;

        var result = _validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error =>
            error.PropertyName == nameof(request.Password));
    }
}
