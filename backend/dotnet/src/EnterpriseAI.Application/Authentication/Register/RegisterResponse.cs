namespace EnterpriseAI.Application.Authentication.Register;

public sealed record RegisterResponse(
    Guid UserId,
    string Email,
    string DisplayName,
    string AccessToken,
    int ExpiresInMinutes);