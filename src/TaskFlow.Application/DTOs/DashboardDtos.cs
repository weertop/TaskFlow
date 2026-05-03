namespace TaskFlow.Application.DTOs;

/// <summary>
/// DTO para el dashboard. Datos agregados que se obtienen con consultas LINQ
/// de agregacion (Count, GroupBy) ejecutadas en la BD para eficiencia.
/// </summary>
public record DashboardDto(
    int TotalProjects,
    int TotalTasks,
    int CompletedTasks,
    int PendingTasks,
    int OverdueTasks,
    List<TaskByPriorityDto> TasksByPriority,
    List<TaskByStatusDto> TasksByStatus
);

public record TaskByPriorityDto(string Priority, int Count);
public record TaskByStatusDto(string Status, int Count);
