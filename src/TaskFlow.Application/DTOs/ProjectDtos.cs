using TaskFlow.Domain.Enums;

namespace TaskFlow.Application.DTOs;

/// <summary>
/// DTO para devolver proyectos al frontend.
/// El campo TasksCount es calculado (no existe en la entidad) y evita que el frontend
/// tenga que contar manualmente. Esto es un ejemplo de como los DTOs adaptan
/// los datos al consumidor (patron DTO/Adapter).
/// </summary>
public record ProjectDto(
    Guid Id,
    string Name,
    string Description,
    Guid OwnerId,
    string OwnerUsername,
    int TasksCount,
    DateTime CreatedAt
);

/// <summary>Datos minimos para crear un proyecto.</summary>
public record CreateProjectDto(
    string Name,
    string Description
);

/// <summary>Datos para actualizar un proyecto existente.</summary>
public record UpdateProjectDto(
    string Name,
    string Description
);

/// <summary>
/// DTO de respuesta paginada. Generico para reutilizar con cualquier tipo.
/// Ejemplo de DRY: una sola clase para paginar proyectos, tareas, usuarios, etc.
/// </summary>
public record PagedResponse<T>(
    List<T> Items,
    int TotalCount,
    int Page,
    int PageSize
);
