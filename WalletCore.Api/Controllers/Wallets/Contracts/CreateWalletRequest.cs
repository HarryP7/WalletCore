namespace WalletCore.Api.Controllers.Wallets.Contracts;

/// <summary>
/// Контракт входящего запроса
/// </summary>
public record CreateWalletRequest(Guid UserId, decimal InitialBalance);
