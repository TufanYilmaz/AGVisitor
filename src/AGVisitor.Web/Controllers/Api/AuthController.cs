using AGVisitor.Application.DTOs;
using AGVisitor.Application.Features.Auth.Commands;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AGVisitor.Web.Controllers.Api;

/// <summary>
/// Authentication API controller.
/// Provides login endpoints for Portal/Company/Employee users.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;

    public AuthController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Portal Admin login endpoint.
    /// </summary>
    [HttpPost("portal/login")]
    public async Task<ActionResult<LoginResponseDto>> PortalLogin([FromBody] LoginDto dto)
    {
        var result = await _mediator.Send(new LoginCommand(dto.Email, dto.Password));
        
        if (result == null)
            return Unauthorized(new { message = "Invalid email or password" });

        if (result.User.Role != Domain.Enums.UserRole.PortalAdmin)
            return Unauthorized(new { message = "Access denied. Portal Admin credentials required." });

        SetTokenCookie(result.AccessToken, result.RefreshToken);
        return Ok(result);
    }

    /// <summary>
    /// Company Admin login endpoint.
    /// </summary>
    [HttpPost("company/login")]
    public async Task<ActionResult<LoginResponseDto>> CompanyLogin([FromBody] LoginDto dto)
    {
        var result = await _mediator.Send(new LoginCommand(dto.Email, dto.Password));
        
        if (result == null)
            return Unauthorized(new { message = "Invalid email or password" });

        if (result.User.Role == Domain.Enums.UserRole.CompanyEmployee)
            return Unauthorized(new { message = "Access denied. Company Admin credentials required." });

        SetTokenCookie(result.AccessToken, result.RefreshToken);
        return Ok(result);
    }

    /// <summary>
    /// Employee login endpoint.
    /// </summary>
    [HttpPost("employee/login")]
    public async Task<ActionResult<LoginResponseDto>> EmployeeLogin([FromBody] LoginDto dto)
    {
        var result = await _mediator.Send(new LoginCommand(dto.Email, dto.Password));
        
        if (result == null)
            return Unauthorized(new { message = "Invalid email or password" });

        SetTokenCookie(result.AccessToken, result.RefreshToken);
        return Ok(result);
    }

    /// <summary>
    /// Generic login endpoint (determines user type automatically).
    /// </summary>
    [HttpPost("login")]
    public async Task<ActionResult<LoginResponseDto>> Login([FromBody] LoginDto dto)
    {
        var result = await _mediator.Send(new LoginCommand(dto.Email, dto.Password));
        
        if (result == null)
            return Unauthorized(new { message = "Invalid email or password" });

        SetTokenCookie(result.AccessToken, result.RefreshToken);
        return Ok(result);
    }

    /// <summary>
    /// Refresh access token.
    /// </summary>
    [HttpPost("refresh")]
    public async Task<ActionResult<LoginResponseDto>> RefreshToken([FromBody] RefreshTokenDto dto)
    {
        var result = await _mediator.Send(new RefreshTokenCommand(dto.RefreshToken));
        
        if (result == null)
            return Unauthorized(new { message = "Invalid or expired refresh token" });

        SetTokenCookie(result.AccessToken, result.RefreshToken);
        return Ok(result);
    }

    /// <summary>
    /// Logout - clears auth cookies.
    /// </summary>
    [HttpPost("logout")]
    [Authorize]
    public IActionResult Logout()
    {
        Response.Cookies.Delete("access_token");
        Response.Cookies.Delete("refresh_token");
        return Ok(new { message = "Logged out successfully" });
    }

    /// <summary>
    /// Get current user info.
    /// </summary>
    [HttpGet("me")]
    [Authorize]
    public IActionResult GetCurrentUser()
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        var email = User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value;
        var name = User.FindFirst(System.Security.Claims.ClaimTypes.Name)?.Value;
        var role = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;
        var tenantId = User.FindFirst("TenantId")?.Value;

        return Ok(new
        {
            UserId = userId,
            Email = email,
            Name = name,
            Role = role,
            TenantId = tenantId
        });
    }

    private void SetTokenCookie(string accessToken, string refreshToken)
    {
        var cookieOptions = new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Expires = DateTime.UtcNow.AddHours(1)
        };

        Response.Cookies.Append("access_token", accessToken, cookieOptions);

        cookieOptions.Expires = DateTime.UtcNow.AddDays(7);
        Response.Cookies.Append("refresh_token", refreshToken, cookieOptions);
    }
}
