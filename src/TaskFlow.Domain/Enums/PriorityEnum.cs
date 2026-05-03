namespace TaskFlow.Domain.Enums;

/// <summary>
/// Prioridades para tareas.
/// Se almacena como int en la BD (mas eficiente que string) pero se expone como string en la API para legibilidad.
/// </summary>
public enum PriorityEnum
{
    Low = 1,
    Medium = 2,
    High = 3,
    Critical = 4
}
