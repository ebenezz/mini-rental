using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using MiniRent.Backend.Services.Interfaces;

namespace MiniRent.Backend.Services;

public class EmailService : IEmailService
{
    private readonly IConfiguration _config;
    private readonly ILogger<EmailService> _logger;

    public EmailService(IConfiguration config, ILogger<EmailService> logger)
    {
        _config = config;
        _logger = logger;
    }

    public async Task SendEmailAsync(string to, string subject, string body)
    {
        var smtpHost = _config["Smtp:Host"] ?? throw new InvalidOperationException("SMTP Host is not configured.");
        var smtpPort = int.Parse(_config["Smtp:Port"] ?? "587");
        var smtpUser = _config["Smtp:Username"] ?? throw new InvalidOperationException("SMTP Username is not configured.");
        var smtpPass = _config["Smtp:Password"] ?? throw new InvalidOperationException("SMTP Password is not configured.");

        var message = new MimeMessage();
        message.From.Add(new MailboxAddress("MiniRent Support", smtpUser));
        message.To.Add(new MailboxAddress("", to));
        message.Subject = subject;

        message.Body = new TextPart("html")
        {
            Text = body.Replace("\n", "<br/>")
        };

        using var client = new SmtpClient();
        try
        {
            // Connect to the SMTP server
            await client.ConnectAsync(smtpHost, smtpPort, SecureSocketOptions.StartTls);

            // Authenticate
            await client.AuthenticateAsync(smtpUser, smtpPass);

            await client.SendAsync(message);
            _logger.LogInformation("Email sent successfully to {To}", to);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send email to {To}", to);
            throw;
        }
        finally
        {
            await client.DisconnectAsync(true);
        }
    }
}
