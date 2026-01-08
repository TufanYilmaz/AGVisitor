using AGVisitor.Application.DTOs;
using AGVisitor.Application.Features.Dashboard.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AGVisitor.Web.Controllers.Api;

/// <summary>
/// Dashboard API controller.
/// Provides analytics and chart-ready data.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "Employee")]
public class DashboardApiController : ControllerBase
{
    private readonly IMediator _mediator;

    public DashboardApiController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Gets dashboard summary (visitors, employees, documents).
    /// </summary>
    [HttpGet("summary")]
    public async Task<ActionResult<DashboardSummaryDto>> GetSummary()
    {
        var result = await _mediator.Send(new GetDashboardSummaryQuery());
        return Ok(result);
    }

    /// <summary>
    /// Gets visitors per company (PortalAdmin only).
    /// Chart-friendly JSON format.
    /// </summary>
    [HttpGet("visitors-per-company")]
    [Authorize(Policy = "PortalAdmin")]
    public async Task<ActionResult<List<ChartDataPoint>>> GetVisitorsPerCompany()
    {
        var result = await _mediator.Send(new GetVisitorsPerCompanyQuery());
        return Ok(result);
    }
}
