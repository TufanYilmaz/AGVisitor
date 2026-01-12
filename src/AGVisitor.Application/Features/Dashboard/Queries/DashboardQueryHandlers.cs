using AGVisitor.Application.DTOs;
using AGVisitor.Application.Interfaces;
using AGVisitor.Domain.Interfaces;
using AGVisitor.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AGVisitor.Application.Features.Dashboard.Queries;

public class GetDashboardSummaryQueryHandler : IRequestHandler<GetDashboardSummaryQuery, DashboardSummaryDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public GetDashboardSummaryQueryHandler(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<DashboardSummaryDto> Handle(GetDashboardSummaryQuery request, CancellationToken cancellationToken)
    {
        var today = DateTime.UtcNow.Date;
        var tomorrow = today.AddDays(1);
        var monthStart = new DateTime(today.Year, today.Month, 1);
        var now = DateTime.UtcNow;

        var role = _currentUser.Role;
        var employeeId = _currentUser.EmployeeId;

        // Base queries with role filtering
        var visitorQuery = _context.Visitors
            .Where(v => !v.IsDeleted);
        
        var employeeQuery = _context.Employees
            .Where(e => !e.IsDeleted);

        var documentQuery = _context.EmployeeDocuments
            .Where(d => !d.IsDeleted);

        if (role == UserRole.CompanyEmployee.ToString() && employeeId.HasValue)
        {
            visitorQuery = visitorQuery.Where(v => v.HostEmployeeId == employeeId.Value);
            documentQuery = documentQuery.Where(d => d.EmployeeId == employeeId.Value);
        }

        // Total visitors today
        var visitorsToday = await visitorQuery
            .CountAsync(v => v.VisitDate >= today && v.VisitDate < tomorrow, cancellationToken);

        // Total visitors this month
        var visitorsThisMonth = await visitorQuery
            .CountAsync(v => v.VisitDate >= monthStart && v.VisitDate < tomorrow, cancellationToken);

        // Active employees (CompanyAdmin and PortalAdmin only)
        var activeEmployees = (role != UserRole.CompanyEmployee.ToString()) 
            ? await employeeQuery.CountAsync(e => e.IsActive, cancellationToken)
            : 0;

        // Expired documents
        var expiredDocuments = await documentQuery
            .CountAsync(d => d.ValidUntil.HasValue && d.ValidUntil.Value < now, cancellationToken);

        // Expiring documents (within 30 days)
        var expiringDocuments = await documentQuery
            .CountAsync(d => d.ValidUntil.HasValue && 
                             d.ValidUntil.Value >= now && 
                             d.ValidUntil.Value <= now.AddDays(30), cancellationToken);

        // Visitors by day (last 7 days)
        var last7Days = Enumerable.Range(0, 7)
            .Select(i => today.AddDays(-i))
            .OrderBy(d => d)
            .ToList();

        var visitorsByDay = new List<ChartDataPoint>();
        foreach (var day in last7Days)
        {
            var nextDay = day.AddDays(1);
            var count = await visitorQuery
                .CountAsync(v => v.VisitDate >= day && v.VisitDate < nextDay, cancellationToken);
            visitorsByDay.Add(new ChartDataPoint(day.ToString("MM/dd"), count));
        }

        // Documents by type
        var documentsByType = await documentQuery
            .GroupBy(d => d.DocumentType)
            .Select(g => new ChartDataPoint(g.Key.ToString(), g.Count()))
            .ToListAsync(cancellationToken);

        return new DashboardSummaryDto(
            visitorsToday,
            visitorsThisMonth,
            activeEmployees,
            expiredDocuments,
            expiringDocuments,
            visitorsByDay,
            documentsByType
        );
    }
}

public class GetVisitorsPerCompanyQueryHandler : IRequestHandler<GetVisitorsPerCompanyQuery, List<ChartDataPoint>>
{
    private readonly IApplicationDbContext _context;

    public GetVisitorsPerCompanyQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<ChartDataPoint>> Handle(GetVisitorsPerCompanyQuery request, CancellationToken cancellationToken)
    {
        // This query is for PortalAdmin only - bypasses tenant filter
        return await _context.Visitors
            .IgnoreQueryFilters()
            .Where(v => !v.IsDeleted && v.Company != null)
            .GroupBy(v => v.Company!.Name)
            .Select(g => new ChartDataPoint(g.Key, g.Count()))
            .OrderByDescending(c => c.Value)
            .Take(10)
            .ToListAsync(cancellationToken);
    }
}
