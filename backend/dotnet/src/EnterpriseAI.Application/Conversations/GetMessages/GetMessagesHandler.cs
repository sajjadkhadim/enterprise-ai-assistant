using EnterpriseAI.Application.Abstractions.Persistence;

namespace EnterpriseAI.Application.Conversations.GetMessages;

public sealed class GetMessagesHandler
{
    private readonly IMessageRepository _messageRepository;

    public GetMessagesHandler(
        IMessageRepository messageRepository)
    {
        _messageRepository = messageRepository;
    }

    public async Task<IReadOnlyList<ConversationMessageItem>> HandleAsync(
        Guid conversationId,
        CancellationToken cancellationToken = default)
    {
        var messages =
            await _messageRepository.GetByConversationIdAsync(
                conversationId,
                cancellationToken);

        return messages
            .Select(message => new ConversationMessageItem(
                message.Id,
                message.Role,
                message.Content,
                message.CreatedAt))
            .ToList();
    }
}