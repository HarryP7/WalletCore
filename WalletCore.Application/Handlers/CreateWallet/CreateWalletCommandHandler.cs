using MediatR;
using WalletCore.Application.Interfaces;
using WalletCore.Application.Interfaces.Repository;
using WalletCore.Domain.Entities;

namespace WalletCore.Application.Handlers.CreateWallet;

public class CreateWalletCommandHandler : IRequestHandler<CreateWalletCommand, Guid>
{
    private readonly IWalletRepository _repository;
    private readonly IWalletDbContext _context;

    public CreateWalletCommandHandler(IWalletRepository repository, IWalletDbContext context)
    {
        _repository = repository;
        _context = context;
    }

    public async Task<Guid> Handle(CreateWalletCommand request, CancellationToken ct)
    {
        // Создаем сущность через конструктор Rich Domain Model. 
        // Внутри конструктора автоматически сработает бизнес-валидация на отрицательный баланс.
        var wallet = new Wallet(request.UserId, request.InitialBalance);

        await _repository.AddAsync(wallet, ct);

        await _context.SaveChangesAsync(ct);

        return wallet.Id;
    }
}

