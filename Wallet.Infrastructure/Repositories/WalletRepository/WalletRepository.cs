using EntityFrameworkCore.Locking;
using Microsoft.EntityFrameworkCore;
using WalletCore.Application.Interfaces;
using WalletCore.Application.Interfaces.Repository;
using WalletCore.Domain.Entities;
using WalletCore.Domain.Exceptions;

namespace WalletCore.Domain.Repositories;

public class WalletRepository(IWalletDbContext context) : IWalletRepository
{
    /// <summary>
    /// Получаем кошелек по id блокируя строку
    /// </summary>
    public async Task<Wallet> GetByIdForUpdateAsync(Guid id, CancellationToken ct)
    {
        return await context.Wallets.ForUpdate().FirstOrDefaultAsync(w => w.Id == id, ct)
            ?? throw new DomainException("Кошелек не найден");
    }

    public async Task AddAsync(Wallet wallet, CancellationToken ct)
    {
        await context.Wallets.AddAsync(wallet, ct);
    }
}
