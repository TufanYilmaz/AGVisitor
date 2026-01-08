using AGVisitor.Application.DTOs;
using MediatR;

namespace AGVisitor.Application.Features.Companies.Commands;

/// <summary>
/// Command to create a new company (tenant).
/// Only PortalAdmin can execute this command.
/// </summary>
public record CreateCompanyCommand(CreateCompanyDto Company) : IRequest<Guid>;

/// <summary>
/// Command to update an existing company.
/// </summary>
public record UpdateCompanyCommand(Guid Id, UpdateCompanyDto Company) : IRequest<bool>;

/// <summary>
/// Command to soft delete a company.
/// </summary>
public record DeleteCompanyCommand(Guid Id) : IRequest<bool>;
