using AGVisitor.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AGVisitor.Application.Interfaces;

/// <summary>
/// Database context interface for dependency inversion.
/// </summary>
public interface IApplicationDbContext
{
    DbSet<Company> Companies { get; }
    DbSet<User> Users { get; }
    DbSet<Employee> Employees { get; }
    DbSet<Visitor> Visitors { get; }
    DbSet<EmployeeDocument> EmployeeDocuments { get; }
    DbSet<AuditLog> AuditLogs { get; }
    
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
