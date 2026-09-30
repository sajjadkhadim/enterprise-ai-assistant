using EnterpriseAI.Application.Abstractions.Authentication;
using EnterpriseAI.Application.Abstractions.Persistence;
using EnterpriseAI.Application.Authentication.Login;
using EnterpriseAI.Application.Authentication.Register;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EnterpriseAI.Api.Controllers;

[ApiController]
[Route("api/v1/auth")]
public sealed class AuthenticationController : ControllerBase
{
    private readonly RegisterHandler _registerHandler;
    private readonly LoginHandler _loginHandler;
    private readonly ICurrentUser _currentUser;
    private readonly IUserRepository _userRepository;


    public AuthenticationController(
        RegisterHandler registerHandler,
        LoginHandler loginHandler,
        ICurrentUser currentUser,
        IUserRepository userRepository)
    {
        _registerHandler = registerHandler;
        _loginHandler = loginHandler;
        _currentUser = currentUser;
        _userRepository = userRepository;
    }

    [HttpPost("register")]
    public async Task<ActionResult<RegisterResponse>> Register(
        [FromBody] RegisterRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _registerHandler.HandleAsync(
            request,
            cancellationToken);

        var response = new RegisterResponse(
            result.UserId,
            result.Email,
            result.DisplayName,
            result.AccessToken,
            result.ExpiresInMinutes);

        return Ok(response);
    }

    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _loginHandler.HandleAsync(
            request,
            cancellationToken);

        var response = new LoginResponse(
            result.UserId,
            result.Email,
            result.DisplayName,
            result.AccessToken,
            result.ExpiresInMinutes);

        return Ok(response);
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> Me(
       CancellationToken cancellationToken)
    {
        var user =
            await _userRepository.GetByIdAsync(
                _currentUser.UserId,
                cancellationToken);

        if (user is null)
        {
            return NotFound();
        }

        return Ok(new
        {
            user.Id,
            user.Email,
            user.DisplayName,
            user.IsActive
        });
    }
}