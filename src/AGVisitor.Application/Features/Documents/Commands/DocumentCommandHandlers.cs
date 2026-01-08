using AGVisitor.Application.Interfaces;
using AGVisitor.Domain.Entities;
using AGVisitor.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AGVisitor.Application.Features.Documents.Commands;

public class UploadDocumentCommandHandler : IRequestHandler<UploadDocumentCommand, Guid>
{
    private readonly IApplicationDbContext _context;
    private readonly ITenantService _tenantService;
    private readonly IOcrService _ocrService;

    public UploadDocumentCommandHandler(
        IApplicationDbContext context, 
        ITenantService tenantService,
        IOcrService ocrService)
    {
        _context = context;
        _tenantService = tenantService;
        _ocrService = ocrService;
    }

    public async Task<Guid> Handle(UploadDocumentCommand request, CancellationToken cancellationToken)
    {
        DateTime? validFrom = request.ValidFrom;
        DateTime? validUntil = request.ValidUntil;
        bool datesExtractedByOcr = false;

        // If OCR extraction is requested and dates are not provided
        if (request.ExtractDatesWithOcr && (!validFrom.HasValue || !validUntil.HasValue))
        {
            try
            {
                var (extractedFrom, extractedUntil) = await _ocrService.ExtractDocumentDatesAsync(request.FilePath);
                
                if (!validFrom.HasValue && extractedFrom.HasValue)
                {
                    validFrom = extractedFrom;
                    datesExtractedByOcr = true;
                }
                
                if (!validUntil.HasValue && extractedUntil.HasValue)
                {
                    validUntil = extractedUntil;
                    datesExtractedByOcr = true;
                }
            }
            catch
            {
                // OCR failed - continue without extracted dates
            }
        }

        var document = new EmployeeDocument
        {
            Id = Guid.NewGuid(),
            TenantId = _tenantService.GetCurrentTenantId(),
            EmployeeId = request.EmployeeId,
            DocumentType = request.DocumentType,
            Title = request.Title,
            FilePath = request.FilePath,
            OriginalFileName = request.OriginalFileName,
            ContentType = request.ContentType,
            FileSize = request.FileSize,
            ValidFrom = validFrom,
            ValidUntil = validUntil,
            DatesExtractedByOcr = datesExtractedByOcr,
            Notes = request.Notes,
            CreatedDate = DateTime.UtcNow
        };

        _context.EmployeeDocuments.Add(document);
        await _context.SaveChangesAsync(cancellationToken);

        return document.Id;
    }
}

public class UpdateDocumentCommandHandler : IRequestHandler<UpdateDocumentCommand, bool>
{
    private readonly IApplicationDbContext _context;

    public UpdateDocumentCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(UpdateDocumentCommand request, CancellationToken cancellationToken)
    {
        var document = await _context.EmployeeDocuments
            .FirstOrDefaultAsync(d => d.Id == request.Id && !d.IsDeleted, cancellationToken);

        if (document == null)
            return false;

        document.Title = request.Title;
        document.ValidFrom = request.ValidFrom;
        document.ValidUntil = request.ValidUntil;
        document.Notes = request.Notes;
        document.DatesExtractedByOcr = false; // Manual override clears OCR flag
        document.UpdatedDate = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}

public class DeleteDocumentCommandHandler : IRequestHandler<DeleteDocumentCommand, bool>
{
    private readonly IApplicationDbContext _context;

    public DeleteDocumentCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(DeleteDocumentCommand request, CancellationToken cancellationToken)
    {
        var document = await _context.EmployeeDocuments
            .FirstOrDefaultAsync(d => d.Id == request.Id && !d.IsDeleted, cancellationToken);

        if (document == null)
            return false;

        document.IsDeleted = true;
        document.UpdatedDate = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
