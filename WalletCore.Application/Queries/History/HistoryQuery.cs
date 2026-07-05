namespace WalletCore.Application.Queries.History;

public readonly struct HistoryQuery
{
    public Guid WalletId { get; init; }
    public int Skip { get; init; }
    public int Take { get; init; }
}