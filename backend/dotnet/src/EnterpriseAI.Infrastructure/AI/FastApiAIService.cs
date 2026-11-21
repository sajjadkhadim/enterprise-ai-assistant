using System.Diagnostics;
using System.Net.Http.Json;
using System.Text.Json;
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
            _options.ChatEndpoint,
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
            // throw new InvalidOperationException("AI service returned an invalid response.");
            Console.WriteLine("\n=========================================\n");
            Console.WriteLine(responseBody);
            Console.WriteLine(JsonSerializer.Serialize(result));
            // Console.WriteLine(result?.Response.Model);
            Console.WriteLine("\n=========================================");
        }

        stopwatch.Stop();

        return new AIChatResponse(
            result?.Response?.Message,
            result?.Response?.Model,
            0,
            0,
            stopwatch.ElapsedMilliseconds);
    }

    public async Task<AIChatResponse> ChatNewAsync(
    AIChatRequest request,
    CancellationToken cancellationToken = default)
    {
        var stopwatch = Stopwatch.StartNew();

        var httpRequest = new FastApiChatRequest(request.Message);

        _httpClient.DefaultRequestHeaders.Clear();
        _httpClient.DefaultRequestHeaders.Add(
            "X-Service-Api-Key",
            _options.ServiceApiKey);
        _httpClient.DefaultRequestHeaders.Add(
            "X-User-Id",
            request.UserId.ToString());

        using var response = await _httpClient.PostAsJsonAsync(
            "/api/v1/ai/chat",
            httpRequest,
            cancellationToken);

        var responseBody = await response.Content.ReadAsStringAsync(
            cancellationToken);

        Console.WriteLine(
            $"FastAPI response: {responseBody}");

        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException(
                $"AI service returned {(int)response.StatusCode}: {responseBody}");
        }

        // var result =
        //     System.Text.Json.JsonSerializer.Deserialize<FastApiChatResponse>(
        //         responseBody);

        var result =
            await response.Content.ReadFromJsonAsync<FastApiChatResult>(
                cancellationToken);

        if (result is null)
        {
            // throw new InvalidOperationException("AI service returned an invalid response.");
            Console.WriteLine("\n=========================================\n");
            Console.WriteLine(responseBody);
            Console.WriteLine(JsonSerializer.Serialize(result));
            // Console.WriteLine(result?.Response.Model);
            Console.WriteLine("\n=========================================");
             throw new HttpRequestException(
                $"AI service returned {(int)response.StatusCode}: {responseBody}");
        }

        stopwatch.Stop();

        return new AIChatResponse(
            result?.Message,
            result?.Model,
            0,
            0,
            stopwatch.ElapsedMilliseconds);
    }
}