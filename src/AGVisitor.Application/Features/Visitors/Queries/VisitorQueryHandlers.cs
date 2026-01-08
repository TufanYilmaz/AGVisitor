using AGVisitor.Application.Common;
using AGVisitor.Application.DTOs;
using AGVisitor.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AGVisitor.Application.Features.Visitors.Queries;

public class GetVisitorsQueryHandler : IRequestHandler<GetVisitorsQuery, PaginatedList<VisitorDto>>
{
    private readonly IApplicationDbContext _context;

    public GetVisitorsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PaginatedList<VisitorDto>> Handle(GetVisitorsQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Visitors
            .Include(v => v.HostEmployee)
            .Where(v => !v.IsDeleted)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var searchTerm = request.SearchTerm.ToLower();
            query = query.Where(v => 
                v.FullName.ToLower().Contains(searchTerm) || 
                (v.VisitorCompany != null && v.VisitorCompany.ToLower().Contains(searchTerm)));
        }

        if (request.FromDate.HasValue)
            query = query.Where(v => v.VisitDate >= request.FromDate.Value);

        if (request.ToDate.HasValue)
            query = query.Where(v => v.VisitDate <= request.ToDate.Value);

        if (request.HostEmployeeId.HasValue)
            query = query.Where(v => v.HostEmployeeId == request.HostEmployeeId.Value);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(v => v.VisitDate)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(v => new VisitorDto(
                v.Id,
                v.FullName,
                v.IdentityNumber,
                v.VisitorCompany,
                v.Phone,
                v.Email,
                v.VisitDate,
                v.CheckInTime,
                v.CheckOutTime,
                v.Purpose,
                v.BadgeNumber,
                v.HostEmployeeId,
                v.HostEmployee != null ? v.HostEmployee.FullName : null,
                v.IsAnonymized
            ))
            .ToListAsync(cancellationToken);

        return new PaginatedList<VisitorDto>(items, totalCount, request.PageNumber, request.PageSize);
    }
}

public class GetVisitorByIdQueryHandler : IRequestHandler<GetVisitorByIdQuery, VisitorDto?>
{
    private readonly IApplicationDbContext _context;

    public GetVisitorByIdQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<VisitorDto?> Handle(GetVisitorByIdQuery request, CancellationToken cancellationToken)
    {
        return await _context.Visitors
            .Include(v => v.HostEmployee)
            .Where(v => v.Id == request.Id && !v.IsDeleted)
            .Select(v => new VisitorDto(
                v.Id,
                v.FullName,
                v.IdentityNumber,
                v.VisitorCompany,
                v.Phone,
                v.Email,
                v.VisitDate,
                v.CheckInTime,
                v.CheckOutTime,
                v.Purpose,
                v.BadgeNumber,
                v.HostEmployeeId,
                v.HostEmployee != null ? v.HostEmployee.FullName : null,
                v.IsAnonymized
            ))
            .FirstOrDefaultAsync(cancellationToken);
    }
}

public class GetTodaysVisitorsQueryHandler : IRequestHandler<GetTodaysVisitorsQuery, List<VisitorDto>>
{
    private readonly IApplicationDbContext _context;

    public GetTodaysVisitorsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<VisitorDto>> Handle(GetTodaysVisitorsQuery request, CancellationToken cancellationToken)
    {
        var today = DateTime.UtcNow.Date;
        var tomorrow = today.AddDays(1);

        return await _context.Visitors
            .Include(v => v.HostEmployee)
            .Where(v => !v.IsDeleted && v.VisitDate >= today && v.VisitDate < tomorrow)
            .OrderBy(v => v.VisitDate)
            .Select(v => new VisitorDto(
                v.Id,
                v.FullName,
                v.IdentityNumber,
                v.VisitorCompany,
                v.Phone,
                v.Email,
                v.VisitDate,
                v.CheckInTime,
                v.CheckOutTime,
                v.Purpose,
                v.BadgeNumber,
                v.HostEmployeeId,
                v.HostEmployee != null ? v.HostEmployee.FullName : null,
                v.IsAnonymized
            ))
            .ToListAsync(cancellationToken);
    }
}
