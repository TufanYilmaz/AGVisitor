using AGVisitor.Application.DTOs;
using MediatR;

namespace AGVisitor.Application.Features.Auth.Commands;

/// <summary>
/// Login command for all user types.
/// The handler determines the user type based on the email.
/// </summary>
public record LoginCommand(string Email, string Password) : IRequest<LoginResponseDto?>;

/// <summary>
/// Refresh token command.
/// </summary>
public record RefreshTokenCommand(string RefreshToken) : IRequest<LoginResponseDto?>;

/// <summary>
/// Create user command (for admin use).
/// </summary>
public record CreateUserCommand(CreateUserDto User) : IRequest<Guid>;
