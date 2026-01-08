using AGVisitor.Domain.Enums;

namespace AGVisitor.Domain.Entities;

/// <summary>
/// User entity for authentication.
/// 
/// ARCHITECTURAL DECISION:
/// - TenantId is nullable because PortalAdmin users span all tenants
/// - Password is stored as BCrypt hash
/// - Role determines access level and tenant scope
/// </summary>
public class User : BaseEntity
{
    /// <summary>
    /// User email - used as login identifier.
    /// </summary>
    public string Email { get; set; } = string.Empty;
    
    /// <summary>
    /// BCrypt hashed password.
    /// </summary>
    public string PasswordHash { get; set; } = string.Empty;
    
    /// <summary>
    /// User role for authorization.
    /// </summary>
    public UserRole Role { get; set; }
    
    /// <summary>
    /// Whether the user account is active.
    /// </summary>
    public bool IsActive { get; set; } = true;
    
    /// <summary>
    /// User's full name for display.
    /// </summary>
    public string FullName { get; set; } = string.Empty;
    
    /// <summary>
    /// Last login timestamp for audit.
    /// </summary>
    public DateTime? LastLoginAt { get; set; }
    
    /// <summary>
    /// Refresh token for JWT refresh mechanism.
    /// </summary>
    public string? RefreshToken { get; set; }
    
    /// <summary>
    /// Refresh token expiry time.
    /// </summary>
    public DateTime? RefreshTokenExpiryTime { get; set; }
    
    // Navigation properties
    public virtual Company? Company { get; set; }
    public virtual Employee? Employee { get; set; }
}
