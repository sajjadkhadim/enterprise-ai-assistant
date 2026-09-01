namespace EnterpriseAI.Infrastructure.AI;

// internal sealed record FastApiChatResponse(
//     string Content,
//     int InputTokens,
//     int OutputTokens,
//     long LatencyMs);


internal sealed record FastApiChatResponse(
    FastApiChatResult Response);

internal sealed record FastApiChatResult(
    string Message,
    string Model);    