namespace WebApplication.Exceptions;

public sealed class EntityNotFoundException(string entityName, object entityKey)
    : Exception($"{entityName} with key '{entityKey}' was not found.")
{
    public string EntityName { get; } = entityName;

    public object EntityKey { get; } = entityKey;
}
