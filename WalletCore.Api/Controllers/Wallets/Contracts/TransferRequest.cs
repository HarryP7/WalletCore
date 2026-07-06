namespace WalletCore.Api.Controllers.Wallets.Contracts;

public record TransferRequest(Guid SourceWalletId, Guid DestinationWalletId, decimal Amount);