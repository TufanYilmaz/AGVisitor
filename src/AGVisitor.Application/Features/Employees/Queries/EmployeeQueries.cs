using AGVisitor.Application.Common;
using AGVisitor.Application.DTOs;
using MediatR;

namespace AGVisitor.Application.Features.Employees.Queries;

public record GetEmployeesQuery(int PageNumber = 1, int PageSize = 10, string? SearchTerm = null, string? Department = null) 
    : IRequest<PaginatedList<EmployeeDto>>;

public record GetEmployeeByIdQuery(Guid Id) : IRequest<EmployeeDto?>;

public record GetEmployeeDocumentsQuery(Guid EmployeeId) : IRequest<List<EmployeeDocumentDto>>;
