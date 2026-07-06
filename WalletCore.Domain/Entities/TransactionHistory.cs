using WalletCore.Domain.Enums;

namespace WalletCore.Domain.Entities;

public class TransactionHistory
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid WalletId { get; init; }
    public decimal Amount { get; init; }

    /// <summary>
    /// Тип операции
    /// </summary>
    public TransactionMoneyType Type { get; init; }
    public DateTimeOffset CreatedAt { get; init; } = DateTime.UtcNow;
}
