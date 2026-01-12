using AGVisitor.Application.Common;
using AGVisitor.Application.DTOs;
using AGVisitor.Application.Interfaces;
using AGVisitor.Domain.Interfaces;
using AGVisitor.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AGVisitor.Application.Features.Employees.Queries;

public class GetEmployeesQueryHandler : IRequestHandler<GetEmployeesQuery, PaginatedList<EmployeeDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public GetEmployeesQueryHandler(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<PaginatedList<EmployeeDto>> Handle(GetEmployeesQuery request, CancellationToken cancellationToken)
    {
        var role = _currentUser.Role;
        var employeeId = _currentUser.EmployeeId;

        var query = _context.Employees
            .Where(e => !e.IsDeleted)
            .AsQueryable();

        // PortalAdmin can see all.
        // CompanyAdmin can see all in tenant (handled by DB filters).
        // CompanyEmployee: User request says "employee only see there visits", 
        // but maybe they can see a list of colleagues for dropdowns? 
        // For Index, we might want to restrict them to just themselves if strict.
        if (role == UserRole.CompanyEmployee.ToString() && employeeId.HasValue)
        {
            query = query.Where(e => e.Id == employeeId.Value);
        }

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var searchTerm = request.SearchTerm.ToLower();
            query = query.Where(e => 
                e.FullName.ToLower().Contains(searchTerm) || 
                e.Email.ToLower().Contains(searchTerm) ||
                (e.EmployeeNumber != null && e.EmployeeNumber.Contains(searchTerm)));
        }

        if (!string.IsNullOrWhiteSpace(request.Department))
        {
            query = query.Where(e => e.Department == request.Department);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(e => e.FullName)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(e => new EmployeeDto(
                e.Id,
                e.FullName,
                e.Email,
                e.Phone,
                e.Department,
                e.Position,
                e.IsActive,
                e.EmployeeNumber,
                e.Documents.Count(d => !d.IsDeleted),
                e.Documents.Count(d => !d.IsDeleted && d.ValidUntil.HasValue && d.ValidUntil.Value < DateTime.UtcNow)
            ))
            .ToListAsync(cancellationToken);

        return new PaginatedList<EmployeeDto>(items, totalCount, request.PageNumber, request.PageSize);
    }
}

public class GetEmployeeByIdQueryHandler : IRequestHandler<GetEmployeeByIdQuery, EmployeeDto?>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public GetEmployeeByIdQueryHandler(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<EmployeeDto?> Handle(GetEmployeeByIdQuery request, CancellationToken cancellationToken)
    {
        var role = _currentUser.Role;
        var employeeId = _currentUser.EmployeeId;

        var query = _context.Employees
            .Where(e => e.Id == request.Id && !e.IsDeleted);

        if (role == UserRole.CompanyEmployee.ToString() && employeeId.HasValue)
        {
            if (request.Id != employeeId.Value)
                return null; // Unauthorized
        }

        return await query
            .Select(e => new EmployeeDto(
                e.Id,
                e.FullName,
                e.Email,
                e.Phone,
                e.Department,
                e.Position,
                e.IsActive,
                e.EmployeeNumber,
                e.Documents.Count(d => !d.IsDeleted),
                e.Documents.Count(d => !d.IsDeleted && d.ValidUntil.HasValue && d.ValidUntil.Value < DateTime.UtcNow)
            ))
            .FirstOrDefaultAsync(cancellationToken);
    }
}

public class GetEmployeeDocumentsQueryHandler : IRequestHandler<GetEmployeeDocumentsQuery, List<EmployeeDocumentDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public GetEmployeeDocumentsQueryHandler(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<List<EmployeeDocumentDto>> Handle(GetEmployeeDocumentsQuery request, CancellationToken cancellationToken)
    {
        var role = _currentUser.Role;
        var employeeId = _currentUser.EmployeeId;

        if (role == UserRole.CompanyEmployee.ToString() && employeeId.HasValue)
        {
            if (request.EmployeeId != employeeId.Value)
                return new List<EmployeeDocumentDto>(); // Unauthorized or empty
        }

        return await _context.EmployeeDocuments
            .Include(d => d.Employee)
            .Where(d => d.EmployeeId == request.EmployeeId && !d.IsDeleted)
            .OrderByDescending(d => d.CreatedDate)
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
                d.ValidUntil.HasValue && d.ValidUntil.Value < DateTime.UtcNow,
                d.ValidUntil.HasValue && d.ValidUntil.Value >= DateTime.UtcNow && d.ValidUntil.Value <= DateTime.UtcNow.AddDays(30),
                d.DatesExtractedByOcr,
                d.Notes,
                d.CreatedDate
            ))
            .ToListAsync(cancellationToken);
    }
}
