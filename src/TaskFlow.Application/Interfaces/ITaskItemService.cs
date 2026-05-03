using TaskFlow.Application.DTOs;

namespace TaskFlow.Application.Interfaces;

public interface ITaskItemService
{
    Task<PagedResponse<TaskItemDto>> GetByProjectAsync(Guid projectId, int page = 1, int pageSize = 10);
    Task<PagedResponse<TaskItemDto>> GetAllAsync(int page = 1, int pageSize = 10, string? status = null, string? priority = null);
    Task<TaskItemDto> GetByIdAsync(Guid id);
    Task<TaskItemDto> CreateAsync(CreateTaskItemDto dto);
    Task<TaskItemDto> UpdateAsync(Guid id, UpdateTaskItemDto dto);
    Task<TaskItemDto> UpdateStatusAsync(Guid id, UpdateTaskStatusDto dto);
    Task DeleteAsync(Guid id);
    Task<DashboardDto> GetDashboardAsync();
}
