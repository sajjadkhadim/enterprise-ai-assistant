using EnterpriseAI.Domain.Entities;

namespace EnterpriseAI.Application.Abstractions.Persistence;

public interface IMessageRepository
{
    Task AddAsync(
        Message message,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Message>> GetByConversationIdAsync(
        Guid conversationId,
        CancellationToken cancellationToken = default);
}