using Confluent.Kafka;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using WalletCore.Application.Interfaces;

namespace WalletCore.Infrastructure.Messaging.Workers;

public class OutboxPublisherWorker : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly IProducer<string, string> _kafkaProducer;

    public OutboxPublisherWorker(IServiceProvider serviceProvider, IProducer<string, string> kafkaProducer)
    {
        _serviceProvider = serviceProvider;
        _kafkaProducer = kafkaProducer;
    }

    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            using var scope = _serviceProvider.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<IWalletDbContext>();

            // Выбираем пачку неотправленных сообщений
            var messages = await dbContext.OutboxMessages
                .Where(m => m.ProcessedAt == null)
                .OrderBy(m => m.CreatedAt)
                .Take(50)
                .ToArrayAsync(ct);

            if (messages.Length == 0)
            {
                await Task.Delay(5000, ct); // Отдыхаем 5 сек, если лог пуст
                continue;
            }

            foreach (var message in messages)
            {
                try
                {
                    var kafkaMessage = new Message<string, string>
                    {
                        Key = message.Id.ToString(), // Сохраняем порядок
                        Value = message.Payload
                    };

                    // Пушим в Кафку асинхронно
                    await _kafkaProducer.ProduceAsync("wallet-transactions", kafkaMessage, ct);

                    message.ProcessedAt = DateTime.UtcNow;
                }
                catch (Exception)
                {
                    // Если Кафка лежит, прерываем цикл. При следующей итерации воркер попробует снова.
                    break;
                }
            }

            // Фиксируем отправку в БД
            await dbContext.SaveChangesAsync(ct);
        }
    }
}
