namespace AGVisitor.Domain.Interfaces;

/// <summary>
/// Interface for accessing current user context.
/// Implemented in Infrastructure layer.
/// </summary>
public interface ICurrentUserService
{
    /// <summary>
    /// Gets the current user's ID.
    /// </summary>
    string? UserId { get; }
    
    /// <summary>
    /// Gets the current user's name.
    /// </summary>
    string? UserName { get; }
    
    /// <summary>
    /// Gets the current user's email.
    /// </summary>
    string? Email { get; }
    
    /// <summary>
    /// Gets the current user's tenant ID.
    /// </summary>
    Guid? TenantId { get; }
    
    /// <summary>
    /// Gets the current user's employee ID.
    /// </summary>
    Guid? EmployeeId { get; }
    
    /// <summary>
    /// Gets the current user's role.
    /// </summary>
    string? Role { get; }
    
    /// <summary>
    /// Checks if the user is authenticated.
    /// </summary>
    bool IsAuthenticated { get; }
}
