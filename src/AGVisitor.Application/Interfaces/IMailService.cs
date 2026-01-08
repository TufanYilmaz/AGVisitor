namespace AGVisitor.Application.Interfaces;

/// <summary>
/// Email service interface for sending notifications.
/// </summary>
public interface IMailService
{
    /// <summary>
    /// Sends an email asynchronously.
    /// </summary>
    Task SendEmailAsync(string to, string subject, string body, bool isHtml = true);
    
    /// <summary>
    /// Sends an email to multiple recipients.
    /// </summary>
    Task SendEmailAsync(IEnumerable<string> to, string subject, string body, bool isHtml = true);
    
    /// <summary>
    /// Sends an email using a template.
    /// </summary>
    Task SendTemplateEmailAsync(string to, string templateName, Dictionary<string, string> parameters);
    
    /// <summary>
    /// Sends document expiration notification.
    /// </summary>
    Task SendDocumentExpirationNotificationAsync(string employeeEmail, string employeeName, 
        string documentTitle, DateTime expirationDate, bool isExpired);
}
