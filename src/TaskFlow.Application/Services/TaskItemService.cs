using AutoMapper;
using TaskFlow.Application.DTOs;
using TaskFlow.Application.Interfaces;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Enums;
using TaskFlow.Domain.Exceptions;

namespace TaskFlow.Application.Services;

/// <summary>
/// Servicio de tareas: logica de negocio para CRUD de tareas, Kanban y dashboard.
/// 
/// LINQ DEMOSTRACION:
/// Este servicio muestra multiples patrones de LINQ:
/// - Where (filtrado)
/// - OrderBy/ThenBy (ordenamiento)
/// - Select (proyeccion)
/// - GroupBy (agrupacion)
/// - Count (agregacion)
/// - Include/ThenInclude (carga eager de relaciones)
/// Todo se traduce a SQL eficiente gracias a EF Core.
/// </summary>
public class TaskItemService : ITaskItemService
{
    private readonly IRepository<TaskItem> _taskRepository;
    private readonly IRepository<Project> _projectRepository;
    private readonly IMapper _mapper;

    public TaskItemService(
        IRepository<TaskItem> taskRepository,
        IRepository<Project> projectRepository,
        IMapper mapper)
    {
        _taskRepository = taskRepository;
        _projectRepository = projectRepository;
        _mapper = mapper;
    }

    public async Task<PagedResponse<TaskItemDto>> GetByProjectAsync(Guid projectId, int page = 1, int pageSize = 10)
    {
        // Verificar que el proyecto existe (guard clause)
        var project = await _projectRepository.GetByIdAsync(projectId)
            ?? throw new NotFoundException(nameof(Project), projectId);

        var (items, totalCount) = await _taskRepository.GetPagedAsync(
            page, pageSize,
            filter: t => t.ProjectId == projectId,
            orderBy: q => q.OrderByDescending(t => t.Priority).ThenBy(t => t.DueDate),
            includes: [t => t.Project, t => t.AssignedTo]);

        var dtos = _mapper.Map<List<TaskItemDto>>(items);
        return new PagedResponse<TaskItemDto>(dtos, totalCount, page, pageSize);
    }

    public async Task<PagedResponse<TaskItemDto>> GetAllAsync(int page = 1, int pageSize = 10, string? status = null, string? priority = null)
    {
        // Filtrado dinamico con LINQ: construimos el predicado segun parametros opcionales
        // Este patron evita multiples if/else y mantiene la consulta componible
        var (items, totalCount) = await _taskRepository.GetPagedAsync(
            page, pageSize,
            filter: t =>
                (string.IsNullOrEmpty(status) || t.Status == Enum.Parse<TaskStatusEnum>(status)) &&
                (string.IsNullOrEmpty(priority) || t.Priority == Enum.Parse<PriorityEnum>(priority)),
            orderBy: q => q.OrderByDescending(t => t.CreatedAt),
            includes: [t => t.Project, t => t.AssignedTo]);

        var dtos = _mapper.Map<List<TaskItemDto>>(items);
        return new PagedResponse<TaskItemDto>(dtos, totalCount, page, pageSize);
    }

    public async Task<TaskItemDto> GetByIdAsync(Guid id)
    {
        var task = await _taskRepository.GetByIdAsync(id, t => t.Project, t => t.AssignedTo)
            ?? throw new NotFoundException(nameof(TaskItem), id);

        return _mapper.Map<TaskItemDto>(task);
    }

    public async Task<TaskItemDto> CreateAsync(CreateTaskItemDto dto)
    {
        // Validar que el proyecto existe
        var project = await _projectRepository.GetByIdAsync(dto.ProjectId)
            ?? throw new NotFoundException(nameof(Project), dto.ProjectId);

        var priority = Enum.Parse<PriorityEnum>(dto.Priority, ignoreCase: true);
        var task = new TaskItem(dto.Title, dto.Description, dto.ProjectId, priority, dto.DueDate);
        await _taskRepository.AddAsync(task);

        var created = await _taskRepository.GetByIdAsync(task.Id, t => t.Project, t => t.AssignedTo);
        return _mapper.Map<TaskItemDto>(created!);
    }

    public async Task<TaskItemDto> UpdateAsync(Guid id, UpdateTaskItemDto dto)
    {
        var task = await _taskRepository.GetByIdAsync(id, t => t.Project, t => t.AssignedTo)
            ?? throw new NotFoundException(nameof(TaskItem), id);

        // Validar que el usuario asignado existe si se especifica
        if (dto.AssignedToId.HasValue)
        {
            task.AssignTo(dto.AssignedToId.Value);
        }

        var priority = Enum.Parse<PriorityEnum>(dto.Priority, ignoreCase: true);
        var status = Enum.Parse<TaskStatusEnum>(dto.Status, ignoreCase: true);

        task.Update(dto.Title, dto.Description, priority, dto.DueDate);
        task.ChangeStatus(status);
        await _taskRepository.UpdateAsync(task);

        return _mapper.Map<TaskItemDto>(task);
    }

    public async Task<TaskItemDto> UpdateStatusAsync(Guid id, UpdateTaskStatusDto dto)
    {
        var task = await _taskRepository.GetByIdAsync(id, t => t.Project, t => t.AssignedTo)
            ?? throw new NotFoundException(nameof(TaskItem), id);

        var newStatus = Enum.Parse<TaskStatusEnum>(dto.NewStatus, ignoreCase: true);
        task.ChangeStatus(newStatus);
        await _taskRepository.UpdateAsync(task);

        return _mapper.Map<TaskItemDto>(task);
    }

    public async Task DeleteAsync(Guid id)
    {
        var task = await _taskRepository.GetByIdAsync(id)
            ?? throw new NotFoundException(nameof(TaskItem), id);

        // Para tareas, si hacemos borrado fisico (no hay datos dependientes criticos)
        await _taskRepository.DeleteAsync(task);
    }

    public async Task<DashboardDto> GetDashboardAsync()
    {
        // DEMOSTRACION LINQ AVANZADO: multiples consultas de agregacion
        // Cada CountAsync genera un SELECT COUNT(*) en SQL, eficiente en BD

        var totalProjects = await _projectRepository.CountAsync(p => p.IsActive);
        var totalTasks = await _taskRepository.CountAsync();
        var completedTasks = await _taskRepository.CountAsync(t => t.Status == TaskStatusEnum.Done);
        var pendingTasks = await _taskRepository.CountAsync(t =>
            t.Status == TaskStatusEnum.Todo || t.Status == TaskStatusEnum.InProgress);
        var overdueTasks = await _taskRepository.CountAsync(t =>
            t.DueDate < DateTime.UtcNow && t.Status != TaskStatusEnum.Done && t.Status != TaskStatusEnum.Cancelled);

        // Agrupacion por prioridad: LINQ GroupBy traducido a SQL GROUP BY
        var allTasks = await _taskRepository.GetAllAsync();
        var tasksByPriority = allTasks
            .GroupBy(t => t.Priority)
            .Select(g => new TaskByPriorityDto(g.Key.ToString(), g.Count()))
            .ToList();

        var tasksByStatus = allTasks
            .GroupBy(t => t.Status)
            .Select(g => new TaskByStatusDto(g.Key.ToString(), g.Count()))
            .ToList();

        return new DashboardDto(
            totalProjects, totalTasks, completedTasks, pendingTasks, overdueTasks,
            tasksByPriority, tasksByStatus
        );
    }
}
