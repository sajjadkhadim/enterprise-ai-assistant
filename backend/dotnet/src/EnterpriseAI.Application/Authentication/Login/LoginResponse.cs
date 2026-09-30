namespace EnterpriseAI.Application.Authentication.Login;

public sealed record LoginResponse(
    Guid UserId,
    string Email,
    string DisplayName,
    string AccessToken,
    int ExpiresInMinutes);