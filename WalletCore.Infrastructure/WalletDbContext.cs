using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using WalletCore.Application.Interfaces;
using WalletCore.Domain.Entities;

namespace WalletCore.Infrastructure;

public class WalletDbContext : DbContext, IWalletDbContext
{
    public WalletDbContext(DbContextOptions<WalletDbContext> options) : base(options) { }

    public DbSet<Wallet> Wallets => Set<Wallet>();
    public DbSet<TransactionHistory> Transactions => Set<TransactionHistory>();
    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

    public DatabaseFacade CurrentDatabase => Database;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(WalletDbContext).Assembly);
    }
}

