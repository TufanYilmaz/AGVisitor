using AGVisitor.Application.Common;
using AGVisitor.Application.DTOs;
using MediatR;

namespace AGVisitor.Application.Features.Companies.Queries;

/// <summary>
/// Query to get paginated list of companies.
/// Only PortalAdmin can see all companies.
/// </summary>
public record GetCompaniesQuery(int PageNumber = 1, int PageSize = 10, string? SearchTerm = null) 
    : IRequest<PaginatedList<CompanyDto>>;

/// <summary>
/// Query to get a single company by ID.
/// </summary>
public record GetCompanyByIdQuery(Guid Id) : IRequest<CompanyDto?>;
