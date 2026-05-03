namespace TaskFlow.Domain.Entities;

/// <summary>
/// Entidad raiz del dominio de usuarios.
/// Las propiedades se declaran con { get; private set; } para encapsular el estado
/// y obligar a que las modificaciones pasen por metodos de dominio (ej: ChangeRole).
/// Esto es parte de Domain-Driven Design: la entidad controla su propio estado.
/// </summary>
public class User
{
    /// <summary>Identificador unico generado por la BD (GUID evita enumeracion).</summary>
    public Guid Id { get; private set; }

    /// <summary>Nombre de usuario unico. Se usa para login.</summary>
    public string Username { get; private set; } = string.Empty;

    /// <summary>Email unico. Validado por FluentValidation en la capa de Aplicacion.</summary>
    public string Email { get; private set; } = string.Empty;

    /// <summary>
    /// Hash de la contrasena (BCrypt). NUNCA se almacena texto plano.
    /// Solo el PasswordHasher de Infraestructura puede generar/verificar este hash.
    /// </summary>
    public string PasswordHash { get; private set; } = string.Empty;

    /// <summary>Rol del usuario para autorizacion basada en claims.</summary>
    public RoleEnum Role { get; private set; }

    /// <summary>Marca de tiempo de creacion, util para auditoria.</summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>
    /// Soft delete: en lugar de borrar fisicamente, marcamos como inactivo.
    /// Esto preserva la integridad referencial con tareas y proyectos.
    /// </summary>
    public bool IsActive { get; private set; } = true;

    // Relaciones de navegacion (EF Core las usa para generar JOINs automaticamente)
    // virtual permite que EF use Lazy Loading (desactivado por defecto, se usa eager loading con .Include())
    public virtual ICollection<Project> OwnedProjects { get; private set; } = new List<Project>();
    public virtual ICollection<TaskItem> AssignedTasks { get; private set; } = new List<TaskItem>();

    // Constructor privado para EF Core
    private User() { }

    /// <summary>
    /// Constructor principal. Recibe los datos minimos para crear un usuario valido.
    /// El hash de contrasena se genera externamente (Infrastructure) por seguridad.
    /// </summary>
    public User(string username, string email, string passwordHash, RoleEnum role = RoleEnum.Developer)
    {
        Id = Guid.NewGuid();
        Username = username;
        Email = email;
        PasswordHash = passwordHash;
        Role = role;
        CreatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Metodo de dominio para cambiar el rol. Centraliza la logica de negocio:
    /// solo un Admin puede degradar a otro Admin (se valida en el servicio).
    /// </summary>
    public void ChangeRole(RoleEnum newRole)
    {
        Role = newRole;
    }

    /// <summary>Soft delete: desactiva el usuario sin perder sus datos historicos.</summary>
    public void Deactivate()
    {
        IsActive = false;
    }
}
