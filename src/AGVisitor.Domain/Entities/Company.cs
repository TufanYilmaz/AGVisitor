namespace AGVisitor.Domain.Entities;

/// <summary>
/// Represents a tenant/company in the multi-tenant system.
/// This is the root entity for tenant isolation.
/// 
/// ARCHITECTURAL DECISION:
/// - Company IS the Tenant - TenantId in other entities references Company.Id
/// - Tax number is stored for legal/compliance requirements
/// - IsActive allows suspending tenants without data deletion
/// </summary>
public class Company : BaseEntity
{
    /// <summary>
    /// Official company name.
    /// </summary>
    public string Name { get; set; } = string.Empty;
    
    /// <summary>
    /// Tax identification number for legal compliance.
    /// </summary>
    public string TaxNumber { get; set; } = string.Empty;
    
    /// <summary>
    /// Whether the company/tenant is active.
    /// Inactive companies cannot log in but data is preserved.
    /// </summary>
    public bool IsActive { get; set; } = true;
    
    /// <summary>
    /// Contact email for company-level notifications.
    /// </summary>
    public string? ContactEmail { get; set; }
    
    /// <summary>
    /// Contact phone for company-level notifications.
    /// </summary>
    public string? ContactPhone { get; set; }
    
    /// <summary>
    /// Company address.
    /// </summary>
    public string? Address { get; set; }
    
    // Navigation properties
    public virtual ICollection<User> Users { get; set; } = new List<User>();
    public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();
    public virtual ICollection<Visitor> Visitors { get; set; } = new List<Visitor>();
}
