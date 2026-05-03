using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskFlow.Application.DTOs;
using TaskFlow.Application.Interfaces;

namespace TaskFlow.Api.Controllers;

/// <summary>
/// Controlador de proyectos.
/// 
/// [Authorize]: requiere token JWT valido para todos los endpoints.
/// Los claims del token se extraen con User.FindFirst().
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProjectsController : ControllerBase
{
    private readonly IProjectService _projectService;

    public ProjectsController(IProjectService projectService)
    {
        _projectService = projectService;
    }

    /// <summary>GET /api/projects?page=1&pageSize=10</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var result = await _projectService.GetAllAsync(page, pageSize);
        return Ok(result);
    }

    /// <summary>GET /api/projects/{id}</summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _projectService.GetByIdAsync(id);
        return Ok(result);
    }

    /// <summary>
    /// POST /api/projects
    /// El OwnerId se extrae del token JWT, no se recibe del cliente.
    /// Esto evita que un usuario malicioso se haga pasar por otro.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProjectDto dto)
    {
        var ownerId = GetUserIdFromToken();
        var result = await _projectService.CreateAsync(dto, ownerId);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    /// <summary>PUT /api/projects/{id}</summary>
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateProjectDto dto)
    {
        var result = await _projectService.UpdateAsync(id, dto);
        return Ok(result);
    }

    /// <summary>DELETE /api/projects/{id} (soft delete)</summary>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _projectService.DeleteAsync(id);
        return NoContent();
    }

    /// <summary>
    /// Extrae el ID del usuario desde el claim 'sub' del token JWT.
    /// Centralizado en un metodo helper para evitar repetir la extraccion.
    /// </summary>
    private Guid GetUserIdFromToken()
    {
        var subClaim = User.FindFirst(System.Security.Claims.JwtRegisteredClaimNames.Sub)?.Value;
        return Guid.Parse(subClaim!);
    }
}
