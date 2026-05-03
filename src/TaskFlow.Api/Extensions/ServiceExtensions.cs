using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using System.Threading.RateLimiting;
using TaskFlow.Application.Interfaces;
using TaskFlow.Application.Services;
using TaskFlow.Infrastructure.Auth;
using TaskFlow.Infrastructure.Data;
using TaskFlow.Infrastructure.Repositories;
using FluentValidation;
using FluentValidation.AspNetCore;
using TaskFlow.Application.Validators;
using Polly;
using Polly.Extensions.Http;

namespace TaskFlow.Api.Extensions;

/// <summary>
/// Extension methods para Program.cs.
/// 
/// PATRON: separar la configuracion de servicios en extension methods de IServiceCollection
/// mantiene Program.cs limpio y legible. Cada metodo agrupa servicios relacionados.
/// </summary>
public static class ServiceExtensions
{
    /// <summary>
    /// Configura Entity Framework Core con SQL Server.
    /// La connection string se lee de appsettings.json (nunca hardcodeada).
    /// </summary>
    public static IServiceCollection AddDatabaseConfiguration(
        this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection"),
                sqlOptions =>
                {
                    sqlOptions.EnableRetryOnFailure(
                        maxRetryCount: 3,
                        maxRetryDelay: TimeSpan.FromSeconds(10),
                        errorNumbersToAdd: null);
                }));

        return services;
    }

    /// <summary>
    /// Configura autenticacion JWT.
    /// 
    /// Validacion de tokens:
    /// - Issuer: quien emitio el token
    /// - Audience: para quien es el token
    /// - Lifetime: el token no expiro
    /// - Signature: el token no fue alterado
    /// </summary>
    public static IServiceCollection AddJwtAuthentication(
        this IServiceCollection services, IConfiguration configuration)
    {
        var secretKey = configuration["JwtSettings:SecretKey"]!;

        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = configuration["JwtSettings:Issuer"] ?? "TaskFlow",
                ValidAudience = configuration["JwtSettings:Audience"] ?? "TaskFlowApp",
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
                ClockSkew = TimeSpan.Zero // Sin tolerancia de expiracion (el token expira exactamente a los 480 min)
            };
        });

        return services;
    }

    /// <summary>
    /// Registra todos los servicios de la capa de aplicacion e infraestructura.
    /// 
    /// CICLO DE VIDA:
    /// - AddScoped: una instancia por request HTTP. Ideal para DbContext y repositorios.
    /// - AddSingleton: una instancia para toda la aplicacion. Solo para servicios sin estado.
    /// - AddTransient: nueva instancia cada vez que se solicita.
    /// </summary>
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // Servicios de aplicacion (Scoped: una instancia por request)
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IProjectService, ProjectService>();
        services.AddScoped<ITaskItemService, TaskItemService>();
        services.AddScoped<IDevToService, DevToService>();

        // Repositorio generico
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

        // AutoMapper
        services.AddAutoMapper(typeof(TaskFlow.Application.Mappings.MappingProfile));

        // FluentValidation: registra todos los validadores del assembly de Application
        services.AddFluentValidationAutoValidation()
                .AddValidatorsFromAssemblyContaining<RegisterDtoValidator>();

        return services;
    }

    /// <summary>
    /// Configura Swagger/OpenAPI con soporte JWT.
    /// Permite probar endpoints autenticados desde la UI de Swagger.
    /// </summary>
    public static IServiceCollection AddSwaggerWithJwt(this IServiceCollection services)
    {
        services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "TaskFlow API",
                Version = "v1",
                Description = "API para gestion de tareas empresariales. Proyecto educativo de Clean Architecture con .NET 8, EF Core y Angular.",
                Contact = new OpenApiContact
                {
                    Name = "TaskFlow Team",
                    Email = "support@taskflow.com"
                }
            });

            // Configurar seguridad JWT en Swagger
            c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Description = "JWT Authorization header. Ejemplo: 'Bearer {token}'",
                Name = "Authorization",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.Http,
                Scheme = "bearer"
            });

            c.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    },
                    Array.Empty<string>()
                }
            });
        });

        return services;
    }

    /// <summary>
    /// Configura CORS para permitir peticiones desde el frontend Angular.
    /// En desarrollo: localhost:4200. En produccion: dominio real.
    /// </summary>
    public static IServiceCollection AddCorsConfiguration(this IServiceCollection services, IConfiguration configuration)
    {
        var allowedOrigins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
            ?? new[] { "http://localhost:4200" };

        services.AddCors(options =>
        {
            options.AddPolicy("AllowAngularApp", builder =>
            {
                builder.WithOrigins(allowedOrigins)
                       .AllowAnyMethod()
                       .AllowAnyHeader()
                       .AllowCredentials(); // Necesario si se usan cookies (refresh tokens)
            });
        });

        return services;
    }

    /// <summary>
    /// Configura Rate Limiting para prevenir ataques de fuerza bruta y DoS.
    /// 
    /// ESTRATEGIA:
    /// - Fixed Window: permite X peticiones por ventana de tiempo Y.
    ///   Simple pero puede permitir rafagas en los bordes de la ventana.
    /// - Para produccion: considerar Sliding Window o Token Bucket.
    /// 
    /// ENDPOINTS PROTEGIDOS:
    /// - /api/auth/login: 5 peticiones por minuto (previene fuerza bruta)
    /// - /api/auth/register: 3 peticiones por minuto (previene creacion masiva)
    /// - Politica global: 100 peticiones por minuto por IP
    /// </summary>
    public static IServiceCollection AddRateLimitingConfiguration(
        this IServiceCollection services, IConfiguration configuration)
    {
        services.AddRateLimiter(options =>
        {
            // Politica global: limite general por IP
            options.AddFixedWindowLimiter("GlobalPolicy", config =>
            {
                config.PermitLimit = 100;
                config.Window = TimeSpan.FromMinutes(1);
                config.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
                config.QueueLimit = 0; // Sin cola: rechazar inmediatamente si excede
            });

            // Politica estricta para login: previene fuerza bruta
            options.AddFixedWindowLimiter("AuthPolicy", config =>
            {
                config.PermitLimit = 5;
                config.Window = TimeSpan.FromMinutes(1);
                config.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
                config.QueueLimit = 0;
            });

            // Politica para registro: previene creacion masiva de cuentas
            options.AddFixedWindowLimiter("RegisterPolicy", config =>
            {
                config.PermitLimit = 3;
                config.Window = TimeSpan.FromMinutes(1);
                config.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
                config.QueueLimit = 0;
            });

            // Cuando se excede el limite, devolver 429 Too Many Requests
            options.OnRejected = async (context, cancellationToken) =>
            {
                context.HttpContext.Response.StatusCode = 429;
                context.HttpContext.Response.ContentType = "application/json";
                var response = System.Text.Json.JsonSerializer.Serialize(new
                {
                    error = "Demasiadas peticiones. Intenta de nuevo mas tarde.",
                    statusCode = 429
                });
                await context.HttpContext.Response.WriteAsync(response, cancellationToken);
            };
        });

        return services;
    }

    /// <summary>
    /// Configura Health Checks para monitoreo de infraestructura.
    /// 
    /// PROPOSITO: Permitir que orquestadores (Kubernetes, Docker Swarm, load balancers)
    /// verifiquen si la aplicacion esta saludable. Si /health devuelve 503,
    /// el orquestador puede reiniciar la instancia o dejar de enviarle trafico.
    /// 
    /// CHECKS CONFIGURADOS:
    /// - SQL Server: verifica conexion a la BD
    /// - Self: verifica que la API responda
    /// </summary>
    public static IServiceCollection AddHealthChecksConfiguration(
        this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHealthChecks()
            .AddSqlServer(
                connectionString: configuration.GetConnectionString("DefaultConnection")!,
                healthQuery: "SELECT 1",
                name: "sqlserver",
                failureStatus: HealthStatus.Unhealthy,
                tags: new[] { "db", "sql", "sqlserver" }
            )
            .AddCheck("self", () => HealthCheckResult.Healthy(), tags: new[] { "api" });

        return services;
    }

    /// <summary>
    /// Configura compresion de respuestas HTTP.
    /// 
    /// VENTAJAS:
    /// - Reduce el tamano de las respuestas JSON (tipicamente 70-90% de compresion)
    /// - Brotli es mas eficiente que GZip (~20% mejor compresion)
    /// - Menor uso de ancho de banda
    /// - Mejor experiencia en conexiones lentas/ moviles
    /// 
    /// QUE NO COMPRIMIR: Imagenes, videos (ya estan comprimidos en su formato)
    /// </summary>
    public static IServiceCollection AddCompressionConfiguration(this IServiceCollection services)
    {
        services.AddResponseCompression(options =>
        {
            options.EnableForHttps = true;
            options.Providers.Add<Microsoft.AspNetCore.ResponseCompression.BrotliCompressionProvider>();
            options.Providers.Add<Microsoft.AspNetCore.ResponseCompression.GzipCompressionProvider>();
            options.MimeTypes = ResponseCompressionDefaults.MimeTypes.Concat(
                new[] { "application/json", "application/xml" });
        });

        return services;
    }

    /// <summary>
    /// Configura HttpClient para consumir APIs externas con resiliencia.
    /// 
    /// POLLY: Libreria de resiliencia para .NET.
    /// - Retry: reintenta peticiones fallidas (transient failures)
    /// - Circuit Breaker: si la API externa falla repetidamente, deja de llamarla temporalmente
    /// - Timeout: evita que el thread se quede esperando indefinidamente
    /// 
    /// HttpClient tipado: Inyectar IHttpClientFactory en lugar de crear new HttpClient().
    /// Evita el problema de agotamiento de sockets (socket exhaustion).
    /// </summary>
    public static IServiceCollection AddExternalApiConfiguration(
        this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHttpClient("DevToApi", client =>
        {
            client.BaseAddress = new Uri("https://dev.to/api/");
            client.DefaultRequestHeaders.Add("Accept", "application/json");
            client.DefaultRequestHeaders.Add("User-Agent", "TaskFlow-EDU/1.0");
            client.Timeout = TimeSpan.FromSeconds(10);
        })
        .AddPolicyHandler(GetRetryPolicy())
        .AddPolicyHandler(GetCircuitBreakerPolicy());

        return services;
    }

    /// <summary>
    /// Politica de reintento con exponential backoff.
    /// 
    /// ESCENARIO: La API de Dev.to esta temporalmente caida.
    /// En lugar de fallar al primer intento, reintentamos con espera creciente.
    /// 
    /// Intento 1: inmediato (si falla, espera 2s)
    /// Intento 2: 2s despues (si falla, espera 4s)
    /// Intento 3: 4s despues (si falla, finalmente error)
    /// </summary>
    private static IAsyncPolicy<HttpResponseMessage> GetRetryPolicy()
    {
        return HttpPolicyExtensions
            .HandleTransientHttpError() // 5xx, 408 (timeout)
            .OrResult(msg => msg.StatusCode == System.Net.HttpStatusCode.TooManyRequests) // 429
            .WaitAndRetryAsync(
                3,
                retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)),
                onRetry: (outcome, timespan, retryAttempt, context) =>
                {
                    // Logging del reintento (en produccion usaria ILogger)
                    Console.WriteLine($"[Polly] Reintento {retryAttempt} tras {timespan.TotalSeconds}s");
                });
    }

    /// <summary>
    /// Circuit Breaker: protege al sistema cuando la API externa falla.
    /// 
    /// FLUJO:
    /// - Cerrado: peticiones normales
    /// - Si 3 peticiones consecutivas fallan -> Abierto (rechaza peticiones por 30s)
    /// - Tras 30s -> Semi-abierto (prueba 1 peticion)
    /// - Si funciona -> Cerrado; si falla -> Abierto de nuevo
    /// 
    /// Esto evita saturar una API externa que ya esta fallando.
    /// </summary>
    private static IAsyncPolicy<HttpResponseMessage> GetCircuitBreakerPolicy()
    {
        return HttpPolicyExtensions
            .HandleTransientHttpError()
            .CircuitBreakerAsync(
                3, // Numero de fallos consecutivos para abrir el circuito
                TimeSpan.FromSeconds(30), // Tiempo que permanece abierto
                onBreak: (outcome, timespan) =>
                {
                    Console.WriteLine($"[Polly] Circuito abierto por {timespan.TotalSeconds}s");
                },
                onReset: () =>
                {
                    Console.WriteLine("[Polly] Circuito cerrado - API externa recuperada");
                });
    }
}
