using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;

namespace TangerineAuction.Services;

public class EmailService : IEmailService
{
    private readonly ILogger<EmailService> _logger;
    private readonly EmailSettings _settings;

    public EmailService(ILogger<EmailService> logger, IOptions<EmailSettings> options)
    {
        _logger = logger;
        _settings = options.Value;
    }

    public async Task SendAsync(string to, string subject, string body, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(to))
        {
            throw new ArgumentException("Recipient email is empty.", nameof(to));
        }

        using var message = new MailMessage
        {
            From = new MailAddress(_settings.From),
            Subject = subject,
            Body = body,
            IsBodyHtml = false
        };

        message.To.Add(to);

        using var client = new SmtpClient(_settings.Host, _settings.Port)
        {
            UseDefaultCredentials = false,
            EnableSsl = _settings.EnableSsl,
            DeliveryMethod = SmtpDeliveryMethod.Network
        };
        client.Credentials = new NetworkCredential(_settings.UserName, _settings.Password);

        await client.SendMailAsync(message, cancellationToken);

        _logger.LogInformation("Email sent to {To} with subject {Subject}", to, subject);
    }
}