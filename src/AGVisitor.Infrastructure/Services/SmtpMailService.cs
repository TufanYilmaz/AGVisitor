using AGVisitor.Application.Interfaces;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using MimeKit;

namespace AGVisitor.Infrastructure.Services;

/// <summary>
/// SMTP email service implementation.
/// Sends notifications for document expirations and other alerts.
/// </summary>
public class SmtpMailService : IMailService
{
    private readonly IConfiguration _configuration;
    private readonly Dictionary<string, string> _templates;

    public SmtpMailService(IConfiguration configuration)
    {
        _configuration = configuration;
        _templates = LoadTemplates();
    }

    public async Task SendEmailAsync(string to, string subject, string body, bool isHtml = true)
    {
        await SendEmailAsync(new[] { to }, subject, body, isHtml);
    }

    public async Task SendEmailAsync(IEnumerable<string> to, string subject, string body, bool isHtml = true)
    {
        var mailSettings = _configuration.GetSection("MailSettings");
        
        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(
            mailSettings["SenderName"] ?? "AGVisitor System",
            mailSettings["SenderEmail"] ?? "noreply@agvisitor.com"));

        foreach (var recipient in to)
        {
            message.To.Add(MailboxAddress.Parse(recipient));
        }

        message.Subject = subject;

        var builder = new BodyBuilder();
        if (isHtml)
            builder.HtmlBody = body;
        else
            builder.TextBody = body;

        message.Body = builder.ToMessageBody();

        using var client = new SmtpClient();
        
        try
        {
            await client.ConnectAsync(
                mailSettings["SmtpServer"] ?? "localhost",
                int.Parse(mailSettings["SmtpPort"] ?? "587"),
                SecureSocketOptions.StartTls);

            var username = mailSettings["SmtpUsername"];
            var password = mailSettings["SmtpPassword"];
            
            if (!string.IsNullOrEmpty(username) && !string.IsNullOrEmpty(password))
            {
                await client.AuthenticateAsync(username, password);
            }

            await client.SendAsync(message);
        }
        finally
        {
            await client.DisconnectAsync(true);
        }
    }

    public async Task SendTemplateEmailAsync(string to, string templateName, Dictionary<string, string> parameters)
    {
        if (!_templates.TryGetValue(templateName, out var template))
            throw new ArgumentException($"Template '{templateName}' not found", nameof(templateName));

        var subject = GetTemplateSubject(templateName);
        var body = template;

        foreach (var param in parameters)
        {
            body = body.Replace($"{{{{{param.Key}}}}}", param.Value);
        }

        await SendEmailAsync(to, subject, body, true);
    }

    public async Task SendDocumentExpirationNotificationAsync(
        string employeeEmail, 
        string employeeName, 
        string documentTitle, 
        DateTime expirationDate,
        bool isExpired)
    {
        var subject = isExpired 
            ? $"[URGENT] Document Expired: {documentTitle}"
            : $"Document Expiring Soon: {documentTitle}";

        var body = $@"
<!DOCTYPE html>
<html>
<head>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background-color: {(isExpired ? "#dc3545" : "#ffc107")}; color: white; padding: 20px; text-align: center; }}
        .content {{ padding: 20px; background-color: #f8f9fa; }}
        .footer {{ padding: 10px; text-align: center; font-size: 12px; color: #666; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h2>{(isExpired ? "⚠️ Document Expired" : "⏰ Document Expiring Soon")}</h2>
        </div>
        <div class='content'>
            <p>Dear {employeeName},</p>
            <p>This is a notification regarding your document:</p>
            <ul>
                <li><strong>Document:</strong> {documentTitle}</li>
                <li><strong>{(isExpired ? "Expired on" : "Expires on")}:</strong> {expirationDate:dd MMMM yyyy}</li>
            </ul>
            <p>{(isExpired 
                ? "Please update this document immediately to maintain compliance." 
                : "Please renew this document before the expiration date to maintain compliance.")}</p>
        </div>
        <div class='footer'>
            <p>This is an automated message from AGVisitor System.</p>
        </div>
    </div>
</body>
</html>";

        await SendEmailAsync(employeeEmail, subject, body, true);
    }

    private Dictionary<string, string> LoadTemplates()
    {
        return new Dictionary<string, string>
        {
            ["WelcomeEmail"] = @"
                <h1>Welcome to AGVisitor!</h1>
                <p>Dear {{Name}},</p>
                <p>Your account has been created successfully.</p>",
            
            ["PasswordReset"] = @"
                <h1>Password Reset Request</h1>
                <p>Dear {{Name}},</p>
                <p>Click <a href='{{ResetLink}}'>here</a> to reset your password.</p>",
            
            ["VisitorArrival"] = @"
                <h1>Visitor Arrived</h1>
                <p>Dear {{HostName}},</p>
                <p>Your visitor {{VisitorName}} has arrived and is waiting at reception.</p>"
        };
    }

    private string GetTemplateSubject(string templateName)
    {
        return templateName switch
        {
            "WelcomeEmail" => "Welcome to AGVisitor",
            "PasswordReset" => "Password Reset Request",
            "VisitorArrival" => "Your Visitor Has Arrived",
            _ => "Notification from AGVisitor"
        };
    }
}
