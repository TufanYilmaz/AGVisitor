using AGVisitor.Application.DTOs;
using AGVisitor.Application.Interfaces;
using AGVisitor.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AGVisitor.Application.Features.Companies.Commands;

public class CreateCompanyCommandHandler : IRequestHandler<CreateCompanyCommand, Guid>
{
    private readonly IApplicationDbContext _context;

    public CreateCompanyCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Guid> Handle(CreateCompanyCommand request, CancellationToken cancellationToken)
    {
        var company = new Company
        {
            Id = Guid.NewGuid(),
            Name = request.Company.Name,
            TaxNumber = request.Company.TaxNumber,
            ContactEmail = request.Company.ContactEmail,
            ContactPhone = request.Company.ContactPhone,
            Address = request.Company.Address,
            IsActive = true,
            CreatedDate = DateTime.UtcNow,
            TenantId = null // Company acts as its own tenant root
        };

        // Set TenantId to its own Id (self-referencing for tenant isolation)
        company.TenantId = company.Id;

        _context.Companies.Add(company);
        await _context.SaveChangesAsync(cancellationToken);

        return company.Id;
    }
}

public class UpdateCompanyCommandHandler : IRequestHandler<UpdateCompanyCommand, bool>
{
    private readonly IApplicationDbContext _context;

    public UpdateCompanyCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(UpdateCompanyCommand request, CancellationToken cancellationToken)
    {
        var company = await _context.Companies
            .FirstOrDefaultAsync(c => c.Id == request.Id && !c.IsDeleted, cancellationToken);

        if (company == null)
            return false;

        company.Name = request.Company.Name;
        company.TaxNumber = request.Company.TaxNumber;
        company.IsActive = request.Company.IsActive;
        company.ContactEmail = request.Company.ContactEmail;
        company.ContactPhone = request.Company.ContactPhone;
        company.Address = request.Company.Address;
        company.UpdatedDate = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}

public class DeleteCompanyCommandHandler : IRequestHandler<DeleteCompanyCommand, bool>
{
    private readonly IApplicationDbContext _context;

    public DeleteCompanyCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(DeleteCompanyCommand request, CancellationToken cancellationToken)
    {
        var company = await _context.Companies
            .FirstOrDefaultAsync(c => c.Id == request.Id && !c.IsDeleted, cancellationToken);

        if (company == null)
            return false;

        // Soft delete per KVKK compliance
        company.IsDeleted = true;
        company.UpdatedDate = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
