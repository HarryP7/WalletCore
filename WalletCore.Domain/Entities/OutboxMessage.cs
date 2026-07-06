using WalletCore.Domain.Enums;

namespace WalletCore.Domain.Entities;

/// <summary>
/// Сообщение для паттерна Transactional Outbox
/// </summary>
public class OutboxMessage
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public OutboxEventType? EventType { get; init; } = null!;
    public string Payload { get; init; } = null!;
    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
    public DateTime? ProcessedAt { get; set; }
}
