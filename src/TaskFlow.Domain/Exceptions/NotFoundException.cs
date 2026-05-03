namespace TaskFlow.Domain.Exceptions;

/// <summary>
/// Se lanza cuando una entidad no se encuentra en la BD.
/// El ExceptionMiddleware la captura y retorna 404 Not Found.
/// Incluye el ID buscado para facilitar el debugging.
/// </summary>
public class NotFoundException : DomainException
{
    public NotFoundException(string entityName, object key)
        : base($"La entidad '{entityName}' con identificador '{key}' no fue encontrada.", 404)
    {
    }
}
