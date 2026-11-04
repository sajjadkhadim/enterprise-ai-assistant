using EnterpriseAI.Application.Abstractions.AI;

namespace EnterpriseAI.UnitTests.Application;

public sealed class FakeAIService : IAIService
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
                20,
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
                20,
                100));
    }
}