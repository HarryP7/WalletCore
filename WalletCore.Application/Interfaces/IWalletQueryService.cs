using WalletCore.Application.Dtos;
using WalletCore.Application.Queries.History;

namespace WalletCore.Application.Interfaces;

public interface IWalletQueryService
{
    ValueTask<TransactionDto[]> GetHistoryAsync(HistoryQuery query, CancellationToken ct);
}
