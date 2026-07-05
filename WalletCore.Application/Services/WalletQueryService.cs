using Microsoft.EntityFrameworkCore;
using WalletCore.Application.Dtos;
using WalletCore.Application.Interfaces;
using WalletCore.Application.Queries.History;

namespace WalletCore.Application.Services;

public class WalletQueryService : IWalletQueryService
{
    private readonly IWalletDbContext _context;

    public WalletQueryService(IWalletDbContext context) => _context = context;

    public async ValueTask<TransactionDto[]> GetHistoryAsync(HistoryQuery query, CancellationToken ct)
    {
        // 1. AsNoTracking() - отключаем Change Tracker. EF Core не тратит память на копии объектов.
        // 2. Благодаря покрывающему индексу IX_Transaction_WalletId_CreatedAt_Covering, 
        //    Postgres сделает Index Only Scan (не будет читать саму таблицу с диска, всё возьмет из индекса).
        return await _context.Transactions
            .AsNoTracking()
            .Where(t => t.WalletId == query.WalletId)
            .OrderByDescending(t => t.CreatedAt)
            .Skip(query.Skip)
            .Take(query.Take)
            .Select(t => new TransactionDto(t.Id, t.Amount, t.Type, t.CreatedAt))
            .ToArrayAsync(ct);
    }
}

