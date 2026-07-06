namespace WalletCore.Domain.Enums;

/// <summary>
/// Тип денежной операции
/// </summary>
public enum TransactionMoneyType
{
    /// <summary>
    /// Снятие денег
    /// </summary>
    Withdraw,

    /// <summary>
    /// Пополнение кошелька
    /// </summary>
    Deposit,
}
