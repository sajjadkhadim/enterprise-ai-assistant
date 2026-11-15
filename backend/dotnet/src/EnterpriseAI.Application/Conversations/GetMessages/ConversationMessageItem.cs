using EnterpriseAI.Domain.Enums;

namespace EnterpriseAI.Application.Conversations.GetMessages;

public sealed record ConversationMessageItem(
    Guid Id,
    MessageRole Role,
    string Content,
    DateTimeOffset CreatedAt);


public sealed record ConversationMessageItemRecord(
    Guid Id,
    string Role,
    string Content,
    DateTimeOffset CreatedAt);    