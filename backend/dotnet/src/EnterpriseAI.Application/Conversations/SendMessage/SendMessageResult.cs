namespace EnterpriseAI.Application.Conversations.SendMessage;

public sealed record SendMessageResult(
    Guid UserMessageId,
    Guid AssistantMessageId,
    string Content,
    string Model,
    int InputTokens,
    int OutputTokens);