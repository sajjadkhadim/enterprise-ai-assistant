namespace EnterpriseAI.Application.Abstractions.Security;

public interface IJwtTokenGenerator
{
    string GenerateToken(
        Guid userId,
        string email);
}