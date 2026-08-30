using EnterpriseAI.Domain.Common;
using EnterpriseAI.Domain.Enums;

namespace EnterpriseAI.Domain.Entities;

public sealed class Message : Entity
{
    private Message()
    {
    }

    private Message(
        Guid id,
        Guid conversationId,
        MessageRole role,
        string content)
        : base(id)
    {
        ConversationId = conversationId;
        Role = role;
        Content = content;
    }

    public Guid ConversationId { get; private set; }

    public MessageRole Role { get; private set; }

    public string Content { get; private set; } = null!;

    public int? InputTokens { get; private set; }

    public int? OutputTokens { get; private set; }

    public static Message Create(
        Guid conversationId,
        MessageRole role,
        string content)
    {
        if (conversationId == Guid.Empty)
            throw new ArgumentException(
                "Conversation ID is required.",
                nameof(conversationId));

        if (string.IsNullOrWhiteSpace(content))
            throw new ArgumentException(
                "Message content is required.",
                nameof(content));

        return new Message(
            Guid.NewGuid(),
            conversationId,
            role,
            content.Trim());
    }

    public void SetUsage(
        int inputTokens,
        int outputTokens)
    {
        if (inputTokens < 0)
            throw new ArgumentOutOfRangeException(
                nameof(inputTokens));

        if (outputTokens < 0)
            throw new ArgumentOutOfRangeException(
                nameof(outputTokens));

        InputTokens = inputTokens;
        OutputTokens = outputTokens;
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}