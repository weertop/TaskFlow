namespace TaskFlow.Application.DTOs;

public record LoginDto(
    string Email,
    string Password
);

/// <summary>
/// Respuesta del login exitoso.
/// Incluye el token JWT y datos basicos para que el frontend
/// pueda mostrar info del usuario sin hacer otra peticion.
/// </summary>
public record AuthResponseDto(
    string Token,
    string Username,
    string Email,
    string Role
);
