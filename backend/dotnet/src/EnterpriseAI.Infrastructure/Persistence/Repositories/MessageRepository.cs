using EnterpriseAI.Application.Abstractions.Persistence;
using EnterpriseAI.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EnterpriseAI.Infrastructure.Persistence.Repositories;

public sealed class MessageRepository
    : IMessageRepository
{
    private readonly AppDbContext _dbContext;

    public MessageRepository(
        AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(
        Message message,
        CancellationToken cancellationToken = default)
    {
        await _dbContext.Messages.AddAsync(
            message,
            cancellationToken);
    }

    public async Task<IReadOnlyList<Message>>
        GetByConversationIdAsync(
            Guid conversationId,
            CancellationToken cancellationToken = default)
    {
        return await _dbContext.Messages
            .Where(x => x.ConversationId == conversationId)
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }
}