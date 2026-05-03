using FluentValidation;
using TaskFlow.Application.DTOs;

namespace TaskFlow.Application.Validators;

/// <summary>
/// Validador para el registro de usuarios usando FluentValidation.
/// Ventajas sobre DataAnnotations:
/// 1. Reglas complejas (ej: comparar dos campos)
/// 2. Validaciones condicionales
/// 3. Mensajes de error personalizados y localizables
/// 4. Testeable de forma aislada
/// 5. No contamina las entidades/DTOs con atributos
/// </summary>
public class RegisterDtoValidator : AbstractValidator<RegisterDto>
{
    public RegisterDtoValidator()
    {
        RuleFor(x => x.Username)
            .NotEmpty().WithMessage("El nombre de usuario es obligatorio")
            .MinimumLength(3).WithMessage("El nombre de usuario debe tener al menos 3 caracteres")
            .MaximumLength(50).WithMessage("El nombre de usuario no puede exceder 50 caracteres");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("El email es obligatorio")
            .EmailAddress().WithMessage("El formato del email no es valido");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("La contrasena es obligatoria")
            .MinimumLength(8).WithMessage("La contrasena debe tener al menos 8 caracteres")
            // Requiere al menos una mayuscula, una minuscula, un numero y un caracter especial
            .Matches("[A-Z]").WithMessage("La contrasena debe contener al menos una mayuscula")
            .Matches("[a-z]").WithMessage("La contrasena debe contener al menos una minuscula")
            .Matches("[0-9]").WithMessage("La contrasena debe contener al menos un numero")
            .Matches("[^a-zA-Z0-9]").WithMessage("La contrasena debe contener al menos un caracter especial");

        RuleFor(x => x.ConfirmPassword)
            .Equal(x => x.Password).WithMessage("Las contrasenas no coinciden");
    }
}
