namespace TaskFlow.Domain.Exceptions;

/// <summary>
/// Se lanza cuando los datos de entrada no cumplen las reglas de validacion de dominio.
/// Distinta de FluentValidation (que valida DTOs en la capa de aplicacion):
/// esta excepcion representa violaciones de reglas de negocio profundas.
/// </summary>
public class ValidationException : DomainException
{
    public ValidationException(string message) : base(message, 422)
    {
    }
}
