using AGVisitor.Application.Common;
using AGVisitor.Application.DTOs;
using AGVisitor.Application.Features.AuditLogs.Queries;
using AGVisitor.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AGVisitor.Web.Controllers.Api;

/// <summary>
/// Audit Logs API controller.
/// Provides KVKK/GDPR compliant audit trail.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "CompanyAdmin")]
public class AuditLogsApiController : ControllerBase
{
    private readonly IMediator _mediator;

    public AuditLogsApiController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Gets audit logs with optional filtering.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<PaginatedList<AuditLogDto>>> GetAuditLogs(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? entityName = null,
        [FromQuery] AuditActionType? actionType = null,
        [FromQuery] DateTime? fromDate = null,
        [FromQuery] DateTime? toDate = null)
    {
        var result = await _mediator.Send(new GetAuditLogsQuery(
            pageNumber, pageSize, entityName, actionType, fromDate, toDate));
        return Ok(result);
    }
}
