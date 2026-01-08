using AGVisitor.Application.Common;
using AGVisitor.Application.DTOs;
using AGVisitor.Application.Features.Visitors.Commands;
using AGVisitor.Application.Features.Visitors.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AGVisitor.Web.Controllers.Api;

/// <summary>
/// Visitors API controller.
/// All authenticated users can manage visitors within their tenant.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "Employee")]
public class VisitorsApiController : ControllerBase
{
    private readonly IMediator _mediator;

    public VisitorsApiController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<PaginatedList<VisitorDto>>> GetVisitors(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? searchTerm = null,
        [FromQuery] DateTime? fromDate = null,
        [FromQuery] DateTime? toDate = null,
        [FromQuery] Guid? hostEmployeeId = null)
    {
        var result = await _mediator.Send(new GetVisitorsQuery(pageNumber, pageSize, searchTerm, fromDate, toDate, hostEmployeeId));
        return Ok(result);
    }

    [HttpGet("today")]
    public async Task<ActionResult<List<VisitorDto>>> GetTodaysVisitors()
    {
        var result = await _mediator.Send(new GetTodaysVisitorsQuery());
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<VisitorDto>> GetVisitor(Guid id)
    {
        var result = await _mediator.Send(new GetVisitorByIdQuery(id));
        
        if (result == null)
            return NotFound();

        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<Guid>> CreateVisitor([FromBody] CreateVisitorDto dto)
    {
        var id = await _mediator.Send(new CreateVisitorCommand(dto));
        return CreatedAtAction(nameof(GetVisitor), new { id }, new { id });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateVisitor(Guid id, [FromBody] UpdateVisitorDto dto)
    {
        var result = await _mediator.Send(new UpdateVisitorCommand(id, dto));
        
        if (!result)
            return NotFound();

        return NoContent();
    }

    [HttpPost("{id}/checkin")]
    public async Task<IActionResult> CheckIn(Guid id)
    {
        var result = await _mediator.Send(new CheckInVisitorCommand(id));
        
        if (!result)
            return NotFound();

        return Ok(new { message = "Visitor checked in successfully" });
    }

    [HttpPost("{id}/checkout")]
    public async Task<IActionResult> CheckOut(Guid id)
    {
        var result = await _mediator.Send(new CheckOutVisitorCommand(id));
        
        if (!result)
            return NotFound();

        return Ok(new { message = "Visitor checked out successfully" });
    }

    [HttpPost("{id}/anonymize")]
    [Authorize(Policy = "CompanyAdmin")]
    public async Task<IActionResult> AnonymizeVisitor(Guid id)
    {
        var result = await _mediator.Send(new AnonymizeVisitorCommand(id));
        
        if (!result)
            return NotFound();

        return Ok(new { message = "Visitor data anonymized per KVKK/GDPR request" });
    }

    [HttpDelete("{id}")]
    [Authorize(Policy = "CompanyAdmin")]
    public async Task<IActionResult> DeleteVisitor(Guid id)
    {
        var result = await _mediator.Send(new DeleteVisitorCommand(id));
        
        if (!result)
            return NotFound();

        return NoContent();
    }
}
