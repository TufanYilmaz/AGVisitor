namespace AGVisitor.Domain.Entities;

/// <summary>
/// Base entity for all domain entities.
/// Implements multi-tenancy, soft delete, and audit trail per KVKK/GDPR requirements.
/// 
/// ARCHITECTURAL DECISION:
/// - TenantId is nullable to support PortalAdmin entities that span all tenants
/// - Soft delete via IsDeleted ensures KVKK compliance (no hard delete of personal data)
/// - Audit fields track all changes for compliance reporting
/// </summary>
public abstract class BaseEntity
{
    public Guid Id { get; set; }
    
    /// <summary>
    /// Tenant identifier for multi-tenancy isolation.
    /// Null for system-wide entities (e.g., PortalAdmin users).
    /// </summary>
    public Guid? TenantId { get; set; }
    
    public DateTime CreatedDate { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedDate { get; set; }
    public string? UpdatedBy { get; set; }
    
    /// <summary>
    /// Soft delete flag per KVKK/GDPR - personal data is never hard deleted.
    /// </summary>
    public bool IsDeleted { get; set; }
}
