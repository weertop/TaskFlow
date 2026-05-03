using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskFlow.Application.Interfaces;

namespace TaskFlow.Api.Controllers;

/// <summary>
/// Controlador para consumir la API externa de Dev.to.
/// 
/// PROPOSITO EDUCATIVO: Demostrar como consumir APIs de terceros desde el backend.
/// 
/// PATRON BFF (Backend For Frontend):
/// El frontend NO llama directamente a Dev.to. El backend actua como intermediario.
/// Ventajas:
/// 1. No expones la API key (si la hubiera) al cliente
/// 2. Puedes cachear respuestas (menos llamadas a la API externa)
/// 3. Transformas/limpias los datos antes de enviarlos al frontend
/// 4. Agregas tu propia capa de seguridad y rate limiting
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DevToController : ControllerBase
{
    private readonly IDevToService _devToService;

    public DevToController(IDevToService devToService)
    {
        _devToService = devToService;
    }

    /// <summary>
    /// GET /api/devto/articles?tag=dotnet&count=5
    /// Obtiene articulos recientes de Dev.to filtrados por etiqueta.
    /// </summary>
    [HttpGet("articles")]
    public async Task<IActionResult> GetArticles(
        [FromQuery] string tag = "programming",
        [FromQuery] int count = 5)
    {
        var articles = await _devToService.GetArticlesByTagAsync(tag, count);
        return Ok(articles);
    }

    /// <summary>
    /// GET /api/devto/latest
    /// Obtiene los ultimos articulos de programacion de Dev.to.
    /// </summary>
    [HttpGet("latest")]
    public async Task<IActionResult> GetLatest()
    {
        var articles = await _devToService.GetLatestArticlesAsync();
        return Ok(articles);
    }
}
