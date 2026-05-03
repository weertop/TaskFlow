using Microsoft.EntityFrameworkCore;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Enums;

namespace TaskFlow.Infrastructure.Data;

/// <summary>
/// Datos semilla (placeholder) para desarrollo y demostracion.
/// 
/// IMPORTANTE: Las contrasenas son hasheadas con BCrypt.
/// Para desarrollo: todas las contrasenas = "Test123!" 
/// Hash pre-generado para "Test123!" con BCrypt workFactor=12
/// 
/// En produccion, estos datos NO existirian. Se usa solo para que el proyecto
/// sea funcional desde el primer momento sin necesidad de registros manuales.
/// </summary>
public static class SeedData
{
    // Hash BCrypt de "Test123!"
    private const string DefaultPasswordHash = "$2a$12$LJ3m4ys3rxYsJlnk6OQxNe5mFHI5LqMEgYhK2H3bKfE8x1nOs7V0G";

    public static void Seed(ModelBuilder modelBuilder)
    {
        // --- USUARIOS ---
        var adminUser = new User("admin", "admin@taskflow.com", DefaultPasswordHash, RoleEnum.Admin);
        var managerUser = new User("maria.garcia", "maria.garcia@taskflow.com", DefaultPasswordHash, RoleEnum.Manager);
        var managerUser2 = new User("carlos.lopez", "carlos.lopez@taskflow.com", DefaultPasswordHash, RoleEnum.Manager);
        var devUser1 = new User("ana.martinez", "ana.martinez@taskflow.com", DefaultPasswordHash, RoleEnum.Developer);
        var devUser2 = new User("javier.rodriguez", "javier.rodriguez@taskflow.com", DefaultPasswordHash, RoleEnum.Developer);
        var devUser3 = new User("lucia.fernandez", "lucia.fernandez@taskflow.com", DefaultPasswordHash, RoleEnum.Developer);

        // Usamos reflection para asignar IDs fijos (solo en seed data)
        SetId(adminUser, Guid.Parse("a1b2c3d4-0001-4000-8000-000000000001"));
        SetId(managerUser, Guid.Parse("a1b2c3d4-0002-4000-8000-000000000002"));
        SetId(managerUser2, Guid.Parse("a1b2c3d4-0003-4000-8000-000000000003"));
        SetId(devUser1, Guid.Parse("a1b2c3d4-0004-4000-8000-000000000004"));
        SetId(devUser2, Guid.Parse("a1b2c3d4-0005-4000-8000-000000000005"));
        SetId(devUser3, Guid.Parse("a1b2c3d4-0006-4000-8000-000000000006"));

        modelBuilder.Entity<User>().HasData(
            adminUser, managerUser, managerUser2, devUser1, devUser2, devUser3
        );

        // --- PROYECTOS ---
        var projects = new List<Project>
        {
            new("Plataforma E-Commerce", "Desarrollo de tienda online con carrito, pagos y gestion de inventario", managerUser.Id),
            new("App Movil Delivery", "Aplicacion movil para pedidos a domicilio con tracking en tiempo real", managerUser.Id),
            new("Sistema de Facturacion", "Sistema interno de facturacion electronica con integracion SAT", managerUser2.Id),
            new("Portal de RRHH", "Portal de autoservicio para empleados: vacaciones, nominas, evaluaciones", managerUser2.Id),
            new("Dashboard Analytics", "Panel de metricas y KPIs para direccion general con graficos interactivos", managerUser.Id),
            new("API de Integracion", "API gateway para conectar sistemas legacy con la nueva plataforma cloud", managerUser2.Id),
            new("App Bancaria Web", "Rediseno completo de la banca en linea con nuevo UI/UX", managerUser.Id),
            new("Sistema de Inventario", "Control de inventario con codigos QR y alertas automaticas de stock bajo", managerUser2.Id),
            new("Plataforma de Cursos", "LMS para formacion interna con videos, quizzes y certificados", managerUser.Id),
            new("Red Social Corporativa", "Red social interna tipo Yammer para comunicacion entre departamentos", managerUser2.Id),
            new("Sistema de Tickets", "Helpdesk interno para soporte TI con SLA y escalacion automatica", managerUser.Id),
            new("Monitor de Servidores", "Dashboard de monitoreo de infraestructura con alertas en tiempo real", managerUser2.Id)
        };

        for (int i = 0; i < projects.Count; i++)
        {
            SetId(projects[i], Guid.Parse($"b2c3d4e5-{i + 1:D4}-4000-8000-00000000000{i + 1}"));
        }

        modelBuilder.Entity<Project>().HasData(projects);

        // --- TAREAS ---
        var tasks = new List<TaskItem>
        {
            // Tareas para Plataforma E-Commerce (Project 1)
            new("Disenar landing page", "Crear mockups en Figma para la pagina principal y de producto", projects[0].Id, PriorityEnum.High, DateTime.UtcNow.AddDays(7)),
            new("Implementar carrito de compras", "Desarrollar logica de carrito con session storage y sincronizacion", projects[0].Id, PriorityEnum.Critical, DateTime.UtcNow.AddDays(14)),
            new("Integrar pasarela de pago", "Conectar Stripe para pagos con tarjeta y PayPal", projects[0].Id, PriorityEnum.Critical, DateTime.UtcNow.AddDays(21)),
            new("Crear catalogo de productos", "CRUD de productos con categorias, variantes e imagenes", projects[0].Id, PriorityEnum.High, DateTime.UtcNow.AddDays(10)),
            new("Sistema de reseñas", "Permitir a usuarios calificar y comentar productos comprados", projects[0].Id, PriorityEnum.Medium, DateTime.UtcNow.AddDays(30)),

            // Tareas para App Movil Delivery (Project 2)
            new("Disenar UI movil", "Crear prototipo navegable en Figma siguiendo Material Design 3", projects[1].Id, PriorityEnum.High, DateTime.UtcNow.AddDays(5)),
            new("Implementar geolocalizacion", "Tracking GPS del repartidor en tiempo real usando Mapbox", projects[1].Id, PriorityEnum.Critical, DateTime.UtcNow.AddDays(15)),
            new("Notificaciones push", "Integrar Firebase Cloud Messaging para notificaciones de estado de pedido", projects[1].Id, PriorityEnum.High, DateTime.UtcNow.AddDays(12)),
            new("Sistema de calificaciones", "Permitir a clientes calificar restaurantes y repartidores", projects[1].Id, PriorityEnum.Low, DateTime.UtcNow.AddDays(30)),

            // Tareas para Sistema de Facturacion (Project 3)
            new("Generar CFDI 4.0", "Implementar generacion de facturas electronicas segun nueva normativa SAT", projects[2].Id, PriorityEnum.Critical, DateTime.UtcNow.AddDays(20)),
            new("Catalogo de productos/servicios", "Mantener catalogo con claves SAT para facturacion", projects[2].Id, PriorityEnum.High, DateTime.UtcNow.AddDays(10)),
            new("Reportes fiscales", "Generar reportes mensuales de IVA, ISR, y retenciones", projects[2].Id, PriorityEnum.Medium, DateTime.UtcNow.AddDays(25)),

            // Tareas para Portal de RRHH (Project 4)
            new("Solicitud de vacaciones", "Flujo de aprobacion de vacaciones con notificaciones por email", projects[3].Id, PriorityEnum.High, DateTime.UtcNow.AddDays(8)),
            new("Consulta de nomina", "Visualizacion de recibos de nomina historicos con descarga PDF", projects[3].Id, PriorityEnum.Medium, DateTime.UtcNow.AddDays(15)),

            // Tareas para Dashboard Analytics (Project 5)
            new("Conexion a data warehouse", "Conectar a Snowflake y crear vistas materializadas", projects[4].Id, PriorityEnum.Critical, DateTime.UtcNow.AddDays(10)),
            new("Graficos interactivos", "Implementar graficos con D3.js: lineas, barras, scatter, heatmap", projects[4].Id, PriorityEnum.High, DateTime.UtcNow.AddDays(20)),
            new("Exportacion de reportes", "Permitir descargar reportes en PDF y Excel con datos filtrados", projects[4].Id, PriorityEnum.Medium, DateTime.UtcNow.AddDays(25)),
            new("Filtros dinamicos", "Filtros por fecha, departamento, region con cache en frontend", projects[4].Id, PriorityEnum.Medium, DateTime.UtcNow.AddDays(18)),

            // Tareas para API de Integracion (Project 6)
            new("Disenar contratos OpenAPI", "Especificacion OpenAPI 3.0 para todos los endpoints", projects[5].Id, PriorityEnum.High, DateTime.UtcNow.AddDays(5)),
            new("Implementar rate limiting", "Limitar peticiones por API key para prevenir abusos", projects[5].Id, PriorityEnum.High, DateTime.UtcNow.AddDays(12)),
            new("Autenticacion OAuth2", "Implementar flujo client_credentials y authorization_code", projects[5].Id, PriorityEnum.Critical, DateTime.UtcNow.AddDays(15)),

            // Tareas varias en diferentes estados para el dashboard
            new("Pruebas de carga", "Ejecutar pruebas con k6 para validar rendimiento bajo 10k usuarios", projects[0].Id, PriorityEnum.Medium, DateTime.UtcNow.AddDays(-2)),
            new("Optimizar queries SQL", "Revisar y optimizar queries con alto tiempo de ejecucion", projects[0].Id, PriorityEnum.High, DateTime.UtcNow.AddDays(-1)),
            new("Configurar CI/CD", "Pipeline de GitHub Actions para build, test y deploy automatico", projects[1].Id, PriorityEnum.High, DateTime.UtcNow.AddDays(-5)),
            new("Escribir tests unitarios", "Cobertura minima del 80% en servicios y controladores", projects[2].Id, PriorityEnum.Medium, DateTime.UtcNow.AddDays(-3)),
            new("Actualizar dependencias", "Revisar y actualizar paquetes npm y NuGet con vulnerabilidades", projects[0].Id, PriorityEnum.Low, DateTime.UtcNow.AddDays(14)),
            new("Documentacion de API", "Generar documentacion automatica con Swagger y ejemplos", projects[5].Id, PriorityEnum.Low, DateTime.UtcNow.AddDays(20)),
            new("Migrar base de datos", "Script de migracion de esquemas viejos a nuevo modelo normalizado", projects[3].Id, PriorityEnum.Critical, DateTime.UtcNow.AddDays(-7)),
        };

        // Asignar IDs fijos y estados variados
        for (int i = 0; i < tasks.Count; i++)
        {
            SetId(tasks[i], Guid.Parse($"c3d4e5f6-{i + 1:D4}-4000-8000-0000000000{i + 1:D2}"));

            // Variar estados para que el dashboard tenga datos realistas
            if (i % 5 == 0) tasks[i].ChangeStatus(TaskStatusEnum.Done);
            else if (i % 5 == 1) tasks[i].ChangeStatus(TaskStatusEnum.InProgress);
            else if (i % 5 == 2) tasks[i].ChangeStatus(TaskStatusEnum.Review);
            else if (i % 5 == 3) tasks[i].ChangeStatus(TaskStatusEnum.Cancelled);

            // Asignar usuarios rotativamente
            var assignees = new[] { devUser1.Id, devUser2.Id, devUser3.Id };
            tasks[i].AssignTo(assignees[i % 3]);
        }

        modelBuilder.Entity<TaskItem>().HasData(tasks);
    }

    /// <summary>
    /// Helper para asignar ID a una entidad con constructor privado (solo para seed data).
    /// Reflection es necesario porque las entidades tienen { get; private set; }.
    /// Fuera del seed data, NUNCA se debe usar reflection para modificar entidades.
    /// </summary>
    private static void SetId<T>(T entity, Guid id) where T : class
    {
        var property = typeof(T).GetProperty("Id");
        property?.SetValue(entity, id);
    }
}
