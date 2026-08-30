using EnterpriseAI.Domain.Common;
using EnterpriseAI.Domain.Enums;

namespace EnterpriseAI.Domain.Entities;

public sealed class Document : Entity
{
    private Document()
    {
    }

    private Document(
        Guid id,
        Guid createdBy,
        string fileName,
        string contentType,
        long size)
        : base(id)
    {
        CreatedBy = createdBy;
        FileName = fileName;
        ContentType = contentType;
        Size = size;
        Status = DocumentStatus.Pending;
    }

    public Guid CreatedBy { get; private set; }

    public string FileName { get; private set; } = null!;

    public string ContentType { get; private set; } = null!;

    public long Size { get; private set; }

    public DocumentStatus Status { get; private set; }

    public static Document Create(
        Guid createdBy,
        string fileName,
        string contentType,
        long size)
    {
        if (createdBy == Guid.Empty)
            throw new ArgumentException(
                "Creator ID is required.",
                nameof(createdBy));

        if (string.IsNullOrWhiteSpace(fileName))
            throw new ArgumentException(
                "File name is required.",
                nameof(fileName));

        if (string.IsNullOrWhiteSpace(contentType))
            throw new ArgumentException(
                "Content type is required.",
                nameof(contentType));

        if (size <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(size));

        return new Document(
            Guid.NewGuid(),
            createdBy,
            fileName.Trim(),
            contentType.Trim(),
            size);
    }

    public void StartProcessing()
    {
        if (Status != DocumentStatus.Pending)
            throw new InvalidOperationException(
                "Only pending documents can start processing.");

        Status = DocumentStatus.Processing;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void MarkReady()
    {
        if (Status != DocumentStatus.Processing)
            throw new InvalidOperationException(
                "Only processing documents can be marked ready.");

        Status = DocumentStatus.Ready;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void MarkFailed()
    {
        if (Status != DocumentStatus.Processing)
            throw new InvalidOperationException(
                "Only processing documents can fail.");

        Status = DocumentStatus.Failed;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void Archive()
    {
        if (Status != DocumentStatus.Ready)
            throw new InvalidOperationException(
                "Only ready documents can be archived.");

        Status = DocumentStatus.Archived;
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}