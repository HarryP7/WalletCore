using WalletCore.Domain.Entities;

namespace WalletCore.Application.Interfaces.Repository;

public interface IWalletRepository
{
    Task<Wallet> GetByIdForUpdateAsync(Guid id, CancellationToken ct);

    Task AddAsync(Wallet wallet, CancellationToken ct);
}
