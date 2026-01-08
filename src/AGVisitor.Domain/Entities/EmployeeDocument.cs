using AGVisitor.Domain.Enums;

namespace AGVisitor.Domain.Entities;

/// <summary>
/// Employee document for compliance tracking.
/// 
/// ARCHITECTURAL DECISION:
/// - Documents have validity periods for expiration tracking
/// - OCR can extract dates from uploaded documents
/// - IsExpired is computed from ValidUntil
/// - File stored on disk/blob, only path stored in DB
/// </summary>
public class EmployeeDocument : BaseEntity
{
    /// <summary>
    /// ID of the employee this document belongs to.
    /// </summary>
    public Guid EmployeeId { get; set; }
    
    /// <summary>
    /// Type of document for categorization.
    /// </summary>
    public DocumentType DocumentType { get; set; }
    
    /// <summary>
    /// Document title/name.
    /// </summary>
    public string Title { get; set; } = string.Empty;
    
    /// <summary>
    /// Storage path to the document file.
    /// </summary>
    public string FilePath { get; set; } = string.Empty;
    
    /// <summary>
    /// Original filename for display.
    /// </summary>
    public string OriginalFileName { get; set; } = string.Empty;
    
    /// <summary>
    /// MIME type of the document.
    /// </summary>
    public string ContentType { get; set; } = string.Empty;
    
    /// <summary>
    /// File size in bytes.
    /// </summary>
    public long FileSize { get; set; }
    
    /// <summary>
    /// Date when document becomes valid.
    /// </summary>
    public DateTime? ValidFrom { get; set; }
    
    /// <summary>
    /// Date when document expires.
    /// </summary>
    public DateTime? ValidUntil { get; set; }
    
    /// <summary>
    /// Whether dates were extracted via OCR.
    /// </summary>
    public bool DatesExtractedByOcr { get; set; }
    
    /// <summary>
    /// Notes or comments about the document.
    /// </summary>
    public string? Notes { get; set; }
    
    /// <summary>
    /// Computed property - true if document has expired.
    /// </summary>
    public bool IsExpired => ValidUntil.HasValue && ValidUntil.Value < DateTime.UtcNow;
    
    /// <summary>
    /// Computed property - true if document expires within 30 days.
    /// </summary>
    public bool IsExpiringWithin30Days => ValidUntil.HasValue && 
                                          ValidUntil.Value >= DateTime.UtcNow && 
                                          ValidUntil.Value <= DateTime.UtcNow.AddDays(30);
    
    // Navigation properties
    public virtual Employee? Employee { get; set; }
}
