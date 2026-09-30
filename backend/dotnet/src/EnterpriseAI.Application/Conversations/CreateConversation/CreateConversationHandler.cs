using EnterpriseAI.Application.Abstractions.Authentication;
using EnterpriseAI.Application.Abstractions.Persistence;
using EnterpriseAI.Domain.Entities;

namespace EnterpriseAI.Application.Conversations.CreateConversation;

public sealed class CreateConversationHandler
{
    private readonly IConversationRepository _repository;
    private readonly ICurrentUser _currentUser;

    public CreateConversationHandler(
        IConversationRepository repository,
        ICurrentUser currentUser)
    {
        _repository = repository;
        _currentUser = currentUser;
    }

    public async Task<CreateConversationResult> HandleAsync(
        CreateConversationRequest request,
        CancellationToken cancellationToken = default)
    {
        var userId = _currentUser.UserId;

        var conversation = Conversation.Create(
            userId,
            request.Title ?? "New conversation");

        await _repository.AddAsync(
            conversation,
            cancellationToken);

        await _repository.SaveChangesAsync(
            cancellationToken);

        return new CreateConversationResult(
            conversation.Id,
            conversation.UserId,
            conversation.Title,
            conversation.CreatedAt);
    }
}