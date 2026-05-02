using apipos.Api.Contracts.Auth;
using apipos.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace apipos.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _auth;

    public AuthController(IAuthService auth)
    {
        _auth = auth;
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login([FromBody] LoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
        {
            return BadRequest();
        }

        var result = await _auth.LoginAsync(request.Email, request.Password);
        if (result is null)
        {
            return Unauthorized();
        }

        return Ok(new AuthResponse(
            result.UserId,
            result.Email,
            result.AccessToken,
            result.RefreshToken,
            result.AccessTokenExpiresAt));
    }

    [HttpPost("refresh")]
    public async Task<ActionResult<AuthResponse>> Refresh([FromBody] RefreshRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.RefreshToken))
        {
            return BadRequest();
        }

        var result = await _auth.RefreshAsync(request.RefreshToken);
        if (result is null)
        {
            return Unauthorized();
        }

        return Ok(new AuthResponse(
            result.UserId,
            result.Email,
            result.AccessToken,
            result.RefreshToken,
            result.AccessTokenExpiresAt));
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout([FromBody] RefreshRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.RefreshToken))
        {
            return BadRequest();
        }

        var success = await _auth.LogoutAsync(request.RefreshToken);
        if (!success)
        {
            return NotFound();
        }

        return NoContent();
    }
}
