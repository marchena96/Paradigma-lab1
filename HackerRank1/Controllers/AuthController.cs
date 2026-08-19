using HackerRank1.Application.DTOs;
using HackerRank1.Application.Interfaces;
using HackerRank1.Application.Services;
using HackerRank1.Configuration;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HackerRank1.Controllers;

[ApiController]
public class AuthController : ControllerBase
{
    private readonly IAuthenticationService _authenticationService;
    private readonly JwtSettings _jwtSettings;

    public AuthController(IAuthenticationService authenticationService, JwtSettings jwtSettings)
    {
        _authenticationService = authenticationService;
        _jwtSettings = jwtSettings;
    }

    [HttpPost("/login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login(User user)
    {
        var validuser = await _authenticationService.AuthenticateAsync(user.Email, user.Password);
        if (validuser is null)
            return Unauthorized();

        var token = TokenGenerator.GenerateToken(
            validuser,
            _jwtSettings.Issuer,
            _jwtSettings.Audience,
            _jwtSettings.SecretKey);

        return Ok(new TokenResponse(token));
    }
}
