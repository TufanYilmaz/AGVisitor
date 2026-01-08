namespace AGVisitor.Domain.Interfaces;

/// <summary>
/// Interface for accessing current tenant context.
/// Implemented in Infrastructure layer.
/// </summary>
public interface ITenantService
{
    /// <summary>
    /// Gets the current tenant ID from the request context.
    /// </summary>
    Guid? GetCurrentTenantId();
    
    /// <summary>
    /// Checks if the current user is a PortalAdmin (bypasses tenant filter).
    /// </summary>
    bool IsPortalAdmin();
}
