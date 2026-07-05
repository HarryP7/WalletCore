namespace WalletCore.Domain.Exceptions;

/// <summary>
/// Исключение доменной логики
/// </summary>
public class DomainException(string message) : Exception(message) {}