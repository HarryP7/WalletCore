using WalletCore.Domain.Enums;

namespace WalletCore.Application.Dtos;

public record TransactionDto(Guid Id, decimal Amount, TransactionMoneyType Type, DateTimeOffset CreatedAt);