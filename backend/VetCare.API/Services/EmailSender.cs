using System.Net.Mail;
using System.Net;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Hosting;
using VetCare.Application.Interfaces;

namespace VetCare.API.Services;

public class EmailSender : IEmailSender
{
    private readonly IConfiguration _configuration;
    private readonly IWebHostEnvironment _environment;
    private readonly ILogger<EmailSender> _logger;

    public EmailSender(
        IConfiguration configuration,
        IWebHostEnvironment environment,
        ILogger<EmailSender> logger)
    {
        _configuration = configuration;
        _environment = environment;
        _logger = logger;
    }

    public async Task<string?> SendAccountLinkAsync(
        string email,
        string subject,
        string introduction,
        string actionUrl)
    {
        var host = _configuration["Email:Smtp:Host"];
        if (string.IsNullOrWhiteSpace(host))
        {
            if (_environment.IsDevelopment() || _environment.IsEnvironment("Testing"))
            {
                _logger.LogWarning(
                    "Email delivery is not configured. Development account link for {Email}: {ActionUrl}",
                    email,
                    actionUrl);
                return actionUrl;
            }

            throw new InvalidOperationException(
                "Email delivery must be configured outside Development.");
        }

        var fromAddress = _configuration["Email:FromAddress"];
        if (string.IsNullOrWhiteSpace(fromAddress))
        {
            throw new InvalidOperationException("Email:FromAddress is not configured.");
        }

        using var message = new MailMessage(fromAddress, email)
        {
            Subject = subject,
            Body = $"{introduction}{Environment.NewLine}{Environment.NewLine}{actionUrl}{Environment.NewLine}{Environment.NewLine}If you did not expect this message, please ignore it.",
            IsBodyHtml = false
        };

        using var client = new SmtpClient(host, _configuration.GetValue("Email:Smtp:Port", 587))
        {
            EnableSsl = _configuration.GetValue("Email:Smtp:EnableSsl", true),
            UseDefaultCredentials = false,
            Credentials = new NetworkCredential(
                _configuration["Email:Smtp:UserName"],
                _configuration["Email:Smtp:Password"])
        };

        await client.SendMailAsync(message);
        return null;
    }
}
