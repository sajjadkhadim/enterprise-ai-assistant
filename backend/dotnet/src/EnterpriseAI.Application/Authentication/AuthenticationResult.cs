namespace EnterpriseAI.Application.Authentication;

public sealed record AuthenticationResult(
    Guid UserId,
    string Email,
    string DisplayName,
    string AccessToken,
    int ExpiresInMinutes);