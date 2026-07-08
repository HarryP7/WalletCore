using Confluent.Kafka;
using Microsoft.EntityFrameworkCore;
using WalletCore.Application.Handlers.Transfer;
using WalletCore.Application.Interfaces;
using WalletCore.Application.Interfaces.Repository;
using WalletCore.Application.Services;
using WalletCore.Domain.Repositories;
using WalletCore.Infrastructure;
using WalletCore.Infrastructure.Messaging.Workers;

namespace WalletCore.Api;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.

        // 1. Добавляем базовые сервисы API
        builder.Services.AddControllers();
        // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        // 2. Настройка подключения к PostgreSQL (Infrastructure)
        builder.Services.AddDbContext<WalletDbContext>(options =>
            options.UseNpgsql(builder.Configuration.GetConnectionString("Database")));

        builder.Services.AddScoped<IWalletDbContext, WalletDbContext>();

        // 3. Регистрация Медиатора (Application)
        builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(TransferCommand).Assembly));

        // 4. Регистрация Query-сервисов и репозиториев (Инверсия зависимостей DIP)
        builder.Services.AddScoped<IWalletRepository, WalletRepository>();
        builder.Services.AddScoped<IWalletQueryService, WalletQueryService>();

        // 5. Настройка инфраструктуры Apache Kafka продюсера как Singleton
        builder.Services.AddSingleton(sp => GetProducer(builder));

        // 6. Запуск воркера: Регистрируем наш Outbox воркер как фоновую службу приложения
        builder.Services.AddHostedService<OutboxPublisherWorker>();

        // 7. Настройка безопасности Background Service
        builder.Services.Configure<HostOptions>(options =>
        {
            // Если воркер выбросит необработанное исключение, хост НЕ упадет (Ignore), 
            // а продолжит логировать ошибку и обслуживать HTTP-запросы
            options.BackgroundServiceExceptionBehavior = BackgroundServiceExceptionBehavior.Ignore;
        });

        // Строгая проверка зависимостей
        builder.Host.UseDefaultServiceProvider((context, options) => {
            options.ValidateScopes = true; // Выдаст ошибку, если Scoped попадет в Singleton
            options.ValidateOnBuild = true; // Проверит граф зависимостей при старте приложения
        });

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        // Настройка Swagger для Dev-окружения
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();

        app.UseAuthorization();
        app.MapControllers();

        // Автоматический прогон миграций при старте
        // (Только для dev! На Prod выносим в CI/CD)
        if (app.Environment.IsDevelopment())
        {
            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<WalletDbContext>();
                await db.Database.MigrateAsync();
            }
        }

        app.Run();
    }

    public static IProducer<string, string> GetProducer(WebApplicationBuilder builder)
    {
        var config = new ProducerConfig
        {
            BootstrapServers = builder.Configuration["Kafka:BootstrapServers"] ?? "localhost:9092",
            // НАДЕЖНОСТЬ: Ждем подтверждения от лидера и всех синхронных реплик (ISR)
            Acks = Acks.All,
            // ИДЕМПОТЕНТНОСТЬ: Защита от дубликатов со стороны продюсера при сетевых сбоях и ретраях
            EnableIdempotence = true,
            MessageSendMaxRetries = 5,

            // ПРОИЗВОДИТЕЛЬНОСТЬ (Пакетирование): Ждем до 20 мс или пока не наберется 64 Кб данных
            LingerMs = 20, // default: 5
            BatchSize = 64 * 1024,

            // СЖАТИЕ: Снижает нагрузку на сеть и диск брокера
            CompressionType = CompressionType.Snappy
        };

        var producer = new ProducerBuilder<string, string>(config).Build();

        return producer;
    }
}