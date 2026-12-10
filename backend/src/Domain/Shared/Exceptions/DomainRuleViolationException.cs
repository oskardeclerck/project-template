namespace Domain.Shared.Exceptions;

public sealed class DomainRuleViolationException(string message) : Exception(message)
{
}