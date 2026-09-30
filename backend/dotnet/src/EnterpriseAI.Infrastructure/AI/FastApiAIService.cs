using System.Diagnostics;
using System.Net.Http.Json;
using EnterpriseAI.Application.Abstractions.AI;
using Microsoft.Extensions.Options;

namespace EnterpriseAI.Infrastructure.AI;

public sealed class FastApiAIService : IAIService
{
    private readonly HttpClient _httpClient;
    private readonly AIOptions _options;

    public FastApiAIService(HttpClient httpClient, IOptions<AIOptions> options)
    {
        _httpClient = httpClient;
        _options = options.Value;
    }

    public async Task<AIChatResponse> ChatAsync(
        AIChatRequest request,
        CancellationToken cancellationToken = default)
    {
        var stopwatch = Stopwatch.StartNew();

        var httpRequest = new FastApiChatRequest(request.Message);

        _httpClient.DefaultRequestHeaders.Clear();
        _httpClient.DefaultRequestHeaders.Add("X-Service-Api-Key", _options.ServiceApiKey);
        _httpClient.DefaultRequestHeaders.Add("X-User-Id", request.UserId.ToString());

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

        var responseBody = await response.Content.ReadAsStringAsync(
               cancellationToken);

        Console.WriteLine(
            $"FastAPI response: {responseBody}");
            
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