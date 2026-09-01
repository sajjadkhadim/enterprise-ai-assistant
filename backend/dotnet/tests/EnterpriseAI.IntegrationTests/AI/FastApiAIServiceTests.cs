using EnterpriseAI.Application.Abstractions.AI;
using EnterpriseAI.Infrastructure.AI;

namespace EnterpriseAI.IntegrationTests.AI;

public class FastApiAIServiceTests
{
    [Fact]
    public async Task ChatAsync_ShouldReturnAIResponse()
    {
        var handler =
            new FakeHttpMessageHandler();

        using var httpClient =
            new HttpClient(handler)
            {
                BaseAddress =
                    new Uri("http://localhost")
            };

        var service =
            new FastApiAIService(httpClient);

        var request = new AIChatRequest(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Hello AI");

        var result =
            await service.ChatAsync(request);

        Assert.Equal(
            "Hello from the AI service.",
            result.Content);

        // Assert.Equal(
        //     15,
        //     result.InputTokens);

        // Assert.Equal(
        //     30,
        //     result.OutputTokens);
    }
}