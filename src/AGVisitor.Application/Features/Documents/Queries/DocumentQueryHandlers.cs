using AGVisitor.Application.Common;
using AGVisitor.Application.DTOs;
using AGVisitor.Application.Interfaces;
using AGVisitor.Domain.Interfaces;
using AGVisitor.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AGVisitor.Application.Features.Documents.Queries;

public class GetExpiringDocumentsQueryHandler : IRequestHandler<GetExpiringDocumentsQuery, List<EmployeeDocumentDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public GetExpiringDocumentsQueryHandler(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<List<EmployeeDocumentDto>> Handle(GetExpiringDocumentsQuery request, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var futureDate = now.AddDays(request.DaysAhead);
        var role = _currentUser.Role;
        var employeeId = _currentUser.EmployeeId;

        var query = _context.EmployeeDocuments
            .Include(d => d.Employee)
            .Where(d => !d.IsDeleted && 
                        d.ValidUntil.HasValue && 
                        d.ValidUntil.Value >= now && 
                        d.ValidUntil.Value <= futureDate);

        if (role == UserRole.CompanyEmployee.ToString() && employeeId.HasValue)
        {
            query = query.Where(d => d.EmployeeId == employeeId.Value);
        }

        return await query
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
    private readonly ICurrentUserService _currentUser;

    public GetExpiredDocumentsQueryHandler(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<List<EmployeeDocumentDto>> Handle(GetExpiredDocumentsQuery request, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var role = _currentUser.Role;
        var employeeId = _currentUser.EmployeeId;

        var query = _context.EmployeeDocuments
            .Include(d => d.Employee)
            .Where(d => !d.IsDeleted && d.ValidUntil.HasValue && d.ValidUntil.Value < now);

        if (role == UserRole.CompanyEmployee.ToString() && employeeId.HasValue)
        {
            query = query.Where(d => d.EmployeeId == employeeId.Value);
        }

        return await query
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
    private readonly ICurrentUserService _currentUser;

    public GetDocumentByIdQueryHandler(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<EmployeeDocumentDto?> Handle(GetDocumentByIdQuery request, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var role = _currentUser.Role;
        var employeeId = _currentUser.EmployeeId;

        var query = _context.EmployeeDocuments
            .Include(d => d.Employee)
            .Where(d => d.Id == request.Id && !d.IsDeleted);

        if (role == UserRole.CompanyEmployee.ToString() && employeeId.HasValue)
        {
            query = query.Where(d => d.EmployeeId == employeeId.Value);
        }

        return await query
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
    private readonly ICurrentUserService _currentUser;

    public GetAllDocumentsQueryHandler(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<PaginatedList<EmployeeDocumentDto>> Handle(GetAllDocumentsQuery request, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var role = _currentUser.Role;
        var employeeId = _currentUser.EmployeeId;

        var query = _context.EmployeeDocuments
            .Include(d => d.Employee)
            .Where(d => !d.IsDeleted);

        if (role == UserRole.CompanyEmployee.ToString() && employeeId.HasValue)
        {
            query = query.Where(d => d.EmployeeId == employeeId.Value);
        }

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
