namespace AGVisitor.Domain.Entities;

/// <summary>
/// Visitor entity - represents external visitors to a company.
/// 
/// ARCHITECTURAL DECISION:
/// - Contains personal data subject to KVKK/GDPR
/// - IdentityNumber can be anonymized (replaced with hash)
/// - IsAnonymized flag prevents re-identification
/// - Visitor data is never hard-deleted, only anonymized
/// </summary>
public class Visitor : BaseEntity
{
    /// <summary>
    /// Visitor's full name. May be anonymized per KVKK request.
    /// </summary>
    public string FullName { get; set; } = string.Empty;
    
    /// <summary>
    /// National ID or passport number. Encrypted and can be anonymized.
    /// </summary>
    public string IdentityNumber { get; set; } = string.Empty;
    
    /// <summary>
    /// Visitor's company/organization.
    /// </summary>
    public string? VisitorCompany { get; set; }
    
    /// <summary>
    /// Visitor's phone number.
    /// </summary>
    public string? Phone { get; set; }
    
    /// <summary>
    /// Visitor's email address.
    /// </summary>
    public string? Email { get; set; }
    
    /// <summary>
    /// Date and time of visit.
    /// </summary>
    public DateTime VisitDate { get; set; }
    
    /// <summary>
    /// Check-in timestamp.
    /// </summary>
    public DateTime? CheckInTime { get; set; }
    
    /// <summary>
    /// Check-out timestamp.
    /// </summary>
    public DateTime? CheckOutTime { get; set; }
    
    /// <summary>
    /// Purpose of visit.
    /// </summary>
    public string? Purpose { get; set; }
    
    /// <summary>
    /// Badge number issued to visitor.
    /// </summary>
    public string? BadgeNumber { get; set; }
    
    /// <summary>
    /// ID of the employee hosting this visitor.
    /// </summary>
    public Guid HostEmployeeId { get; set; }
    
    /// <summary>
    /// Whether visitor data has been anonymized per KVKK/GDPR request.
    /// </summary>
    public bool IsAnonymized { get; set; }
    
    // Navigation properties
    public virtual Employee? HostEmployee { get; set; }
    public virtual Company? Company { get; set; }
}
