using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrderProcessing.Infrastructure.Persistence.Outbox;

namespace OrderProcessing.Infrastructure.Persistence.Configurations;

public class OutboxMessageConfiguration : IEntityTypeConfiguration<OutboxMessage>
{
    public void Configure(EntityTypeBuilder<OutboxMessage> builder)
    {
        builder.ToTable("OutboxMessages");

        builder.HasKey(m => m.Id);

        builder.Property(m => m.Id)
            .ValueGeneratedNever();

        builder.Property(m => m.Type)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(m => m.Payload)
            .IsRequired();

        builder.Property(m => m.OccurredAtUtc)
            .IsRequired();

        builder.Property(m => m.LastError)
            .HasMaxLength(2000);

        builder.HasIndex(m => m.OccurredAtUtc)
            .HasFilter("[ProcessedAtUtc] IS NULL");
    }
}