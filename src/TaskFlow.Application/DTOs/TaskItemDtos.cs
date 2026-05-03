using TaskFlow.Domain.Enums;

namespace TaskFlow.Application.DTOs;

/// <summary>
/// DTO completo para mostrar una tarea con datos de sus relaciones.
/// Los nombres de usuario/proyecto vienen de las entidades relacionadas via .Include() en LINQ.
/// </summary>
public record TaskItemDto(
    Guid Id,
    string Title,
    string Description,
    Guid ProjectId,
    string ProjectName,
    Guid? AssignedToId,
    string? AssignedToUsername,
    string Priority,
    string Status,
    DateTime? DueDate,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);

public record CreateTaskItemDto(
    string Title,
    string Description,
    Guid ProjectId,
    string Priority,  // Se recibe como string y se convierte a enum con validacion
    DateTime? DueDate
);

public record UpdateTaskItemDto(
    string Title,
    string Description,
    string Priority,
    string Status,
    DateTime? DueDate,
    Guid? AssignedToId
);

/// <summary>DTO simplificado para endpoints de cambio rapido de estado (Kanban drag-and-drop).</summary>
public record UpdateTaskStatusDto(
    string NewStatus
);
