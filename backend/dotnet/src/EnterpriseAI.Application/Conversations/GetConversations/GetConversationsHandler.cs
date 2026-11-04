using EnterpriseAI.Application.Abstractions.Authentication;
using EnterpriseAI.Application.Abstractions.Persistence;

namespace EnterpriseAI.Application.Conversations.GetConversations;

public sealed class GetConversationsHandler
{
    private readonly IConversationRepository _repository;
    private readonly ICurrentUser _currentUser;

    public GetConversationsHandler(
        IConversationRepository repository,
        ICurrentUser currentUser)
    {
        _repository = repository;
        _currentUser = currentUser;
    }

    public async Task<IReadOnlyList<ConversationListItem>> HandleAsync(
        CancellationToken cancellationToken = default)
    {
        var userId = _currentUser.UserId;

        var conversations =
            await _repository.GetByUserIdAsync(
                userId,
                cancellationToken);

        return conversations
            .Select(x => new ConversationListItem(
                x.Id,
                x.Title,
                x.CreatedAt,
                x.UpdatedAt))
            .ToList();
    }
}