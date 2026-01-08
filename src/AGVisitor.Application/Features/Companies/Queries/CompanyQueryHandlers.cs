using AGVisitor.Application.Common;
using AGVisitor.Application.DTOs;
using AGVisitor.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AGVisitor.Application.Features.Companies.Queries;

public class GetCompaniesQueryHandler : IRequestHandler<GetCompaniesQuery, PaginatedList<CompanyDto>>
{
    private readonly IApplicationDbContext _context;

    public GetCompaniesQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PaginatedList<CompanyDto>> Handle(GetCompaniesQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Companies
            .Where(c => !c.IsDeleted)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var searchTerm = request.SearchTerm.ToLower();
            query = query.Where(c => 
                c.Name.ToLower().Contains(searchTerm) || 
                c.TaxNumber.Contains(searchTerm));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(c => c.Name)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(c => new CompanyDto(
                c.Id,
                c.Name,
                c.TaxNumber,
                c.IsActive,
                c.ContactEmail,
                c.ContactPhone,
                c.Address,
                c.CreatedDate
            ))
            .ToListAsync(cancellationToken);

        return new PaginatedList<CompanyDto>(items, totalCount, request.PageNumber, request.PageSize);
    }
}

public class GetCompanyByIdQueryHandler : IRequestHandler<GetCompanyByIdQuery, CompanyDto?>
{
    private readonly IApplicationDbContext _context;

    public GetCompanyByIdQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<CompanyDto?> Handle(GetCompanyByIdQuery request, CancellationToken cancellationToken)
    {
        var company = await _context.Companies
            .Where(c => c.Id == request.Id && !c.IsDeleted)
            .Select(c => new CompanyDto(
                c.Id,
                c.Name,
                c.TaxNumber,
                c.IsActive,
                c.ContactEmail,
                c.ContactPhone,
                c.Address,
                c.CreatedDate
            ))
            .FirstOrDefaultAsync(cancellationToken);

        return company;
    }
}
