using EnterpriseAI.Application.Abstractions.AI;
using EnterpriseAI.Application.Abstractions.Authentication;
using EnterpriseAI.Application.Abstractions.Persistence;
using EnterpriseAI.Application.Conversations.SendMessage;
using EnterpriseAI.Domain.Entities;
using NSubstitute;

namespace EnterpriseAI.UnitTests.Application.Conversations;

public class SendMessageHandlerTests
{
    [Fact]
    public async Task HandleAsync_ShouldCreateUserAndAssistantMessages()
    {
        // Arrange
        var userId = Guid.NewGuid();

        var conversation = Conversation.Create(
            userId,
            "Test conversation");

        var conversationId = conversation.Id;

        var conversationRepository = Substitute.For<IConversationRepository>();

        var messageRepository = Substitute.For<IMessageRepository>();

        var currentUser = Substitute.For<ICurrentUser>();

        var aiService = new FakeAIService();

        currentUser
            .UserId
            .Returns(userId);

        conversationRepository
            .GetByIdAsync(
                conversationId,
                Arg.Any<CancellationToken>())
            .Returns(conversation);

        var handler = new SendMessageHandler(
            conversationRepository,
            messageRepository,
            aiService,
            currentUser);

        var request =
            new SendMessageRequest(
                "Hello AI");

        // Act
        var result =
            await handler.HandleAsync(
                conversationId,
                request);

        // Assert
        Assert.NotEqual(
            Guid.Empty,
            result.UserMessageId);

        Assert.NotEqual(
            Guid.Empty,
            result.AssistantMessageId);

        Assert.Equal(
            "This is a test AI response.",
            result.Content);

        Assert.Equal(
            "test-model",
            result.Model);

        // Assert.Equal(
        //     2,
        //     await messageRepository
        //         .ReceivedCalls()
        //         .CountAsync());

        await messageRepository
            .Received(2)
            .AddAsync(
                Arg.Any<Message>(),
                Arg.Any<CancellationToken>());

        await conversationRepository
            .Received(1)
            .SaveChangesAsync(
                Arg.Any<CancellationToken>());

        await conversationRepository
            .Received(1)
            .GetByIdAsync(
                conversationId,
                Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_ShouldThrow_WhenConversationDoesNotExist()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var conversationId = Guid.NewGuid();

        var conversationRepository =
            Substitute.For<IConversationRepository>();

        var messageRepository =
            Substitute.For<IMessageRepository>();

        var currentUser =
            Substitute.For<ICurrentUser>();

        var aiService =
            new FakeAIService();

        currentUser
            .UserId
            .Returns(userId);

        conversationRepository
            .GetByIdAsync(
                conversationId,
                Arg.Any<CancellationToken>())
            .Returns((Conversation?)null);

        var handler = new SendMessageHandler(
            conversationRepository,
            messageRepository,
            aiService,
            currentUser);

        var request =
            new SendMessageRequest(
                "Hello AI");

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => handler.HandleAsync(
                conversationId,
                request));
    }

    [Fact]
    public async Task HandleAsync_ShouldThrow_WhenUserDoesNotOwnConversation()
    {
        // Arrange
        var authenticatedUserId = Guid.NewGuid();

        var conversationOwnerId = Guid.NewGuid();

        var conversation = Conversation.Create(
            conversationOwnerId,
            "Another user's conversation");

        var conversationId = conversation.Id;

        var conversationRepository =
            Substitute.For<IConversationRepository>();

        var messageRepository =
            Substitute.For<IMessageRepository>();

        var currentUser =
            Substitute.For<ICurrentUser>();

        var aiService =
            new FakeAIService();

        currentUser
            .UserId
            .Returns(authenticatedUserId);

        conversationRepository
            .GetByIdAsync(
                conversationId,
                Arg.Any<CancellationToken>())
            .Returns(conversation);

        var handler = new SendMessageHandler(
            conversationRepository,
            messageRepository,
            aiService,
            currentUser);

        var request =
            new SendMessageRequest(
                "Hello AI");

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => handler.HandleAsync(
                conversationId,
                request));

        await messageRepository
            .DidNotReceive()
            .AddAsync(
                Arg.Any<Message>(),
                Arg.Any<CancellationToken>());

        await conversationRepository
            .DidNotReceive()
            .SaveChangesAsync(
                Arg.Any<CancellationToken>());
    }

    private sealed class FakeAIService : IAIService
    {
        public Task<AIChatResponse> ChatAsync(
            AIChatRequest request,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult(
                new AIChatResponse(
                    "This is a test AI response.",
                    "test-model",
                    10,
                    5,
                    100));
        }

        public Task<AIChatResponse> ChatNewAsync(
            AIChatRequest request,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult(
                new AIChatResponse(
                    "This is a test AI response.",
                    "test-model",
                    10,
                    5,
                    100));
        }
    }
}
