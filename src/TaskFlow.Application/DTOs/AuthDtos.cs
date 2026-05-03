namespace TaskFlow.Application.DTOs;

/// <summary>
/// DTO para registro de usuario.
/// Separamos el DTO de la entidad User para no exponer campos internos
/// como PasswordHash, IsActive, o CreatedAt en la capa de presentacion.
/// Ademas permite que la validacion (FluentValidation) se aplique solo a los datos de entrada.
/// </summary>
public record RegisterDto(
    string Username,
    string Email,
    string Password,
    string ConfirmPassword
);
