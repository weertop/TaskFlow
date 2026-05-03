namespace TaskFlow.Domain.Enums;

/// <summary>
/// Roles de usuario para control de acceso.
/// Se usa en combinacion con [Authorize(Roles="Admin")] para restringir endpoints.
/// Mantener los roles como enum facilita la validacion y evita magic strings.
/// </summary>
public enum RoleEnum
{
    Admin = 1,
    Manager = 2,
    Developer = 3
}
