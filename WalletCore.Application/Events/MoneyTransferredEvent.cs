namespace WalletCore.Application.Events;

public record MoneyTransferredEvent(Guid SourceWalletId, Guid DestinationWalletId, decimal Amount, DateTime TransferredAt);