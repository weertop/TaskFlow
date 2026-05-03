using Serilog;
using TaskFlow.Api.Extensions;
using TaskFlow.Api.Middleware;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Infrastructure.Data;

/*
 * ============================================================================
 * TaskFlow API v2 - Punto de Entrada
 * ============================================================================
 * 
 * NOVEDADES v2:
 * - Migrate() en lugar de EnsureCreated (migraciones versionadas)
 * - Rate limiting para prevenir fuerza bruta
 * - Health checks para monitoreo de infraestructura
 * - Response compression (GZip/Brotli)
 * - In-memory caching para dashboard
 * - HttpClient tipado para API externa (Dev.to)
 * 
 * ARQUITECTURA DEL PIPELINE (orden importa):
 *   Request -> ExceptionHandling -> RateLimit -> Compression -> CORS -> Auth -> Controllers -> Response
 */

var builder = WebApplication.CreateBuilder(args);

// ── Serilog: configurado antes que todo para capturar errores de startup ──
builder.Host.UseSerilog((context, config) =>
    config.ReadFrom.Configuration(context.Configuration));

// ── Registro de servicios en el contenedor DI ──

builder.Services.AddControllers(options =>
{
    options.Filters.Add<TaskFlow.Api.Filters.ValidateModelFilter>();
});

// Swagger/OpenAPI
builder.Services.AddSwaggerWithJwt();

// Base de datos (SQL Server + EF Core con resiliencia)
builder.Services.AddDatabaseConfiguration(builder.Configuration);

// Autenticacion JWT
builder.Services.AddJwtAuthentication(builder.Configuration);

// Autorizacion basada en roles
builder.Services.AddAuthorization();

// CORS
builder.Services.AddCorsConfiguration(builder.Configuration);

// Registro de servicios de aplicacion, repositorios, AutoMapper, FluentValidation
builder.Services.AddApplicationServices();

// ── NUEVAS FEATURES v2 ──

// Rate limiting: previene ataques de fuerza bruta en login/register
builder.Services.AddRateLimitingConfiguration(builder.Configuration);

// Health checks: monitoreo de BD y API
builder.Services.AddHealthChecksConfiguration(builder.Configuration);

// Response compression: reduce tamano de respuestas HTTP (GZip/Brotli)
builder.Services.AddCompressionConfiguration();

// In-memory caching: evita consultas repetidas al dashboard
builder.Services.AddMemoryCache();

// HttpClient tipado para API externa (Dev.to)
// Ventajas sobre HttpClient directo: resiliencia con Polly, configuracion centralizada
builder.Services.AddExternalApiConfiguration(builder.Configuration);

var app = builder.Build();

// ── Pipeline de Middleware (orden critico) ──

// 1. Exception handling: DEBE ser el primero
app.UseMiddleware<ExceptionHandlingMiddleware>();

// 2. Rate limiting: protege endpoints sensibles (login, register)
app.UseRateLimiter();

// 3. Response compression: comprime respuestas antes de enviar
app.UseResponseCompression();

// 4. Swagger solo en desarrollo
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "TaskFlow API v2");
        c.RoutePrefix = "swagger";
    });
}

// 5. CORS
app.UseCors("AllowAngularApp");

// 6. Autenticacion
app.UseAuthentication();

// 7. Autorizacion
app.UseAuthorization();

// 8. Health checks endpoint
app.MapHealthChecks("/health");

// 9. Mapeo de controladores
app.MapControllers();

// ── Inicializacion de BD con migraciones ──
// Migrate() aplica migraciones pendientes al iniciar.
// Ventaja sobre EnsureCreated: versionado, rollback posible, produccion seguro.
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    dbContext.Database.Migrate();
}

app.Run();
