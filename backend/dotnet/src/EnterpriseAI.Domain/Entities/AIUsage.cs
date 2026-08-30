using EnterpriseAI.Domain.Common;

namespace EnterpriseAI.Domain.Entities;

public sealed class AIUsage : Entity
{
    private AIUsage()
    {
    }

    private AIUsage(
        Guid id,
        Guid userId,
        Guid? conversationId,
        string provider,
        string model,
        int inputTokens,
        int outputTokens,
        long latencyMs)
        : base(id)
    {
        UserId = userId;
        ConversationId = conversationId;
        Provider = provider;
        Model = model;
        InputTokens = inputTokens;
        OutputTokens = outputTokens;
        LatencyMs = latencyMs;
    }

    public Guid UserId { get; private set; }

    public Guid? ConversationId { get; private set; }

    public string Provider { get; private set; } = null!;

    public string Model { get; private set; } = null!;

    public int InputTokens { get; private set; }

    public int OutputTokens { get; private set; }

    public int TotalTokens => InputTokens + OutputTokens;

    public long LatencyMs { get; private set; }

    public static AIUsage Create(
        Guid userId,
        Guid? conversationId,
        string provider,
        string model,
        int inputTokens,
        int outputTokens,
        long latencyMs)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException(
                "User ID is required.",
                nameof(userId));

        if (string.IsNullOrWhiteSpace(provider))
            throw new ArgumentException(
                "Provider is required.",
                nameof(provider));

        if (string.IsNullOrWhiteSpace(model))
            throw new ArgumentException(
                "Model is required.",
                nameof(model));

        if (inputTokens < 0)
            throw new ArgumentOutOfRangeException(
                nameof(inputTokens));

        if (outputTokens < 0)
            throw new ArgumentOutOfRangeException(
                nameof(outputTokens));

        if (latencyMs < 0)
            throw new ArgumentOutOfRangeException(
                nameof(latencyMs));

        return new AIUsage(
            Guid.NewGuid(),
            userId,
            conversationId,
            provider.Trim(),
            model.Trim(),
            inputTokens,
            outputTokens,
            latencyMs);
    }
}