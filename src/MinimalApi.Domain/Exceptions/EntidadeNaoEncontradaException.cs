namespace MinimalApi.Domain.Exceptions;

public class EntityNotFoundException : DomainException
{
    public EntityNotFoundException(string entity, Guid id)
        : base($"{entity} with Id '{id}' not found.") { }
}
