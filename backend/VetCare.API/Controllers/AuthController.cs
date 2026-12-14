
using Microsoft.AspNetCore.Mvc;
using VetCare.Application.DTOs.Authentication;
using VetCare.Application.Interfaces;

namespace VetCare.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(
        [FromBody] RegisterRequestDto request)
    {
        var response = await _authService.RegisterAsync(request);

        return Accepted(response);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(
        [FromBody] LoginRequestDto request)
    {
        var response = await _authService.LoginAsync(request);

        return Ok(response);
    }

    [HttpPost("confirm-email")]
    public async Task<IActionResult> ConfirmEmail(
        [FromBody] ConfirmEmailRequestDto request)
    {
        var confirmed = await _authService.ConfirmEmailAsync(
            request.Email,
            request.Token);

        return confirmed
            ? Ok(new { message = "E-mail cím megerősítve." })
            : BadRequest(new { message = "A megerősítő hivatkozás érvénytelen vagy lejárt." });
    }

    [HttpPost("resend-confirmation")]
    public async Task<IActionResult> ResendConfirmation(
        [FromBody] ResendConfirmationRequestDto request)
    {
        await _authService.ResendEmailConfirmationAsync(request.Email);
        return Ok(new { message = "Ha a fiók megerősítésre vár, új hivatkozást küldtünk." });
    }

    [HttpPost("complete-invitation")]
    public async Task<IActionResult> CompleteInvitation(
        [FromBody] CompleteInvitationRequestDto request)
    {
        var completed = await _authService.CompleteInvitationAsync(request);
        return completed
            ? Ok(new { message = "A fiók aktiválása sikerült. Most már bejelentkezhetsz." })
            : BadRequest(new { message = "A meghívó érvénytelen, lejárt vagy már felhasznált." });
    }
}
