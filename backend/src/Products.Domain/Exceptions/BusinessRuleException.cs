namespace Products.Domain.Exceptions;

public sealed class BusinessRuleException(string message) : DomainException(message);
