using WalletCore.Domain.Exceptions;

namespace WalletCore.Domain.Entities;

/// <summary>
/// Кошелек
/// Rich Domain Model - инкапсулирует бизнес-правила внутри себя
/// </summary>
public class Wallet
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public decimal Balance { get; private set; }

    // Оптимистичная блокировка на случай параллельных некритичных UPDATE
    public uint RowVersion { get; private set; }

    private Wallet() { } // Для EF Core

    public Wallet(Guid userId, decimal initialBalance)
    {
        if (userId == Guid.Empty) throw new DomainException("Невалидный ID пользователя");
        if (initialBalance < 0) throw new DomainException("Начальный баланс не может быть отрицательным");

        Id = Guid.NewGuid();
        UserId = userId;
        Balance = initialBalance;
    }

    /// <summary>
    /// Снять деньги
    /// </summary>
    public void Withdraw(decimal amount)
    {
        if (amount <= 0) throw new DomainException("Сумма списания должна быть больше нуля");
        if (Balance - amount < 0) throw new DomainException("Недостаточно средств на балансе кошелька");

        Balance -= amount;
    }

    /// <summary>
    /// Пополнение кошелька
    /// </summary>
    public void Deposit(decimal amount)
    {
        if (amount <= 0) throw new DomainException("Сумма пополнения должна быть больше нуля");

        Balance += amount;
    }
}
