namespace EnterpriseAI.Application.Authentication.Login;

public sealed record LoginRequest(
    string Email,
    string Password);