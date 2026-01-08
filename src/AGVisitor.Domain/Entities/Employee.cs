namespace AGVisitor.Domain.Entities;

/// <summary>
/// Employee entity - represents company staff who can host visitors.
/// 
/// ARCHITECTURAL DECISION:
/// - Separate from User to allow employees without system access
/// - UserId is optional - employee may or may not have login capability
/// - Department and Position for organizational filtering
/// </summary>
public class Employee : BaseEntity
{
    /// <summary>
    /// Optional link to User for employees with system access.
    /// </summary>
    public Guid? UserId { get; set; }
    
    /// <summary>
    /// Employee's full name.
    /// </summary>
    public string FullName { get; set; } = string.Empty;
    
    /// <summary>
    /// Employee's email address.
    /// </summary>
    public string Email { get; set; } = string.Empty;
    
    /// <summary>
    /// Employee's phone number.
    /// </summary>
    public string? Phone { get; set; }
    
    /// <summary>
    /// Department within the company.
    /// </summary>
    public string Department { get; set; } = string.Empty;
    
    /// <summary>
    /// Job position/title.
    /// </summary>
    public string Position { get; set; } = string.Empty;
    
    /// <summary>
    /// Whether the employee is currently active.
    /// </summary>
    public bool IsActive { get; set; } = true;
    
    /// <summary>
    /// Employee number for internal reference.
    /// </summary>
    public string? EmployeeNumber { get; set; }
    
    // Navigation properties
    public virtual User? User { get; set; }
    public virtual Company? Company { get; set; }
    public virtual ICollection<EmployeeDocument> Documents { get; set; } = new List<EmployeeDocument>();
    public virtual ICollection<Visitor> HostedVisitors { get; set; } = new List<Visitor>();
}
