using EnterpriseAI.Application.Abstractions.AI;
using EnterpriseAI.Infrastructure.AI;
using Microsoft.Extensions.Options;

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
                BaseAddress = new Uri("http://localhost")
            };

        var options = Options.Create(
            new AIOptions
            {
                BaseUrl = "http://localhost",
                ServiceApiKey = "test-service-key"
            });

        var service = new FastApiAIService(httpClient, options);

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