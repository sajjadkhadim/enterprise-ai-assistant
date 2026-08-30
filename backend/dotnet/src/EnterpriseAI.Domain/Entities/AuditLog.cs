using EnterpriseAI.Domain.Common;

namespace EnterpriseAI.Domain.Entities;

public sealed class AuditLog : Entity
{
    private AuditLog()
    {
    }

    private AuditLog(
        Guid id,
        Guid? userId,
        string action,
        string entityType,
        Guid? entityId,
        string? metadata)
        : base(id)
    {
        UserId = userId;
        Action = action;
        EntityType = entityType;
        EntityId = entityId;
        Metadata = metadata;
    }

    public Guid? UserId { get; private set; }

    public string Action { get; private set; } = null!;

    public string EntityType { get; private set; } = null!;

    public Guid? EntityId { get; private set; }

    public string? Metadata { get; private set; }

    public static AuditLog Create(
        Guid? userId,
        string action,
        string entityType,
        Guid? entityId = null,
        string? metadata = null)
    {
        if (string.IsNullOrWhiteSpace(action))
            throw new ArgumentException(
                "Action is required.",
                nameof(action));

        if (string.IsNullOrWhiteSpace(entityType))
            throw new ArgumentException(
                "Entity type is required.",
                nameof(entityType));

        return new AuditLog(
            Guid.NewGuid(),
            userId,
            action.Trim(),
            entityType.Trim(),
            entityId,
            metadata);
    }
}