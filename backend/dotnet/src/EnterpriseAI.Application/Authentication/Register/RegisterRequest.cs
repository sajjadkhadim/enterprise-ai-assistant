namespace EnterpriseAI.Application.Authentication.Register;

public sealed record RegisterRequest(
    string Email,
    string DisplayName,
    string Password);