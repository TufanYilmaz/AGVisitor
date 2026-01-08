using AGVisitor.Domain.Enums;

namespace AGVisitor.Domain.Entities;

/// <summary>
/// Audit log for KVKK/GDPR compliance.
/// 
/// ARCHITECTURAL DECISION:
/// - Audit logs are IMMUTABLE - never updated or deleted
/// - Stores before/after values as JSON for full traceability
/// - Does not inherit from BaseEntity to prevent modification
/// </summary>
public class AuditLog
{
    public Guid Id { get; set; }
    
    /// <summary>
    /// Tenant ID for filtering (nullable for system actions).
    /// </summary>
    public Guid? TenantId { get; set; }
    
    /// <summary>
    /// Name of the entity that was modified.
    /// </summary>
    public string EntityName { get; set; } = string.Empty;
    
    /// <summary>
    /// ID of the entity that was modified.
    /// </summary>
    public string EntityId { get; set; } = string.Empty;
    
    /// <summary>
    /// Type of action performed.
    /// </summary>
    public AuditActionType ActionType { get; set; }
    
    /// <summary>
    /// JSON of entity state before change (null for Create).
    /// </summary>
    public string? OldValue { get; set; }
    
    /// <summary>
    /// JSON of entity state after change (null for Delete).
    /// </summary>
    public string? NewValue { get; set; }
    
    /// <summary>
    /// User ID who performed the action.
    /// </summary>
    public string? PerformedBy { get; set; }
    
    /// <summary>
    /// Username for display purposes.
    /// </summary>
    public string? PerformedByName { get; set; }
    
    /// <summary>
    /// Timestamp when action was performed.
    /// </summary>
    public DateTime PerformedAt { get; set; }
    
    /// <summary>
    /// IP address of the action performer.
    /// </summary>
    public string? IpAddress { get; set; }
    
    /// <summary>
    /// User agent string for additional context.
    /// </summary>
    public string? UserAgent { get; set; }
}
