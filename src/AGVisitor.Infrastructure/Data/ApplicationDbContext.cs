using AGVisitor.Application.Interfaces;
using AGVisitor.Domain.Entities;
using AGVisitor.Domain.Enums;
using AGVisitor.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace AGVisitor.Infrastructure.Data;

/// <summary>
/// Application database context with multi-tenant query filters.
/// 
/// ARCHITECTURAL DECISION:
/// - Global query filters enforce tenant isolation at the database level
/// - PortalAdmin bypasses filters through ItenantService.IsPortalAdmin()
/// - SaveChangesAsync automatically populates audit fields
/// - Audit logs are captured on every change
/// </summary>
public class ApplicationDbContext : DbContext, IApplicationDbContext
{
    private readonly ITenantService _tenantService;
    private readonly ICurrentUserService _currentUserService;

    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options,
        ITenantService tenantService,
        ICurrentUserService currentUserService) : base(options)
    {
        _tenantService = tenantService;
        _currentUserService = currentUserService;
    }

    public DbSet<Company> Companies => Set<Company>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<Visitor> Visitors => Set<Visitor>();
    public DbSet<EmployeeDocument> EmployeeDocuments => Set<EmployeeDocument>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure entities
        ConfigureCompany(modelBuilder);
        ConfigureUser(modelBuilder);
        ConfigureEmployee(modelBuilder);
        ConfigureVisitor(modelBuilder);
        ConfigureEmployeeDocument(modelBuilder);
        ConfigureAuditLog(modelBuilder);

        // Apply global tenant filters (only for non-PortalAdmin users)
        ApplyTenantFilters(modelBuilder);
    }

    private void ConfigureCompany(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Company>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).HasMaxLength(200).IsRequired();
            entity.Property(e => e.TaxNumber).HasMaxLength(50).IsRequired();
            entity.Property(e => e.ContactEmail).HasMaxLength(200);
            entity.Property(e => e.ContactPhone).HasMaxLength(50);
            entity.Property(e => e.Address).HasMaxLength(500);
            entity.HasIndex(e => e.TaxNumber).IsUnique();
            
            // Soft delete filter
            entity.HasQueryFilter(e => !e.IsDeleted);
        });
    }

    private void ConfigureUser(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Email).HasMaxLength(200).IsRequired();
            entity.Property(e => e.FullName).HasMaxLength(200).IsRequired();
            entity.Property(e => e.PasswordHash).HasMaxLength(500).IsRequired();
            entity.Property(e => e.RefreshToken).HasMaxLength(500);
            entity.HasIndex(e => e.Email).IsUnique();

            entity.HasOne(e => e.Company)
                  .WithMany(c => c.Users)
                  .HasForeignKey(e => e.TenantId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasQueryFilter(e => !e.IsDeleted);
        });
    }

    private void ConfigureEmployee(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FullName).HasMaxLength(200).IsRequired();
            entity.Property(e => e.Email).HasMaxLength(200).IsRequired();
            entity.Property(e => e.Phone).HasMaxLength(50);
            entity.Property(e => e.Department).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Position).HasMaxLength(100).IsRequired();
            entity.Property(e => e.EmployeeNumber).HasMaxLength(50);

            entity.HasOne(e => e.User)
                  .WithOne(u => u.Employee)
                  .HasForeignKey<Employee>(e => e.UserId)
                  .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(e => e.Company)
                  .WithMany(c => c.Employees)
                  .HasForeignKey(e => e.TenantId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasQueryFilter(e => !e.IsDeleted);
        });
    }

    private void ConfigureVisitor(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Visitor>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FullName).HasMaxLength(200).IsRequired();
            entity.Property(e => e.IdentityNumber).HasMaxLength(50).IsRequired();
            entity.Property(e => e.VisitorCompany).HasMaxLength(200);
            entity.Property(e => e.Phone).HasMaxLength(50);
            entity.Property(e => e.Email).HasMaxLength(200);
            entity.Property(e => e.Purpose).HasMaxLength(500);
            entity.Property(e => e.BadgeNumber).HasMaxLength(50);

            entity.HasOne(e => e.HostEmployee)
                  .WithMany(emp => emp.HostedVisitors)
                  .HasForeignKey(e => e.HostEmployeeId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Company)
                  .WithMany(c => c.Visitors)
                  .HasForeignKey(e => e.TenantId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasQueryFilter(e => !e.IsDeleted);
        });
    }

    private void ConfigureEmployeeDocument(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<EmployeeDocument>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).HasMaxLength(200).IsRequired();
            entity.Property(e => e.FilePath).HasMaxLength(500).IsRequired();
            entity.Property(e => e.OriginalFileName).HasMaxLength(200).IsRequired();
            entity.Property(e => e.ContentType).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Notes).HasMaxLength(1000);

            // Ignore computed properties
            entity.Ignore(e => e.IsExpired);
            entity.Ignore(e => e.IsExpiringWithin30Days);

            entity.HasOne(e => e.Employee)
                  .WithMany(emp => emp.Documents)
                  .HasForeignKey(e => e.EmployeeId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasQueryFilter(e => !e.IsDeleted);
        });
    }

    private void ConfigureAuditLog(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.EntityName).HasMaxLength(100).IsRequired();
            entity.Property(e => e.EntityId).HasMaxLength(100).IsRequired();
            entity.Property(e => e.OldValue).HasColumnType("nvarchar(max)");
            entity.Property(e => e.NewValue).HasColumnType("nvarchar(max)");
            entity.Property(e => e.PerformedBy).HasMaxLength(100);
            entity.Property(e => e.PerformedByName).HasMaxLength(200);
            entity.Property(e => e.IpAddress).HasMaxLength(50);
            entity.Property(e => e.UserAgent).HasMaxLength(500);

            entity.HasIndex(e => e.PerformedAt);
            entity.HasIndex(e => new { e.EntityName, e.EntityId });
        });
    }

    private void ApplyTenantFilters(ModelBuilder modelBuilder)
    {
        var tenantId = _tenantService.GetCurrentTenantId();
        var isPortalAdmin = _tenantService.IsPortalAdmin();

        // Apply tenant filter to all entities except Company (which IS the tenant)
        // PortalAdmin bypasses these filters
        if (!isPortalAdmin && tenantId.HasValue)
        {
            modelBuilder.Entity<User>()
                .HasQueryFilter(e => !e.IsDeleted && (e.TenantId == null || e.TenantId == tenantId));
            
            modelBuilder.Entity<Employee>()
                .HasQueryFilter(e => !e.IsDeleted && e.TenantId == tenantId);
            
            modelBuilder.Entity<Visitor>()
                .HasQueryFilter(e => !e.IsDeleted && e.TenantId == tenantId);
            
            modelBuilder.Entity<EmployeeDocument>()
                .HasQueryFilter(e => !e.IsDeleted && e.TenantId == tenantId);
            
            modelBuilder.Entity<AuditLog>()
                .HasQueryFilter(e => e.TenantId == null || e.TenantId == tenantId);
        }
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var userId = _currentUserService.UserId;
        var userName = _currentUserService.UserName;
        var tenantId = _tenantService.GetCurrentTenantId();

        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreatedDate = DateTime.UtcNow;
                    entry.Entity.CreatedBy = userId;
                    if (entry.Entity.TenantId == null && tenantId.HasValue)
                        entry.Entity.TenantId = tenantId;
                    break;
                    
                case EntityState.Modified:
                    entry.Entity.UpdatedDate = DateTime.UtcNow;
                    entry.Entity.UpdatedBy = userId;
                    break;
            }
        }

        // Capture audit logs
        await CaptureAuditLogs(userId, userName, tenantId, cancellationToken);

        return await base.SaveChangesAsync(cancellationToken);
    }

    private async Task CaptureAuditLogs(string? userId, string? userName, Guid? tenantId, CancellationToken cancellationToken)
    {
        var auditEntries = new List<AuditLog>();

        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            if (entry.State == EntityState.Detached || entry.State == EntityState.Unchanged)
                continue;

            var auditLog = new AuditLog
            {
                Id = Guid.NewGuid(),
                TenantId = tenantId,
                EntityName = entry.Entity.GetType().Name,
                EntityId = entry.Entity.Id.ToString(),
                PerformedBy = userId,
                PerformedByName = userName,
                PerformedAt = DateTime.UtcNow
            };

            switch (entry.State)
            {
                case EntityState.Added:
                    auditLog.ActionType = AuditActionType.Create;
                    auditLog.NewValue = JsonSerializer.Serialize(entry.CurrentValues.ToObject());
                    break;
                    
                case EntityState.Modified:
                    auditLog.ActionType = AuditActionType.Update;
                    auditLog.OldValue = JsonSerializer.Serialize(entry.OriginalValues.ToObject());
                    auditLog.NewValue = JsonSerializer.Serialize(entry.CurrentValues.ToObject());
                    break;
                    
                case EntityState.Deleted:
                    auditLog.ActionType = AuditActionType.Delete;
                    auditLog.OldValue = JsonSerializer.Serialize(entry.OriginalValues.ToObject());
                    break;
            }

            auditEntries.Add(auditLog);
        }

        if (auditEntries.Any())
        {
            await AuditLogs.AddRangeAsync(auditEntries, cancellationToken);
        }
    }
}
