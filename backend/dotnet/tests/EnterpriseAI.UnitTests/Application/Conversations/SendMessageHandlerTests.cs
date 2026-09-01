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
        var userId = Guid.NewGuid();
        // var conversationId = Guid.NewGuid();

        var conversation = Conversation.Create(
            userId,
            "Test conversation");

        var conversationId = conversation.Id;

        var conversationRepository =
            Substitute.For<IConversationRepository>();

        var messageRepository =
            Substitute.For<IMessageRepository>();

        var aiService =
            new FakeAIService();

        conversationRepository
            .GetByIdAsync(
                conversationId,
                Arg.Any<CancellationToken>())
            .Returns(conversation);

        var handler = new SendMessageHandler(
            conversationRepository,
            messageRepository,
            aiService);

        var result = await handler.HandleAsync(
            new SendMessageRequest(
                userId,
                conversationId,
                "Hello AI"));

        Assert.NotEqual(Guid.Empty, result.UserMessageId);
        Assert.NotEqual(Guid.Empty, result.AssistantMessageId);
        Assert.Equal(
            "This is a test AI response.",
            result.Content);

        Assert.Equal(
            "test-model",
            result.Model);

        await messageRepository
            .Received(2)
            .AddAsync(
                Arg.Any<Message>(),
                Arg.Any<CancellationToken>());

        await conversationRepository
            .Received(1)
            .SaveChangesAsync(
                Arg.Any<CancellationToken>());
    }
}