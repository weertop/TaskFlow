namespace TaskFlow.Domain.Exceptions;

/// <summary>
/// Excepcion base del dominio. Todas las excepciones de negocio deben heredar de aqui.
/// Esto permite que el ExceptionMiddleware capture solo excepciones de dominio
/// y las transforme en respuestas HTTP semanticas, mientras que las excepciones
/// no controladas se tratan como 500 Internal Server Error.
/// </summary>
public abstract class DomainException : Exception
{
    /// <summary>Codigo HTTP que debe devolver la API para esta excepcion.</summary>
    public int StatusCode { get; }

    protected DomainException(string message, int statusCode = 400) : base(message)
    {
        StatusCode = statusCode;
    }
}
