using EnterpriseAI.Domain.Common;

namespace EnterpriseAI.Domain.Entities;

public sealed class DocumentChunk : Entity
{
    private DocumentChunk()
    {
    }

    private DocumentChunk(
        Guid id,
        Guid documentId,
        string content,
        int chunkIndex,
        int tokenCount)
        : base(id)
    {
        DocumentId = documentId;
        Content = content;
        ChunkIndex = chunkIndex;
        TokenCount = tokenCount;
    }

    public Guid DocumentId { get; private set; }

    public string Content { get; private set; } = null!;

    public int ChunkIndex { get; private set; }

    public int TokenCount { get; private set; }

    public static DocumentChunk Create(
        Guid documentId,
        string content,
        int chunkIndex,
        int tokenCount)
    {
        if (documentId == Guid.Empty)
            throw new ArgumentException(
                "Document ID is required.",
                nameof(documentId));

        if (string.IsNullOrWhiteSpace(content))
            throw new ArgumentException(
                "Chunk content is required.",
                nameof(content));

        if (chunkIndex < 0)
            throw new ArgumentOutOfRangeException(
                nameof(chunkIndex));

        if (tokenCount < 0)
            throw new ArgumentOutOfRangeException(
                nameof(tokenCount));

        return new DocumentChunk(
            Guid.NewGuid(),
            documentId,
            content.Trim(),
            chunkIndex,
            tokenCount);
    }
}