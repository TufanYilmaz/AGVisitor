using AGVisitor.Application.Interfaces;
using AGVisitor.Domain.Entities;
using AGVisitor.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace AGVisitor.Application.Features.Visitors.Commands;

public class CreateVisitorCommandHandler : IRequestHandler<CreateVisitorCommand, Guid>
{
    private readonly IApplicationDbContext _context;
    private readonly ITenantService _tenantService;

    public CreateVisitorCommandHandler(IApplicationDbContext context, ITenantService tenantService)
    {
        _context = context;
        _tenantService = tenantService;
    }

    public async Task<Guid> Handle(CreateVisitorCommand request, CancellationToken cancellationToken)
    {
        var visitor = new Visitor
        {
            Id = Guid.NewGuid(),
            TenantId = _tenantService.GetCurrentTenantId(),
            FullName = request.Visitor.FullName,
            IdentityNumber = request.Visitor.IdentityNumber,
            VisitorCompany = request.Visitor.VisitorCompany,
            Phone = request.Visitor.Phone,
            Email = request.Visitor.Email,
            VisitDate = request.Visitor.VisitDate,
            Purpose = request.Visitor.Purpose,
            HostEmployeeId = request.Visitor.HostEmployeeId,
            CreatedDate = DateTime.UtcNow
        };

        _context.Visitors.Add(visitor);
        await _context.SaveChangesAsync(cancellationToken);

        return visitor.Id;
    }
}

public class UpdateVisitorCommandHandler : IRequestHandler<UpdateVisitorCommand, bool>
{
    private readonly IApplicationDbContext _context;

    public UpdateVisitorCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(UpdateVisitorCommand request, CancellationToken cancellationToken)
    {
        var visitor = await _context.Visitors
            .FirstOrDefaultAsync(v => v.Id == request.Id && !v.IsDeleted, cancellationToken);

        if (visitor == null || visitor.IsAnonymized)
            return false;

        visitor.FullName = request.Visitor.FullName;
        visitor.IdentityNumber = request.Visitor.IdentityNumber;
        visitor.VisitorCompany = request.Visitor.VisitorCompany;
        visitor.Phone = request.Visitor.Phone;
        visitor.Email = request.Visitor.Email;
        visitor.VisitDate = request.Visitor.VisitDate;
        visitor.Purpose = request.Visitor.Purpose;
        visitor.HostEmployeeId = request.Visitor.HostEmployeeId;
        visitor.UpdatedDate = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}

public class DeleteVisitorCommandHandler : IRequestHandler<DeleteVisitorCommand, bool>
{
    private readonly IApplicationDbContext _context;

    public DeleteVisitorCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(DeleteVisitorCommand request, CancellationToken cancellationToken)
    {
        var visitor = await _context.Visitors
            .FirstOrDefaultAsync(v => v.Id == request.Id && !v.IsDeleted, cancellationToken);

        if (visitor == null)
            return false;

        visitor.IsDeleted = true;
        visitor.UpdatedDate = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}

public class CheckInVisitorCommandHandler : IRequestHandler<CheckInVisitorCommand, bool>
{
    private readonly IApplicationDbContext _context;

    public CheckInVisitorCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(CheckInVisitorCommand request, CancellationToken cancellationToken)
    {
        var visitor = await _context.Visitors
            .FirstOrDefaultAsync(v => v.Id == request.Id && !v.IsDeleted, cancellationToken);

        if (visitor == null)
            return false;

        visitor.CheckInTime = DateTime.UtcNow;
        visitor.UpdatedDate = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}

public class CheckOutVisitorCommandHandler : IRequestHandler<CheckOutVisitorCommand, bool>
{
    private readonly IApplicationDbContext _context;

    public CheckOutVisitorCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(CheckOutVisitorCommand request, CancellationToken cancellationToken)
    {
        var visitor = await _context.Visitors
            .FirstOrDefaultAsync(v => v.Id == request.Id && !v.IsDeleted, cancellationToken);

        if (visitor == null)
            return false;

        visitor.CheckOutTime = DateTime.UtcNow;
        visitor.UpdatedDate = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}

/// <summary>
/// Handler for KVKK/GDPR anonymization of visitor data.
/// Replaces personal data fields with anonymized values while preserving the record.
/// </summary>
public class AnonymizeVisitorCommandHandler : IRequestHandler<AnonymizeVisitorCommand, bool>
{
    private readonly IApplicationDbContext _context;

    public AnonymizeVisitorCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(AnonymizeVisitorCommand request, CancellationToken cancellationToken)
    {
        var visitor = await _context.Visitors
            .FirstOrDefaultAsync(v => v.Id == request.Id && !v.IsDeleted, cancellationToken);

        if (visitor == null || visitor.IsAnonymized)
            return false;

        // Hash the identity number before anonymizing for audit purposes
        var hashSuffix = ComputeHash(visitor.IdentityNumber).Substring(0, 8);

        // Anonymize personal data per KVKK/GDPR
        visitor.FullName = $"ANONYMIZED-{hashSuffix}";
        visitor.IdentityNumber = $"ANON-{hashSuffix}";
        visitor.Phone = null;
        visitor.Email = null;
        visitor.VisitorCompany = null;
        visitor.IsAnonymized = true;
        visitor.UpdatedDate = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static string ComputeHash(string input)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        return Convert.ToHexString(bytes);
    }
}
