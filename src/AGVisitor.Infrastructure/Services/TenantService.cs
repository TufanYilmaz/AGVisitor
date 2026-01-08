using AGVisitor.Domain.Enums;
using AGVisitor.Domain.Interfaces;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace AGVisitor.Infrastructure.Services;

/// <summary>
/// Tenant service - resolves current tenant from JWT claims.
/// 
/// ARCHITECTURAL DECISION:
/// - TenantId is extracted from JWT claims for authenticated users
/// - PortalAdmin users have no TenantId and bypass tenant filters
/// - All queries automatically filter by tenant unless bypassed
/// </summary>
public class TenantService : ITenantService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public TenantService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public Guid? GetCurrentTenantId()
    {
        var user = _httpContextAccessor.HttpContext?.User;
        if (user == null || !user.Identity?.IsAuthenticated == true)
            return null;

        var tenantClaim = user.FindFirstValue("TenantId");
        return Guid.TryParse(tenantClaim, out var tenantId) ? tenantId : null;
    }

    public bool IsPortalAdmin()
    {
        var user = _httpContextAccessor.HttpContext?.User;
        if (user == null || !user.Identity?.IsAuthenticated == true)
            return false;

        var roleClaim = user.FindFirstValue(ClaimTypes.Role);
        return roleClaim == UserRole.PortalAdmin.ToString();
    }
}
