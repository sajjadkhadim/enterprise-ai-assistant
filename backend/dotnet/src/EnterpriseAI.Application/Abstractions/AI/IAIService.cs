namespace EnterpriseAI.Application.Abstractions.AI;

public interface IAIService
{
    Task<AIChatResponse> ChatAsync(
        AIChatRequest request,
        CancellationToken cancellationToken = default);
}