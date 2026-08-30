using EnterpriseAI.Application.Abstractions.Persistence;
using EnterpriseAI.Domain.Entities;

namespace EnterpriseAI.Application.Conversations.CreateConversation;

public sealed class CreateConversationHandler
{
    private readonly IConversationRepository _repository;

    public CreateConversationHandler(
        IConversationRepository repository)
    {
        _repository = repository;
    }

    public async Task<CreateConversationResult> HandleAsync(
        CreateConversationRequest request,
        CancellationToken cancellationToken = default)
    {
        var conversation = Conversation.Create(
            request.UserId,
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