namespace EnterpriseAI.Application.Abstractions.AI;

public sealed record AIChatRequest(
    Guid UserId,
    Guid ConversationId,
    string Message);