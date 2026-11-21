namespace EnterpriseAI.Infrastructure.AI;

public sealed class AIOptions
{
    public const string SectionName = "AI";
    public string ChatEndpoint { get; set; } = string.Empty;
    public string BaseUrl { get; set; } = string.Empty;

    public string ServiceApiKey { get; set; } = string.Empty;
}