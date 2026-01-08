using AGVisitor.Application.Common;
using AGVisitor.Application.DTOs;
using AGVisitor.Application.Features.Employees.Commands;
using AGVisitor.Application.Features.Employees.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AGVisitor.Web.Controllers.Api;

/// <summary>
/// Employees API controller.
/// CompanyAdmin and above can manage employees.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "CompanyAdmin")]
public class EmployeesApiController : ControllerBase
{
    private readonly IMediator _mediator;

    public EmployeesApiController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [Authorize(Policy = "Employee")]
    public async Task<ActionResult<PaginatedList<EmployeeDto>>> GetEmployees(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? searchTerm = null,
        [FromQuery] string? department = null)
    {
        var result = await _mediator.Send(new GetEmployeesQuery(pageNumber, pageSize, searchTerm, department));
        return Ok(result);
    }

    [HttpGet("{id}")]
    [Authorize(Policy = "Employee")]
    public async Task<ActionResult<EmployeeDto>> GetEmployee(Guid id)
    {
        var result = await _mediator.Send(new GetEmployeeByIdQuery(id));
        
        if (result == null)
            return NotFound();

        return Ok(result);
    }

    [HttpGet("{id}/documents")]
    [Authorize(Policy = "Employee")]
    public async Task<ActionResult<List<EmployeeDocumentDto>>> GetEmployeeDocuments(Guid id)
    {
        var result = await _mediator.Send(new GetEmployeeDocumentsQuery(id));
        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<Guid>> CreateEmployee([FromBody] CreateEmployeeDto dto)
    {
        var id = await _mediator.Send(new CreateEmployeeCommand(dto));
        return CreatedAtAction(nameof(GetEmployee), new { id }, new { id });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateEmployee(Guid id, [FromBody] UpdateEmployeeDto dto)
    {
        var result = await _mediator.Send(new UpdateEmployeeCommand(id, dto));
        
        if (!result)
            return NotFound();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteEmployee(Guid id)
    {
        var result = await _mediator.Send(new DeleteEmployeeCommand(id));
        
        if (!result)
            return NotFound();

        return NoContent();
    }
}
