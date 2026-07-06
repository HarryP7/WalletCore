namespace WalletCore.Infrastructure.Options;

public record KafkaConfigurationOptions(
    string BootstrapServers,
    string UserName,
    string Password,
    string ConsumerGroupId,
    string AutoOffsetReset,
    int FailureRetryTimeoutInSeconds);
