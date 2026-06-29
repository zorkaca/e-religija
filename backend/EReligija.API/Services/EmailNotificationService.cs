using System.Net;
using System.Net.Mail;
using EReligija.API.Models;

namespace EReligija.API.Services;

public interface IEmailNotificationService
{
    Task SendNewAppointmentNotificationAsync(Appointment appointment, User requester, ReligiousObject religiousObject, CeremonyType ceremonyType);
}

public class EmailNotificationService : IEmailNotificationService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<EmailNotificationService> _logger;

    public EmailNotificationService(IConfiguration configuration, ILogger<EmailNotificationService> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public async Task SendNewAppointmentNotificationAsync(
        Appointment appointment,
        User requester,
        ReligiousObject religiousObject,
        CeremonyType ceremonyType)
    {
        var recipients = ResolveRecipients(religiousObject);
        if (recipients.Count == 0)
        {
            _logger.LogWarning(
                "Nema email adrese za obavijest o terminu #{AppointmentId} za objekat {ObjectName}.",
                appointment.Id,
                religiousObject.Name);
            return;
        }

        var subject = $"Novi zahtjev za obred: {ceremonyType.Name} — {religiousObject.Name}";
        var body = $"""
            Poštovani,

            Stigao je novi zahtjev za zakazivanje vjerskog obreda.

            Objekat: {religiousObject.Name}, {religiousObject.City}
            Obred: {ceremonyType.Name}
            Datum: {appointment.RequestedDate:dd.MM.yyyy}
            Termin: {appointment.RequestedTime}
            Podnosilac: {requester.FirstName} {requester.LastName}
            Email: {requester.Email}
            Telefon: {requester.PhoneNumber}
            Napomena: {(string.IsNullOrWhiteSpace(appointment.Notes) ? "—" : appointment.Notes)}

            Prijavite se u E-Religija clergy panel da odobrite ili odbijete zahtjev.

            E-Religija
            """;

        foreach (var recipient in recipients)
        {
            await SendEmailAsync(recipient, subject, body);
        }
    }

    private List<string> ResolveRecipients(ReligiousObject religiousObject)
    {
        var recipients = new List<string>();

        if (!string.IsNullOrWhiteSpace(religiousObject.Email))
        {
            recipients.Add(religiousObject.Email.Trim());
        }

        if (religiousObject.Clergyperson != null && !string.IsNullOrWhiteSpace(religiousObject.Clergyperson.Email))
        {
            var clergyEmail = religiousObject.Clergyperson.Email.Trim();
            if (!recipients.Contains(clergyEmail, StringComparer.OrdinalIgnoreCase))
            {
                recipients.Add(clergyEmail);
            }
        }

        return recipients;
    }

    private async Task SendEmailAsync(string to, string subject, string body)
    {
        var enabled = _configuration.GetValue<bool>("Email:Enabled");

        if (!enabled)
        {
            _logger.LogInformation(
                "Email (simulacija) -> {Recipient}\nSubject: {Subject}\n{Body}",
                to,
                subject,
                body);
            return;
        }

        var host = _configuration["Email:SmtpHost"];
        var port = _configuration.GetValue<int>("Email:SmtpPort", 587);
        var fromAddress = _configuration["Email:FromAddress"] ?? "noreply@ereligija.ba";
        var fromName = _configuration["Email:FromName"] ?? "E-Religija";
        var username = _configuration["Email:Username"];
        var password = _configuration["Email:Password"];
        var useSsl = _configuration.GetValue<bool>("Email:UseSsl", true);

        if (string.IsNullOrWhiteSpace(host))
        {
            _logger.LogWarning("Email:Enabled je true, ali Email:SmtpHost nije postavljen.");
            return;
        }

        using var client = new SmtpClient(host, port)
        {
            EnableSsl = useSsl,
            DeliveryMethod = SmtpDeliveryMethod.Network
        };

        if (!string.IsNullOrWhiteSpace(username))
        {
            client.Credentials = new NetworkCredential(username, password);
        }

        using var message = new MailMessage
        {
            From = new MailAddress(fromAddress, fromName),
            Subject = subject,
            Body = body,
            IsBodyHtml = false
        };
        message.To.Add(to);

        await client.SendMailAsync(message);
        _logger.LogInformation("Email poslan na {Recipient} sa subjectom: {Subject}", to, subject);
    }
}
