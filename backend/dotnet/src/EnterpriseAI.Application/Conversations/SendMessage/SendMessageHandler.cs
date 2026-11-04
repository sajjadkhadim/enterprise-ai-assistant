using EnterpriseAI.Application.Abstractions.AI;
using EnterpriseAI.Application.Abstractions.Authentication;
using EnterpriseAI.Application.Abstractions.Persistence;
using EnterpriseAI.Domain.Entities;
using EnterpriseAI.Domain.Enums;

namespace EnterpriseAI.Application.Conversations.SendMessage;

public sealed class SendMessageHandler
{
    private readonly IConversationRepository _conversationRepository;
    private readonly IMessageRepository _messageRepository;
    private readonly IAIService _aiService;
    private readonly ICurrentUser _currentUser;

    public SendMessageHandler(
        IConversationRepository conversationRepository,
        IMessageRepository messageRepository,
        IAIService aiService,
        ICurrentUser currentUser)
    {
        _conversationRepository = conversationRepository;
        _messageRepository = messageRepository;
        _aiService = aiService;
        _currentUser = currentUser;
    }

    public async Task<SendMessageResult> HandleAsync(
        Guid conversationId,
        SendMessageRequest request,
        CancellationToken cancellationToken = default)
    {
        var userId = _currentUser.UserId;

        var conversation =
            await _conversationRepository.GetByIdAsync(
                conversationId,
                cancellationToken);

        if (conversation is null)
        {
            throw new InvalidOperationException(
                "Conversation was not found.");
        }

        if (conversation.UserId != userId)
        {
            throw new UnauthorizedAccessException(
                "The user does not own this conversation.");
        }

        var userMessage = Message.Create(
            conversation.Id,
            MessageRole.User,
            request.Message);

        await _messageRepository.AddAsync(
            userMessage,
            cancellationToken);

        var aiResponse = await _aiService.ChatNewAsync(
            new AIChatRequest(
                userId,
                conversation.Id,
                request.Message),
            cancellationToken);

        var assistantMessage = Message.Create(
            conversation.Id,
            MessageRole.Assistant,
            aiResponse.Content);

        assistantMessage.SetUsage(
            aiResponse.InputTokens,
            aiResponse.OutputTokens);

        await _messageRepository.AddAsync(
            assistantMessage,
            cancellationToken);

        await _conversationRepository.SaveChangesAsync(
            cancellationToken);

        return new SendMessageResult(
            userMessage.Id,
            assistantMessage.Id,
            assistantMessage.Content,
            aiResponse.Model,
            aiResponse.InputTokens,
            aiResponse.OutputTokens);
    }
}