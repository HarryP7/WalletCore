using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using WalletCore.Domain.Entities;

namespace WalletCore.Application.Interfaces
{
    public interface IWalletDbContext
    {
        DbSet<Wallet> Wallets {  get; }
        DbSet<TransactionHistory> Transactions {  get; }
        DbSet<OutboxMessage> OutboxMessages {  get; }

        public DatabaseFacade CurrentDatabase { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
