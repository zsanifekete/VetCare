
using Microsoft.AspNetCore.Identity;
using VetCare.Application.DTOs.Authentication;
using VetCare.Application.Interfaces;
using VetCare.Infrastructure.Identity;
using VetCare.Application.Exceptions;
using FluentValidation;
using Microsoft.Extensions.Configuration;

namespace VetCare.API.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IValidator<RegisterRequestDto> _registerValidator;
    private readonly IValidator<LoginRequestDto> _loginValidator;
    private readonly IEmailSender _emailSender;
    private readonly IConfiguration _configuration;

    public AuthService(
     UserManager<ApplicationUser> userManager,
     IJwtTokenService jwtTokenService,
     IValidator<RegisterRequestDto> registerValidator,
        IValidator<LoginRequestDto> loginValidator,
        IEmailSender emailSender,
        IConfiguration configuration)
    {
        _userManager = userManager;
        _jwtTokenService = jwtTokenService;
        _registerValidator = registerValidator;
        _loginValidator = loginValidator;
        _emailSender = emailSender;
        _configuration = configuration;
    }

    public async Task<RegistrationResponseDto> RegisterAsync(
        RegisterRequestDto request)
    {
        var validationResult = await _registerValidator.ValidateAsync(request);

        if (!validationResult.IsValid)
        {
            throw new ApplicationValidationException(
                string.Join("; ", validationResult.Errors.Select(
                    error => error.ErrorMessage)));
        }

        if (request.Password != request.ConfirmPassword)
        {
            throw new ApplicationValidationException("Passwords do not match.");
        }

        if (request.Role != "PetOwner")
        {
            throw new ApplicationValidationException(
                "Public registration is available for pet owners only.");
        }

        var existingUser = await _userManager.FindByEmailAsync(request.Email);

        if (existingUser is not null)
        {
            throw new ConflictException(
                "A user with this email address already exists.");
        }

        var user = new ApplicationUser
        {
            UserName = request.Email,
            Email = request.Email,
            FirstName = request.FirstName,
            LastName = request.LastName,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        var result = await _userManager.CreateAsync(user, request.Password);

        if (!result.Succeeded)
        {
            throw new ApplicationValidationException(
                string.Join("; ", result.Errors.Select(error => error.Description)));
        }

        var roleResult = await _userManager.AddToRoleAsync(user, "PetOwner");

        if (!roleResult.Succeeded)
        {
            await _userManager.DeleteAsync(user);

            throw new InvalidOperationException(
                string.Join("; ", roleResult.Errors.Select(error => error.Description)));
        }

        try
        {
            await SendEmailConfirmationAsync(user);
        }
        catch
        {
            await _userManager.DeleteAsync(user);
            throw;
        }

        return new RegistrationResponseDto
        {
            Email = user.Email ?? request.Email,
            RequiresEmailConfirmation = true
        };
    }

    public async Task<AuthResponseDto> LoginAsync(LoginRequestDto request)
    {
        var validationResult = await _loginValidator.ValidateAsync(request);

        if (!validationResult.IsValid)
        {
            throw new ApplicationValidationException(
                string.Join("; ", validationResult.Errors.Select(
                    error => error.ErrorMessage)));
        }
        var user = await _userManager.FindByEmailAsync(request.Email);

        if (user is null || !user.IsActive)
        {
            throw new UnauthorizedAccessException("Invalid email or password.");
        }

        if (!user.EmailConfirmed)
        {
            throw new UnauthorizedAccessException(
                "Confirm your email address before signing in.");
        }

        var passwordValid = await _userManager.CheckPasswordAsync(
            user,
            request.Password);

        if (!passwordValid)
        {
            throw new UnauthorizedAccessException("Invalid email or password.");
        }

        return await CreateAuthResponseAsync(user);
    }

    public async Task<bool> ConfirmEmailAsync(string email, string token)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user is null || !user.IsActive)
        {
            return false;
        }

        var result = await _userManager.ConfirmEmailAsync(user, token);
        return result.Succeeded;
    }

    public async Task ResendEmailConfirmationAsync(string email)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user is null || !user.IsActive || user.EmailConfirmed)
        {
            return;
        }

        await SendEmailConfirmationAsync(user);
    }

    public async Task<bool> CompleteInvitationAsync(
        CompleteInvitationRequestDto request)
    {
        if (string.IsNullOrWhiteSpace(request.Password) ||
            request.Password != request.ConfirmPassword)
        {
            throw new ApplicationValidationException("The passwords do not match.");
        }

        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user is null || !user.IsActive || user.EmailConfirmed)
        {
            return false;
        }

        var result = await _userManager.ResetPasswordAsync(
            user,
            request.Token,
            request.Password);

        if (!result.Succeeded)
        {
            throw new ApplicationValidationException(
                string.Join(" ", result.Errors.Select(error => error.Description)));
        }

        var confirmationToken = await _userManager
            .GenerateEmailConfirmationTokenAsync(user);
        var emailResult = await _userManager.ConfirmEmailAsync(user, confirmationToken);
        return emailResult.Succeeded;
    }

    private async Task SendEmailConfirmationAsync(ApplicationUser user)
    {
        var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
        var baseUrl = _configuration["Frontend:BaseUrl"]?.TrimEnd('/')
            ?? "http://localhost:5173";
        var link = $"{baseUrl}/email-megerosites?email={Uri.EscapeDataString(user.Email ?? string.Empty)}&token={Uri.EscapeDataString(token)}";

        await _emailSender.SendAccountLinkAsync(
            user.Email ?? throw new InvalidOperationException("User email is missing."),
            "Erősítsd meg a VetCare e-mail-címed",
            $"Szia {user.FirstName}! A VetCare-fiókod aktiválásához nyisd meg ezt a hivatkozást:",
            link);
    }

    private async Task<AuthResponseDto> CreateAuthResponseAsync(
        ApplicationUser user)
    {
        var roles = await _userManager.GetRolesAsync(user);

        var tokenUser = new TokenUserDto
        {
            Id = user.Id,
            Email = user.Email ?? string.Empty,
            FirstName = user.FirstName,
            LastName = user.LastName,
            SecurityStamp = user.SecurityStamp ?? string.Empty
        };

        var (token, expiresAt) = _jwtTokenService.GenerateToken(
            tokenUser,
            roles);

        return new AuthResponseDto
        {
            Token = token,
            ExpiresAt = expiresAt,
            UserId = user.Id,
            Email = user.Email ?? string.Empty,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Roles = roles
        };
    }
}
