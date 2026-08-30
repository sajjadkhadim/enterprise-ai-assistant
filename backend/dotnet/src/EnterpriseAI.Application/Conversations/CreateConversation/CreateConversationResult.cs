namespace EnterpriseAI.Application.Conversations.CreateConversation;

public sealed record CreateConversationResult(
    Guid Id,
    Guid UserId,
    string Title,
    DateTimeOffset CreatedAt);