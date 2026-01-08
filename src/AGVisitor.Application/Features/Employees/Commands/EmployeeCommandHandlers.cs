using AGVisitor.Application.Interfaces;
using AGVisitor.Domain.Entities;
using AGVisitor.Domain.Enums;
using AGVisitor.Domain.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AGVisitor.Application.Features.Employees.Commands;

public class CreateEmployeeCommandHandler : IRequestHandler<CreateEmployeeCommand, Guid>
{
    private readonly IApplicationDbContext _context;
    private readonly ITenantService _tenantService;
    private readonly IPasswordHasher<User> _passwordHasher;

    public CreateEmployeeCommandHandler(
        IApplicationDbContext context, 
        ITenantService tenantService,
        IPasswordHasher<User> passwordHasher)
    {
        _context = context;
        _tenantService = tenantService;
        _passwordHasher = passwordHasher;
    }

    public async Task<Guid> Handle(CreateEmployeeCommand request, CancellationToken cancellationToken)
    {
        var tenantId = _tenantService.GetCurrentTenantId();
        
        var employee = new Employee
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            FullName = request.Employee.FullName,
            Email = request.Employee.Email,
            Phone = request.Employee.Phone,
            Department = request.Employee.Department,
            Position = request.Employee.Position,
            EmployeeNumber = request.Employee.EmployeeNumber,
            IsActive = true,
            CreatedDate = DateTime.UtcNow
        };

        // Optionally create a user account for the employee
        if (request.Employee.CreateUserAccount && !string.IsNullOrEmpty(request.Employee.Password))
        {
            var user = new User
            {
                Id = Guid.NewGuid(),
                TenantId = tenantId,
                Email = request.Employee.Email,
                FullName = request.Employee.FullName,
                Role = UserRole.CompanyEmployee,
                IsActive = true,
                CreatedDate = DateTime.UtcNow
            };
            user.PasswordHash = _passwordHasher.HashPassword(user, request.Employee.Password);

            _context.Users.Add(user);
            employee.UserId = user.Id;
        }

        _context.Employees.Add(employee);
        await _context.SaveChangesAsync(cancellationToken);

        return employee.Id;
    }
}

public class UpdateEmployeeCommandHandler : IRequestHandler<UpdateEmployeeCommand, bool>
{
    private readonly IApplicationDbContext _context;

    public UpdateEmployeeCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(UpdateEmployeeCommand request, CancellationToken cancellationToken)
    {
        var employee = await _context.Employees
            .FirstOrDefaultAsync(e => e.Id == request.Id && !e.IsDeleted, cancellationToken);

        if (employee == null)
            return false;

        employee.FullName = request.Employee.FullName;
        employee.Email = request.Employee.Email;
        employee.Phone = request.Employee.Phone;
        employee.Department = request.Employee.Department;
        employee.Position = request.Employee.Position;
        employee.IsActive = request.Employee.IsActive;
        employee.EmployeeNumber = request.Employee.EmployeeNumber;
        employee.UpdatedDate = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}

public class DeleteEmployeeCommandHandler : IRequestHandler<DeleteEmployeeCommand, bool>
{
    private readonly IApplicationDbContext _context;

    public DeleteEmployeeCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(DeleteEmployeeCommand request, CancellationToken cancellationToken)
    {
        var employee = await _context.Employees
            .FirstOrDefaultAsync(e => e.Id == request.Id && !e.IsDeleted, cancellationToken);

        if (employee == null)
            return false;

        employee.IsDeleted = true;
        employee.UpdatedDate = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
