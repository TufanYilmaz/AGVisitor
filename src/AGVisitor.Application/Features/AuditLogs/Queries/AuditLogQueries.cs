using AGVisitor.Application.Common;
using AGVisitor.Application.DTOs;
using AGVisitor.Application.Interfaces;
using AGVisitor.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AGVisitor.Application.Features.AuditLogs.Queries;

public record GetAuditLogsQuery(
    int PageNumber = 1, 
    int PageSize = 20,
    string? EntityName = null,
    AuditActionType? ActionType = null,
    DateTime? FromDate = null,
    DateTime? ToDate = null
) : IRequest<PaginatedList<AuditLogDto>>;

public class GetAuditLogsQueryHandler : IRequestHandler<GetAuditLogsQuery, PaginatedList<AuditLogDto>>
{
    private readonly IApplicationDbContext _context;

    public GetAuditLogsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PaginatedList<AuditLogDto>> Handle(GetAuditLogsQuery request, CancellationToken cancellationToken)
    {
        var query = _context.AuditLogs.AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.EntityName))
            query = query.Where(a => a.EntityName == request.EntityName);

        if (request.ActionType.HasValue)
            query = query.Where(a => a.ActionType == request.ActionType.Value);

        if (request.FromDate.HasValue)
            query = query.Where(a => a.PerformedAt >= request.FromDate.Value);

        if (request.ToDate.HasValue)
            query = query.Where(a => a.PerformedAt <= request.ToDate.Value);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(a => a.PerformedAt)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(a => new AuditLogDto(
                a.Id,
                a.EntityName,
                a.EntityId,
                a.ActionType,
                a.PerformedByName,
                a.PerformedAt,
                a.IpAddress
            ))
            .ToListAsync(cancellationToken);

        return new PaginatedList<AuditLogDto>(items, totalCount, request.PageNumber, request.PageSize);
    }
}
