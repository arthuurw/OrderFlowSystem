namespace Domain.Common;

public sealed class ValidationException (string message) : DomainException (message)
{
}