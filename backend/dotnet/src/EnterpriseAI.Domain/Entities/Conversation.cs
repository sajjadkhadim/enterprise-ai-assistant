using EnterpriseAI.Domain.Common;

namespace EnterpriseAI.Domain.Entities;

public sealed class Conversation : Entity
{
    private Conversation()
    {
    }

    private Conversation(
        Guid id,
        Guid userId,
        string title)
        : base(id)
    {
        UserId = userId;
        Title = title;
    }

    public Guid UserId { get; private set; }

    public string Title { get; private set; } = null!;

    public static Conversation Create(
        Guid userId,
        string title = "New conversation")
    {
        if (userId == Guid.Empty)
            throw new ArgumentException(
                "User ID is required.",
                nameof(userId));

        if (string.IsNullOrWhiteSpace(title))
            title = "New conversation";

        return new Conversation(
            Guid.NewGuid(),
            userId,
            title.Trim());
    }

    public void Rename(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException(
                "Conversation title is required.",
                nameof(title));

        Title = title.Trim();
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}