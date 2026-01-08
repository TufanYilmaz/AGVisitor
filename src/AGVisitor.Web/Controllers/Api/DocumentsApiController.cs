using AGVisitor.Application.Common;
using AGVisitor.Application.DTOs;
using AGVisitor.Application.Features.Documents.Commands;
using AGVisitor.Application.Features.Documents.Queries;
using AGVisitor.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AGVisitor.Web.Controllers.Api;

/// <summary>
/// Documents API controller.
/// Manages employee document uploads and compliance tracking.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "Employee")]
public class DocumentsApiController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IWebHostEnvironment _environment;

    public DocumentsApiController(IMediator mediator, IWebHostEnvironment environment)
    {
        _mediator = mediator;
        _environment = environment;
    }

    [HttpGet]
    public async Task<ActionResult<PaginatedList<EmployeeDocumentDto>>> GetDocuments(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        var result = await _mediator.Send(new GetAllDocumentsQuery(pageNumber, pageSize));
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<EmployeeDocumentDto>> GetDocument(Guid id)
    {
        var result = await _mediator.Send(new GetDocumentByIdQuery(id));
        
        if (result == null)
            return NotFound();

        return Ok(result);
    }

    [HttpGet("expiring")]
    public async Task<ActionResult<List<EmployeeDocumentDto>>> GetExpiringDocuments([FromQuery] int daysAhead = 30)
    {
        var result = await _mediator.Send(new GetExpiringDocumentsQuery(daysAhead));
        return Ok(result);
    }

    [HttpGet("expired")]
    public async Task<ActionResult<List<EmployeeDocumentDto>>> GetExpiredDocuments()
    {
        var result = await _mediator.Send(new GetExpiredDocumentsQuery());
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Policy = "CompanyAdmin")]
    public async Task<ActionResult<Guid>> UploadDocument(
        [FromForm] Guid employeeId,
        [FromForm] DocumentType documentType,
        [FromForm] string title,
        [FromForm] DateTime? validFrom,
        [FromForm] DateTime? validUntil,
        [FromForm] string? notes,
        [FromForm] bool extractDatesWithOcr,
        IFormFile file)
    {
        if (file == null || file.Length == 0)
            return BadRequest("No file uploaded");

        // Validate file type
        var allowedTypes = new[] { ".pdf", ".jpg", ".jpeg", ".png", ".doc", ".docx" };
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        
        if (!allowedTypes.Contains(extension))
            return BadRequest("Invalid file type. Allowed types: PDF, JPG, PNG, DOC, DOCX");

        // Save file to uploads folder
        var uploadsPath = Path.Combine(_environment.WebRootPath, "uploads", "documents");
        Directory.CreateDirectory(uploadsPath);

        var uniqueFileName = $"{Guid.NewGuid()}{extension}";
        var filePath = Path.Combine(uploadsPath, uniqueFileName);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        var command = new UploadDocumentCommand(
            employeeId,
            documentType,
            title,
            filePath,
            file.FileName,
            file.ContentType,
            file.Length,
            validFrom,
            validUntil,
            notes,
            extractDatesWithOcr
        );

        var id = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetDocument), new { id }, new { id });
    }

    [HttpPut("{id}")]
    [Authorize(Policy = "CompanyAdmin")]
    public async Task<IActionResult> UpdateDocument(Guid id, [FromBody] UpdateDocumentCommand command)
    {
        if (id != command.Id)
            return BadRequest();

        var result = await _mediator.Send(command);
        
        if (!result)
            return NotFound();

        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Policy = "CompanyAdmin")]
    public async Task<IActionResult> DeleteDocument(Guid id)
    {
        var result = await _mediator.Send(new DeleteDocumentCommand(id));
        
        if (!result)
            return NotFound();

        return NoContent();
    }
}
