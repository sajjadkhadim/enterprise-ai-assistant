using EnterpriseAI.Application.Abstractions.Persistence;
using EnterpriseAI.Application.Abstractions.Security;
using EnterpriseAI.Application.Authentication;

namespace EnterpriseAI.Application.Authentication.Register;

public sealed class RegisterHandler
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;

    public RegisterHandler(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IJwtTokenGenerator jwtTokenGenerator)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    public async Task<AuthenticationResult> HandleAsync(
        RegisterRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Email))
            throw new ArgumentException("Email is required.");

        if (string.IsNullOrWhiteSpace(request.DisplayName))
            throw new ArgumentException("Display name is required.");

        if (string.IsNullOrWhiteSpace(request.Password))
            throw new ArgumentException("Password is required.");

        if (request.Password.Length < 8)
            throw new ArgumentException(
                "Password must be at least 8 characters.");

        var email = request.Email
            .Trim()
            .ToLowerInvariant();

        var existingUser =
            await _userRepository.GetByEmailAsync(
                email,
                cancellationToken);

        if (existingUser is not null)
        {
            throw new InvalidOperationException(
                "A user with this email already exists.");
        }

        var passwordHash =
            _passwordHasher.Hash(request.Password);

        var user = Domain.Entities.User.Create(
            email,
            request.DisplayName,
            passwordHash);

        await _userRepository.AddAsync(
            user,
            cancellationToken);

        var token =
            _jwtTokenGenerator.GenerateToken(
                user.Id,
                user.Email);

        return new AuthenticationResult(
            user.Id,
            user.Email,
            user.DisplayName,
            token,
            60);
    }
}