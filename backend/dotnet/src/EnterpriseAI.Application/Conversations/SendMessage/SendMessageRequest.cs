namespace EnterpriseAI.Application.Conversations.SendMessage;

public sealed record SendMessageRequest(
    Guid UserId,
    Guid ConversationId,
    string Content);