using AGVisitor.Application.DTOs;
using MediatR;

namespace AGVisitor.Application.Features.Visitors.Commands;

public record CreateVisitorCommand(CreateVisitorDto Visitor) : IRequest<Guid>;
public record UpdateVisitorCommand(Guid Id, UpdateVisitorDto Visitor) : IRequest<bool>;
public record DeleteVisitorCommand(Guid Id) : IRequest<bool>;
public record CheckInVisitorCommand(Guid Id) : IRequest<bool>;
public record CheckOutVisitorCommand(Guid Id) : IRequest<bool>;

/// <summary>
/// Anonymizes visitor data per KVKK/GDPR request.
/// Replaces personal data with anonymized values.
/// </summary>
public record AnonymizeVisitorCommand(Guid Id) : IRequest<bool>;
