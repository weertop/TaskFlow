using TaskFlow.Application.DTOs;

namespace TaskFlow.Application.Interfaces;

/// <summary>
/// Interfaz para el servicio de autenticacion.
/// Definir interfaces para cada servicio es clave para:
/// 1. Inyeccion de dependencias (DI container resuelve la implementacion)
/// 2. Testabilidad (se puede mockear en pruebas unitarias)
/// 3. Principio de inversion de dependencias (D de SOLID)
/// </summary>
public interface IAuthService
{
    /// <summary>Registra un nuevo usuario y devuelve token.</summary>
    Task<AuthResponseDto> RegisterAsync(RegisterDto dto);

    /// <summary>Autentica un usuario existente y devuelve token.</summary>
    Task<AuthResponseDto> LoginAsync(LoginDto dto);
}
