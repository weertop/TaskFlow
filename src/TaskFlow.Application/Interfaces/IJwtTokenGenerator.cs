namespace TaskFlow.Application.Interfaces;

/// <summary>
/// Interfaz para generacion de tokens JWT.
/// Separada en interfaz porque:
/// 1. Permite cambiar el mecanismo de token (JWT -> OAuth) sin tocar servicios
/// 2. Facilita testing (mock del generador)
/// </summary>
public interface IJwtTokenGenerator
{
    string GenerateToken(Guid userId, string username, string email, string role);
}
