using AGVisitor.Application.DTOs;
using MediatR;

namespace AGVisitor.Application.Features.Dashboard.Queries;

/// <summary>
/// Query to get dashboard summary for the current tenant.
/// </summary>
public record GetDashboardSummaryQuery() : IRequest<DashboardSummaryDto>;

/// <summary>
/// Query to get visitors per company (PortalAdmin only).
/// </summary>
public record GetVisitorsPerCompanyQuery() : IRequest<List<ChartDataPoint>>;
