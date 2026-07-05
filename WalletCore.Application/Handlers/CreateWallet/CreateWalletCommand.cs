using MediatR;

namespace WalletCore.Application.Handlers.CreateWallet;

/// <summary>
/// Команда возвращает ID созданного кошелька
/// </summary>
public record CreateWalletCommand(Guid UserId, decimal InitialBalance) : IRequest<Guid>;
