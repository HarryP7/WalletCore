using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WalletCore.Domain.Entities;

namespace WalletCore.Infrastructure.Configurations;

public class WalletConfig : IEntityTypeConfiguration<Wallet>
{
    public void Configure(EntityTypeBuilder<Wallet> builder)
    {
        builder.HasKey(w => w.Id);

        builder.Property(w => w.Balance)
            .HasColumnType("numeric(18,2)");

        // Настройка RowVersion для оптимистичной блокировки в Postgres
        builder.Property(w => w.RowVersion)
            .IsRowVersion()
            .HasColumnName("xmin"); // xmin - встроенная колонка MVCC в PostgreSQL
    }
}
