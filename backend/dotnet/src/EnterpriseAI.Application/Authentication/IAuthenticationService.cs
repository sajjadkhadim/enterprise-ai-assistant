namespace EnterpriseAI.Application.Authentication;

public interface IAuthenticationService
{
    Task<AuthenticationResult> RegisterAsync(
        string email,
        string displayName,
        string password,
        CancellationToken cancellationToken = default);

    Task<AuthenticationResult> LoginAsync(
        string email,
        string password,
        CancellationToken cancellationToken = default);
}