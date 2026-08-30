namespace EnterpriseAI.Application.Abstractions.AI;

public sealed record AIChatResponse(
    string Content,
    int InputTokens,
    int OutputTokens,
    long LatencyMs);
