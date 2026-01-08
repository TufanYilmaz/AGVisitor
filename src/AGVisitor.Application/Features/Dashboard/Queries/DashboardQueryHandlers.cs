using AGVisitor.Application.DTOs;
using AGVisitor.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AGVisitor.Application.Features.Dashboard.Queries;

public class GetDashboardSummaryQueryHandler : IRequestHandler<GetDashboardSummaryQuery, DashboardSummaryDto>
{
    private readonly IApplicationDbContext _context;

    public GetDashboardSummaryQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardSummaryDto> Handle(GetDashboardSummaryQuery request, CancellationToken cancellationToken)
    {
        var today = DateTime.UtcNow.Date;
        var tomorrow = today.AddDays(1);
        var monthStart = new DateTime(today.Year, today.Month, 1);
        var now = DateTime.UtcNow;

        // Total visitors today
        var visitorsToday = await _context.Visitors
            .CountAsync(v => !v.IsDeleted && v.VisitDate >= today && v.VisitDate < tomorrow, cancellationToken);

        // Total visitors this month
        var visitorsThisMonth = await _context.Visitors
            .CountAsync(v => !v.IsDeleted && v.VisitDate >= monthStart && v.VisitDate < tomorrow, cancellationToken);

        // Active employees
        var activeEmployees = await _context.Employees
            .CountAsync(e => !e.IsDeleted && e.IsActive, cancellationToken);

        // Expired documents
        var expiredDocuments = await _context.EmployeeDocuments
            .CountAsync(d => !d.IsDeleted && d.ValidUntil.HasValue && d.ValidUntil.Value < now, cancellationToken);

        // Expiring documents (within 30 days)
        var expiringDocuments = await _context.EmployeeDocuments
            .CountAsync(d => !d.IsDeleted && 
                            d.ValidUntil.HasValue && 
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
            var count = await _context.Visitors
                .CountAsync(v => !v.IsDeleted && v.VisitDate >= day && v.VisitDate < nextDay, cancellationToken);
            visitorsByDay.Add(new ChartDataPoint(day.ToString("MM/dd"), count));
        }

        // Documents by type
        var documentsByType = await _context.EmployeeDocuments
            .Where(d => !d.IsDeleted)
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
