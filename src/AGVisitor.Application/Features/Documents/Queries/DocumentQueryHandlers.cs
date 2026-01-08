using AGVisitor.Application.Common;
using AGVisitor.Application.DTOs;
using AGVisitor.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AGVisitor.Application.Features.Documents.Queries;

public class GetExpiringDocumentsQueryHandler : IRequestHandler<GetExpiringDocumentsQuery, List<EmployeeDocumentDto>>
{
    private readonly IApplicationDbContext _context;

    public GetExpiringDocumentsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<EmployeeDocumentDto>> Handle(GetExpiringDocumentsQuery request, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var futureDate = now.AddDays(request.DaysAhead);

        return await _context.EmployeeDocuments
            .Include(d => d.Employee)
            .Where(d => !d.IsDeleted && 
                        d.ValidUntil.HasValue && 
                        d.ValidUntil.Value >= now && 
                        d.ValidUntil.Value <= futureDate)
            .OrderBy(d => d.ValidUntil)
            .Select(d => new EmployeeDocumentDto(
                d.Id,
                d.EmployeeId,
                d.Employee!.FullName,
                d.DocumentType,
                d.Title,
                d.OriginalFileName,
                d.FileSize,
                d.ValidFrom,
                d.ValidUntil,
                false,
                true,
                d.DatesExtractedByOcr,
                d.Notes,
                d.CreatedDate
            ))
            .ToListAsync(cancellationToken);
    }
}

public class GetExpiredDocumentsQueryHandler : IRequestHandler<GetExpiredDocumentsQuery, List<EmployeeDocumentDto>>
{
    private readonly IApplicationDbContext _context;

    public GetExpiredDocumentsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<EmployeeDocumentDto>> Handle(GetExpiredDocumentsQuery request, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;

        return await _context.EmployeeDocuments
            .Include(d => d.Employee)
            .Where(d => !d.IsDeleted && d.ValidUntil.HasValue && d.ValidUntil.Value < now)
            .OrderBy(d => d.ValidUntil)
            .Select(d => new EmployeeDocumentDto(
                d.Id,
                d.EmployeeId,
                d.Employee!.FullName,
                d.DocumentType,
                d.Title,
                d.OriginalFileName,
                d.FileSize,
                d.ValidFrom,
                d.ValidUntil,
                true,
                false,
                d.DatesExtractedByOcr,
                d.Notes,
                d.CreatedDate
            ))
            .ToListAsync(cancellationToken);
    }
}

public class GetDocumentByIdQueryHandler : IRequestHandler<GetDocumentByIdQuery, EmployeeDocumentDto?>
{
    private readonly IApplicationDbContext _context;

    public GetDocumentByIdQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<EmployeeDocumentDto?> Handle(GetDocumentByIdQuery request, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;

        return await _context.EmployeeDocuments
            .Include(d => d.Employee)
            .Where(d => d.Id == request.Id && !d.IsDeleted)
            .Select(d => new EmployeeDocumentDto(
                d.Id,
                d.EmployeeId,
                d.Employee!.FullName,
                d.DocumentType,
                d.Title,
                d.OriginalFileName,
                d.FileSize,
                d.ValidFrom,
                d.ValidUntil,
                d.ValidUntil.HasValue && d.ValidUntil.Value < now,
                d.ValidUntil.HasValue && d.ValidUntil.Value >= now && d.ValidUntil.Value <= now.AddDays(30),
                d.DatesExtractedByOcr,
                d.Notes,
                d.CreatedDate
            ))
            .FirstOrDefaultAsync(cancellationToken);
    }
}

public class GetAllDocumentsQueryHandler : IRequestHandler<GetAllDocumentsQuery, PaginatedList<EmployeeDocumentDto>>
{
    private readonly IApplicationDbContext _context;

    public GetAllDocumentsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PaginatedList<EmployeeDocumentDto>> Handle(GetAllDocumentsQuery request, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var query = _context.EmployeeDocuments
            .Include(d => d.Employee)
            .Where(d => !d.IsDeleted);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(d => d.CreatedDate)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(d => new EmployeeDocumentDto(
                d.Id,
                d.EmployeeId,
                d.Employee!.FullName,
                d.DocumentType,
                d.Title,
                d.OriginalFileName,
                d.FileSize,
                d.ValidFrom,
                d.ValidUntil,
                d.ValidUntil.HasValue && d.ValidUntil.Value < now,
                d.ValidUntil.HasValue && d.ValidUntil.Value >= now && d.ValidUntil.Value <= now.AddDays(30),
                d.DatesExtractedByOcr,
                d.Notes,
                d.CreatedDate
            ))
            .ToListAsync(cancellationToken);

        return new PaginatedList<EmployeeDocumentDto>(items, totalCount, request.PageNumber, request.PageSize);
    }
}
