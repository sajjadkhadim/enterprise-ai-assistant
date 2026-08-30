using EnterpriseAI.Domain.Common;

namespace EnterpriseAI.Domain.Entities;

public sealed class User : Entity
{
    private User()
    {
    }

    private User(
        Guid id,
        string email,
        string displayName)
        : base(id)
    {
        Email = email;
        DisplayName = displayName;
        IsActive = true;
    }

    public string Email { get; private set; } = null!;

    public string DisplayName { get; private set; } = null!;

    public bool IsActive { get; private set; }

    public static User Create(
        string email,
        string displayName)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException(
                "Email is required.",
                nameof(email));

        if (string.IsNullOrWhiteSpace(displayName))
            throw new ArgumentException(
                "Display name is required.",
                nameof(displayName));

        return new User(
            Guid.NewGuid(),
            email.Trim().ToLowerInvariant(),
            displayName.Trim());
    }

    public void Deactivate()
    {
        IsActive = false;
    }

    public void Activate()
    {
        IsActive = true;
    }

    public void UpdateDisplayName(string displayName)
    {
        if (string.IsNullOrWhiteSpace(displayName))
            throw new ArgumentException(
                "Display name is required.",
                nameof(displayName));

        DisplayName = displayName.Trim();
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}