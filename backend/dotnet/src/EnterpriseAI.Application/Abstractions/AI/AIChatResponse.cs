namespace EnterpriseAI.Application.Abstractions.AI;

public sealed record AIChatResponse(
    string Content,
    string Model,
    int InputTokens,
    int OutputTokens,
    long LatencyMs);
