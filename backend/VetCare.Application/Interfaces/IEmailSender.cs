namespace VetCare.Application.Interfaces;

public interface IEmailSender
{
    Task<string?> SendAccountLinkAsync(
        string email,
        string subject,
        string introduction,
        string actionUrl);
}
