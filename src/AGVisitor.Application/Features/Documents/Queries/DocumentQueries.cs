using AGVisitor.Application.Common;
using AGVisitor.Application.DTOs;
using MediatR;

namespace AGVisitor.Application.Features.Documents.Queries;

public record GetExpiringDocumentsQuery(int DaysAhead = 30) : IRequest<List<EmployeeDocumentDto>>;
public record GetExpiredDocumentsQuery() : IRequest<List<EmployeeDocumentDto>>;
public record GetDocumentByIdQuery(Guid Id) : IRequest<EmployeeDocumentDto?>;
public record GetAllDocumentsQuery(int PageNumber = 1, int PageSize = 10) : IRequest<PaginatedList<EmployeeDocumentDto>>;
