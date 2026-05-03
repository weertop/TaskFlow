namespace TaskFlow.Domain.Entities;

/// <summary>
/// Entidad TaskItem: representa una tarea individual dentro de un proyecto.
/// Las transiciones de estado siguen reglas de negocio: no se puede marcar como Done
/// sin pasar por Review (se valida en la capa de servicios).
/// </summary>
public class TaskItem
{
    public Guid Id { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;

    /// <summary>FK al proyecto contenedor.</summary>
    public Guid ProjectId { get; private set; }

    /// <summary>FK al usuario asignado. Puede ser null si no esta asignada.</summary>
    public Guid? AssignedToId { get; private set; }

    /// <summary>Prioridad de la tarea.</summary>
    public PriorityEnum Priority { get; private set; }

    /// <summary>Estado actual segun el flujo Kanban.</summary>
    public TaskStatusEnum Status { get; private set; }

    /// <summary>
    /// Fecha limite opcional. No se fuerza a nivel de BD porque depende del negocio
    /// si una tarea vencida se bloquea o solo se alerta.
    /// </summary>
    public DateTime? DueDate { get; private set; }

    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    // Navegacion
    public virtual Project Project { get; private set; } = null!;
    public virtual User? AssignedTo { get; private set; }

    private TaskItem() { }

    public TaskItem(string title, string description, Guid projectId, PriorityEnum priority, DateTime? dueDate = null)
    {
        Id = Guid.NewGuid();
        Title = title;
        Description = description;
        ProjectId = projectId;
        Priority = priority;
        Status = TaskStatusEnum.Todo; // Toda tarea nueva empieza en "Por hacer"
        DueDate = dueDate;
        CreatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Transicion de estado controlada. La validacion de si la transicion es valida
    /// la hace el servicio de aplicacion, no la entidad (separation of concerns).
    /// </summary>
    public void ChangeStatus(TaskStatusEnum newStatus)
    {
        Status = newStatus;
        UpdatedAt = DateTime.UtcNow;
    }

    public void AssignTo(Guid userId)
    {
        AssignedToId = userId;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Unassign()
    {
        AssignedToId = null;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Update(string title, string description, PriorityEnum priority, DateTime? dueDate)
    {
        Title = title;
        Description = description;
        Priority = priority;
        DueDate = dueDate;
        UpdatedAt = DateTime.UtcNow;
    }
}
