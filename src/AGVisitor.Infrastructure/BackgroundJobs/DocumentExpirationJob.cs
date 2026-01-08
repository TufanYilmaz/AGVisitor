using AGVisitor.Application.Interfaces;
using AGVisitor.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace AGVisitor.Infrastructure.BackgroundJobs;

/// <summary>
/// Background job that runs daily to check for expiring/expired documents
/// and sends notification emails.
/// 
/// ARCHITECTURAL DECISION:
/// - Uses IHostedService for simple background processing
/// - Can be replaced with Quartz.NET for more complex scheduling needs
/// - Runs at midnight UTC daily
/// </summary>
public class DocumentExpirationJob : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<DocumentExpirationJob> _logger;
    private readonly TimeSpan _checkInterval = TimeSpan.FromHours(24);

    public DocumentExpirationJob(
        IServiceProvider serviceProvider,
        ILogger<DocumentExpirationJob> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Document Expiration Job started");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessExpiringDocumentsAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing document expirations");
            }

            // Wait until next check
            await Task.Delay(_checkInterval, stoppingToken);
        }
    }

    private async Task ProcessExpiringDocumentsAsync(CancellationToken cancellationToken)
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var mailService = scope.ServiceProvider.GetRequiredService<IMailService>();

        var now = DateTime.UtcNow;
        var thirtyDaysFromNow = now.AddDays(30);

        // Get expired documents
        var expiredDocuments = await context.EmployeeDocuments
            .IgnoreQueryFilters()
            .Include(d => d.Employee)
            .Where(d => !d.IsDeleted && 
                        d.ValidUntil.HasValue && 
                        d.ValidUntil.Value < now)
            .ToListAsync(cancellationToken);

        _logger.LogInformation("Found {Count} expired documents", expiredDocuments.Count);

        foreach (var doc in expiredDocuments)
        {
            try
            {
                if (doc.Employee != null && !string.IsNullOrEmpty(doc.Employee.Email))
                {
                    await mailService.SendDocumentExpirationNotificationAsync(
                        doc.Employee.Email,
                        doc.Employee.FullName,
                        doc.Title,
                        doc.ValidUntil!.Value,
                        isExpired: true);
                    
                    _logger.LogInformation(
                        "Sent expired notification for document {DocumentId} to {Email}",
                        doc.Id, doc.Employee.Email);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send expiration notification for document {DocumentId}", doc.Id);
            }
        }

        // Get documents expiring within 30 days
        var expiringDocuments = await context.EmployeeDocuments
            .IgnoreQueryFilters()
            .Include(d => d.Employee)
            .Where(d => !d.IsDeleted && 
                        d.ValidUntil.HasValue && 
                        d.ValidUntil.Value >= now && 
                        d.ValidUntil.Value <= thirtyDaysFromNow)
            .ToListAsync(cancellationToken);

        _logger.LogInformation("Found {Count} documents expiring within 30 days", expiringDocuments.Count);

        foreach (var doc in expiringDocuments)
        {
            try
            {
                if (doc.Employee != null && !string.IsNullOrEmpty(doc.Employee.Email))
                {
                    await mailService.SendDocumentExpirationNotificationAsync(
                        doc.Employee.Email,
                        doc.Employee.FullName,
                        doc.Title,
                        doc.ValidUntil!.Value,
                        isExpired: false);
                    
                    _logger.LogInformation(
                        "Sent expiring soon notification for document {DocumentId} to {Email}",
                        doc.Id, doc.Employee.Email);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send expiring notification for document {DocumentId}", doc.Id);
            }
        }

        // Also notify CompanyAdmins about their tenant's expired/expiring documents
        await NotifyCompanyAdminsAsync(context, mailService, expiredDocuments.Count, expiringDocuments.Count, cancellationToken);
    }

    private async Task NotifyCompanyAdminsAsync(
        ApplicationDbContext context, 
        IMailService mailService,
        int expiredCount,
        int expiringCount,
        CancellationToken cancellationToken)
    {
        if (expiredCount == 0 && expiringCount == 0)
            return;

        // Get all CompanyAdmin users grouped by tenant
        var companyAdmins = await context.Users
            .IgnoreQueryFilters()
            .Where(u => !u.IsDeleted && 
                        u.IsActive && 
                        u.Role == Domain.Enums.UserRole.CompanyAdmin &&
                        u.TenantId.HasValue)
            .ToListAsync(cancellationToken);

        foreach (var admin in companyAdmins)
        {
            try
            {
                var subject = "Document Compliance Summary";
                var body = $@"
<!DOCTYPE html>
<html>
<head>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background-color: #007bff; color: white; padding: 20px; text-align: center; }}
        .content {{ padding: 20px; background-color: #f8f9fa; }}
        .stat {{ display: inline-block; padding: 15px; margin: 10px; background: white; border-radius: 8px; }}
        .stat-number {{ font-size: 24px; font-weight: bold; }}
        .expired {{ color: #dc3545; }}
        .expiring {{ color: #ffc107; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h2>📋 Daily Document Compliance Report</h2>
        </div>
        <div class='content'>
            <p>Dear {admin.FullName},</p>
            <p>Here is today's document compliance summary for your organization:</p>
            <div style='text-align: center;'>
                <div class='stat'>
                    <div class='stat-number expired'>{expiredCount}</div>
                    <div>Expired Documents</div>
                </div>
                <div class='stat'>
                    <div class='stat-number expiring'>{expiringCount}</div>
                    <div>Expiring Within 30 Days</div>
                </div>
            </div>
            <p>Please log in to the system to review and take necessary actions.</p>
        </div>
    </div>
</body>
</html>";

                await mailService.SendEmailAsync(admin.Email, subject, body, true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send compliance summary to admin {AdminId}", admin.Id);
            }
        }
    }
}
