namespace Products.Domain.Exceptions;

public sealed class NotFoundException(string resource, object key) : DomainException($"{resource} '{key}' was not found.")
{
    public string Resource { get; } = resource;

    public object Key { get; } = key;
}
