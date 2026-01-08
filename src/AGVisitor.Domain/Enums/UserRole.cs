namespace AGVisitor.Domain.Enums;

/// <summary>
/// User roles in the system.
/// PortalAdmin: System-wide administrator (no tenant restriction)
/// CompanyAdmin: Tenant-level administrator
/// CompanyEmployee: Regular employee within a tenant
/// </summary>
public enum UserRole
{
    PortalAdmin = 1,
    CompanyAdmin = 2,
    CompanyEmployee = 3
}
