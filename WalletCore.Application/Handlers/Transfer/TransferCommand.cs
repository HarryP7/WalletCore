using MediatR;

namespace WalletCore.Application.Handlers.Transfer;

public record TransferCommand(Guid SourceWalletId, Guid DestinationWalletId, decimal Amount) : IRequest<bool>;
