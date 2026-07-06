using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WalletCore.Domain.Entities;

namespace WalletCore.Infrastructure.Configurations
{
    public class TransactionHistoryConfig : IEntityTypeConfiguration<TransactionHistory>
    {
        public void Configure(EntityTypeBuilder<TransactionHistory> builder)
        {
            builder.HasKey(t => t.Id);

            // B-Tree индекс по WalletId и CreatedAt, включающий Amount и Type прямо в тело индекса
            builder.HasIndex(t => new { t.WalletId, t.CreatedAt })
                // Индексы для сверхбыстрого чтения истории (Покрывающий индекс)
                .IncludeProperties(t => new { t.Amount, t.Type })
                .HasDatabaseName("IX_Transaction_WalletId_CreatedAt_Covering");
        }
    }
}
