using AGVisitor.Domain.Entities;

namespace AGVisitor.Application.Interfaces;

/// <summary>
/// JWT token service interface.
/// </summary>
public interface IJwtService
{
    /// <summary>
    /// Generates JWT token for a user.
    /// </summary>
    string GenerateAccessToken(User user);
    
    /// <summary>
    /// Generates refresh token.
    /// </summary>
    string GenerateRefreshToken();
    
    /// <summary>
    /// Validates and returns claims from a token.
    /// </summary>
    Task<System.Security.Claims.ClaimsPrincipal?> ValidateTokenAsync(string token);
}
