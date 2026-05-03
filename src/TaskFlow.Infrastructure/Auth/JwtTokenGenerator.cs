using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using TaskFlow.Application.Interfaces;

namespace TaskFlow.Infrastructure.Auth;

/// <summary>
/// Generador de tokens JWT.
/// 
/// CONCEPTOS DE SEGURIDAD:
/// - JWT (JSON Web Token): estandar abierto (RFC 7519) para transmitir claims
///   entre partes de forma segura y compacta.
/// - Claims: informacion sobre el usuario (id, username, email, role) que viaja
///   DENTRO del token y es verificable sin consultar la BD en cada request.
/// - Firma HMAC-SHA256: garantiza que el token no fue alterado (integridad).
/// - Tiempo de expiracion: limita la ventana de ataque si un token es robado.
/// 
/// POR QUE JWT Y NO SESSION COOKIES:
/// - Stateless: el servidor no guarda sesion, escala horizontalmente sin compartir estado
/// - Mobile-friendly: APIs REST sin cookies
/// - Microservicios: un token puede ser validado por multiples servicios
/// </summary>
public class JwtTokenGenerator : IJwtTokenGenerator
{
    private readonly IConfiguration _configuration;

    public JwtTokenGenerator(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public string GenerateToken(Guid userId, string username, string email, string role)
    {
        // SecretKey: en produccion DEBE estar en variables de entorno o Azure Key Vault.
        // NUNCA hardcodear secretos en el codigo fuente.
        var secretKey = _configuration["JwtSettings:SecretKey"]
            ?? throw new InvalidOperationException("JWT SecretKey no configurada en appsettings.json");

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, userId.ToString()),
            new Claim(JwtRegisteredClaimNames.UniqueName, username),
            new Claim(JwtRegisteredClaimNames.Email, email),
            new Claim(ClaimTypes.Role, role),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()), // Identificador unico del token (util para revocacion)
        };

        var token = new JwtSecurityToken(
            issuer: _configuration["JwtSettings:Issuer"] ?? "TaskFlow",
            audience: _configuration["JwtSettings:Audience"] ?? "TaskFlowApp",
            claims: claims,
            expires: DateTime.UtcNow.AddHours(8), // Token valido por 8 horas (jornada laboral tipica)
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
