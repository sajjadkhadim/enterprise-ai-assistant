using EnterpriseAI.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EnterpriseAI.Infrastructure.Persistence.Configurations;

public sealed class AIUsageConfiguration
    : IEntityTypeConfiguration<AIUsage>
{
    public void Configure(
        EntityTypeBuilder<AIUsage> builder)
    {
        builder.ToTable("ai_usage");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Provider)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.Model)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(x => x.InputTokens)
            .IsRequired();

        builder.Property(x => x.OutputTokens)
            .IsRequired();

        builder.Property(x => x.LatencyMs)
            .IsRequired();

        builder.HasIndex(x => x.UserId);

        builder.HasIndex(x => x.ConversationId);
    }
}