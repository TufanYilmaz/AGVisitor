using AGVisitor.Application.DTOs;
using MediatR;

namespace AGVisitor.Application.Features.Employees.Commands;

public record CreateEmployeeCommand(CreateEmployeeDto Employee) : IRequest<Guid>;
public record UpdateEmployeeCommand(Guid Id, UpdateEmployeeDto Employee) : IRequest<bool>;
public record DeleteEmployeeCommand(Guid Id) : IRequest<bool>;
