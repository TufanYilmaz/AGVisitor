using AGVisitor.Application.Common;
using AGVisitor.Application.DTOs;
using AGVisitor.Application.Features.Companies.Commands;
using AGVisitor.Application.Features.Companies.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AGVisitor.Web.Controllers.Api;

/// <summary>
/// Companies API controller - CRUD operations for tenants.
/// Only PortalAdmin can manage companies.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "PortalAdmin")]
public class CompaniesApiController : ControllerBase
{
    private readonly IMediator _mediator;

    public CompaniesApiController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<PaginatedList<CompanyDto>>> GetCompanies(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? searchTerm = null)
    {
        var result = await _mediator.Send(new GetCompaniesQuery(pageNumber, pageSize, searchTerm));
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CompanyDto>> GetCompany(Guid id)
    {
        var result = await _mediator.Send(new GetCompanyByIdQuery(id));
        
        if (result == null)
            return NotFound();

        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<Guid>> CreateCompany([FromBody] CreateCompanyDto dto)
    {
        var id = await _mediator.Send(new CreateCompanyCommand(dto));
        return CreatedAtAction(nameof(GetCompany), new { id }, new { id });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCompany(Guid id, [FromBody] UpdateCompanyDto dto)
    {
        var result = await _mediator.Send(new UpdateCompanyCommand(id, dto));
        
        if (!result)
            return NotFound();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCompany(Guid id)
    {
        var result = await _mediator.Send(new DeleteCompanyCommand(id));
        
        if (!result)
            return NotFound();

        return NoContent();
    }
}
