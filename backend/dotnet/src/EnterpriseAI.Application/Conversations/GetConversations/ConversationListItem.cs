namespace EnterpriseAI.Application.Conversations.GetConversations;

public sealed record ConversationListItem(
    Guid Id,
    string Title,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);