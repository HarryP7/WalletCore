using MediatR;
using System.Text.Json;
using WalletCore.Application.Events;
using WalletCore.Application.Interfaces;
using WalletCore.Application.Interfaces.Repository;
using WalletCore.Domain.Entities;
using WalletCore.Domain.Enums;
using WalletCore.Domain.Exceptions;

namespace WalletCore.Application.Handlers.Transfer;

public class TransferCommandHandler : IRequestHandler<TransferCommand, bool>
{
    private readonly IWalletDbContext _context;
    private readonly IWalletRepository _walletRepository;

    public TransferCommandHandler(IWalletDbContext context, IWalletRepository walletRepository)
    {
        _context = context;
        _walletRepository = walletRepository;
    }

    public async Task<bool> Handle(TransferCommand request, CancellationToken ct)
    {
        if (request.SourceWalletId == request.DestinationWalletId)
            throw new DomainException("Нельзя перевести деньги самому себе");

        // Открываем явную транзакцию PostgreSQL (Read Committed)
        await using var transaction = await _context.CurrentDatabase.BeginTransactionAsync(ct); //IsolationLevel.ReadCommitted
        try
        {
            // Чтобы избежать Deadlock (взаимной блокировки), ВСЕГДА запрашиваем кошельки в строгом порядке их ID!
            var firstId = request.SourceWalletId.CompareTo(request.DestinationWalletId) < 0
                ? request.SourceWalletId
                : request.DestinationWalletId;

            var secondId = firstId == request.SourceWalletId
                ? request.DestinationWalletId
                : request.SourceWalletId;

            // ЗАЩИТА ОТ RACE CONDITION: Блокируем строки кошельков на уровне БД (SELECT ... FOR UPDATE).
            // Блокируем первый кошелек
            var wallet1 = await _walletRepository.GetByIdForUpdateAsync(firstId, ct);
            // Блокируем второй кошелек
            var wallet2 = await _walletRepository.GetByIdForUpdateAsync(secondId, ct);

            // Восстанавливаем доменные роли после сортировки ID
            var sourceWallet = wallet1.Id == request.SourceWalletId ? wallet1 : wallet2;
            var destWallet = sourceWallet.Id == wallet1.Id ? wallet2 : wallet1;

            // Вызываем бизнес-логику внутри Rich Domain Model
            sourceWallet.Withdraw(request.Amount);
            destWallet.Deposit(request.Amount);

            // Пишем историю операций
            _context.Transactions.Add(new TransactionHistory
            {
                WalletId = sourceWallet.Id,
                Amount = request.Amount,
                Type = TransactionMoneyType.Withdraw,
            });
            _context.Transactions.Add(new TransactionHistory
            {
                WalletId = destWallet.Id,
                Amount = request.Amount,
                Type = TransactionMoneyType.Deposit,
            });

            // ПАТТЕРН TRANSACTIONAL OUTBOX: сериализуем событие и пишем в техническую таблицу в той же транзакции
            var kafkaEvent = new MoneyTransferredEvent(
                request.SourceWalletId,
                request.DestinationWalletId,
                request.Amount,
                TransferredAt: DateTime.UtcNow);

            _context.OutboxMessages.Add(new OutboxMessage
            {
                EventType = nameof(MoneyTransferredEvent),
                Payload = JsonSerializer.Serialize(kafkaEvent)
            });

            // Сохраняем всё одним пакетом
            await _context.SaveChangesAsync(ct);

            // Фиксируем транзакцию физически в Postgres
            await transaction.CommitAsync(ct);
            return true;
        }
        catch (Exception)
        {
            await transaction.RollbackAsync(ct);
            throw;
        }
    }
}
