using System.Diagnostics;
using System.Net.Http.Json;
using EnterpriseAI.Application.Abstractions.AI;

namespace EnterpriseAI.Infrastructure.AI;

using System.Diagnostics;
using System.Net.Http.Json;

public sealed class FastApiAIService : IAIService
{
    private readonly HttpClient _httpClient;

    public FastApiAIService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<AIChatResponse> ChatAsync(
        AIChatRequest request,
        CancellationToken cancellationToken = default)
    {
        var stopwatch = Stopwatch.StartNew();

        var httpRequest = new FastApiChatRequest(
            request.Message);

        using var response = await _httpClient.PostAsJsonAsync(
            "/api/v1/ai/chat",
            httpRequest,
            cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync(
                cancellationToken);
                
            Console.Write(body);
            throw new HttpRequestException(
                $"AI service returned {(int)response.StatusCode}: {body}");
        }

        var result =
            await response.Content.ReadFromJsonAsync<FastApiChatResponse>(
                cancellationToken);

        if (result?.Response is null)
        {
            throw new InvalidOperationException(
                "AI service returned an invalid response.");
        }

        stopwatch.Stop();

        return new AIChatResponse(
            result.Response.Message,
            result.Response.Model,
            0,
            0,
            stopwatch.ElapsedMilliseconds);
    }
}