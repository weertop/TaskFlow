using Microsoft.AspNetCore.Mvc;
using TaskFlow.Application.DTOs;
using TaskFlow.Application.Interfaces;

namespace TaskFlow.Api.Controllers;

/// <summary>
/// Controlador de autenticacion.
/// 
/// CONVENCIONES:
/// - [ApiController]: binding automatico de modelos, validacion automatica (400 si falla)
/// - [Route("api/[controller]")]: la ruta se deriva del nombre del controlador (api/auth)
/// - Los metodos retornan IActionResult para flexibilidad en codigos HTTP
/// 
/// SEGURIDAD:
/// - No se usa [Authorize] aqui porque estos endpoints son publicos
/// - Las rutas de auth DEBEN usar HTTPS en produccion
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    /// <summary>
    /// POST /api/auth/register
    /// Registra un nuevo usuario en el sistema.
    /// </summary>
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto)
    {
        var result = await _authService.RegisterAsync(dto);
        return Ok(result);
    }

    /// <summary>
    /// POST /api/auth/login
    /// Autentica un usuario y devuelve un token JWT.
    /// </summary>
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        var result = await _authService.LoginAsync(dto);
        return Ok(result);
    }
}
