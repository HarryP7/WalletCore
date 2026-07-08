using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WalletCore.Domain.Entities;

namespace WalletCore.Infrastructure.Configurations;

public class OutboxMessageConfiguration : IEntityTypeConfiguration<OutboxMessage>
{
    public void Configure(EntityTypeBuilder<OutboxMessage> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.EventType)
            .HasMaxLength(256)
            .IsRequired();

        builder.Property(x => x.Payload)
            .HasColumnType("text")
            .IsRequired();

        // Индекс для ускорения выборки воркером
        builder.HasIndex(x => new { x.ProcessedAt, x.CreatedAt })
            .HasDatabaseName("IX_Outbox_UnprocessedMessages");
    }
}
