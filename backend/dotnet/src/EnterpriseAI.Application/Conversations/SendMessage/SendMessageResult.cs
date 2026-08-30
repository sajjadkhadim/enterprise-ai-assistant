namespace EnterpriseAI.Application.Conversations.SendMessage;

public sealed record SendMessageResult(
    Guid UserMessageId,
    Guid AssistantMessageId,
    string Content,
    int InputTokens,
    int OutputTokens);