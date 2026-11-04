using EnterpriseAI.Domain.Enums;

namespace EnterpriseAI.Application.Conversations.GetMessages;

public sealed record ConversationMessageItem(
    Guid Id,
    MessageRole Role,
    string Content,
    DateTimeOffset CreatedAt);