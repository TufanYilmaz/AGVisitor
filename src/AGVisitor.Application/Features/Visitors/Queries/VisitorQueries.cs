using AGVisitor.Application.Common;
using AGVisitor.Application.DTOs;
using MediatR;

namespace AGVisitor.Application.Features.Visitors.Queries;

public record GetVisitorsQuery(
    int PageNumber = 1, 
    int PageSize = 10, 
    string? SearchTerm = null,
    DateTime? FromDate = null,
    DateTime? ToDate = null,
    Guid? HostEmployeeId = null
) : IRequest<PaginatedList<VisitorDto>>;

public record GetVisitorByIdQuery(Guid Id) : IRequest<VisitorDto?>;

public record GetTodaysVisitorsQuery() : IRequest<List<VisitorDto>>;
