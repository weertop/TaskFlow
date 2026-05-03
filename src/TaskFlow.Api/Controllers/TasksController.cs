using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskFlow.Application.DTOs;
using TaskFlow.Application.Interfaces;

namespace TaskFlow.Api.Controllers;

/// <summary>
/// Controlador de tareas con endpoints para CRUD, Kanban y Dashboard.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TasksController : ControllerBase
{
    private readonly ITaskItemService _taskService;

    public TasksController(ITaskItemService taskService)
    {
        _taskService = taskService;
    }

    /// <summary>GET /api/tasks?page=1&pageSize=10&status=Todo&priority=High</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? status = null,
        [FromQuery] string? priority = null)
    {
        var result = await _taskService.GetAllAsync(page, pageSize, status, priority);
        return Ok(result);
    }

    /// <summary>GET /api/tasks/project/{projectId}</summary>
    [HttpGet("project/{projectId:guid}")]
    public async Task<IActionResult> GetByProject(Guid projectId, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var result = await _taskService.GetByProjectAsync(projectId, page, pageSize);
        return Ok(result);
    }

    /// <summary>GET /api/tasks/{id}</summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _taskService.GetByIdAsync(id);
        return Ok(result);
    }

    /// <summary>POST /api/tasks</summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTaskItemDto dto)
    {
        var result = await _taskService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    /// <summary>PUT /api/tasks/{id}</summary>
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateTaskItemDto dto)
    {
        var result = await _taskService.UpdateAsync(id, dto);
        return Ok(result);
    }

    /// <summary>
    /// PATCH /api/tasks/{id}/status
    /// Endpoint especifico para mover tareas en el tablero Kanban.
    /// Separado del PUT general por single responsibility: solo cambia el estado.
    /// </summary>
    [HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateTaskStatusDto dto)
    {
        var result = await _taskService.UpdateStatusAsync(id, dto);
        return Ok(result);
    }

    /// <summary>DELETE /api/tasks/{id}</summary>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _taskService.DeleteAsync(id);
        return NoContent();
    }

    /// <summary>
    /// GET /api/tasks/dashboard
    /// Datos agregados para la pantalla principal de metricas.
    /// Las consultas se ejecutan en BD via LINQ para eficiencia.
    /// </summary>
    [HttpGet("dashboard")]
    public async Task<IActionResult> GetDashboard()
    {
        var result = await _taskService.GetDashboardAsync();
        return Ok(result);
    }
}
