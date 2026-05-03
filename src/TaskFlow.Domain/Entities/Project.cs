namespace TaskFlow.Domain.Entities;

/// <summary>
/// Entidad Project: agrupa tareas bajo un objetivo comun.
/// Relacion 1:N con TaskItem y N:1 con User (Owner).
/// </summary>
public class Project
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;

    /// <summary>FK al usuario que creo el proyecto.</summary>
    public Guid OwnerId { get; private set; }

    public DateTime CreatedAt { get; private set; }

    /// <summary>
    /// Soft delete para preservar tareas historicas al "eliminar" proyectos.
    /// </summary>
    public bool IsActive { get; private set; } = true;

    // Navegacion
    public virtual User Owner { get; private set; } = null!;
    public virtual ICollection<TaskItem> Tasks { get; private set; } = new List<TaskItem>();

    private Project() { }

    public Project(string name, string description, Guid ownerId)
    {
        Id = Guid.NewGuid();
        Name = name;
        Description = description;
        OwnerId = ownerId;
        CreatedAt = DateTime.UtcNow;
    }

    public void Update(string name, string description)
    {
        Name = name;
        Description = description;
    }

    public void Deactivate()
    {
        IsActive = false;
    }
}
