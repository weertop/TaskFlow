# 🚀 TaskFlow — Guía del Estudiante v2

**Proyecto Educativo de Desarrollo Full-Stack Profesional**

> **Stack:** Angular 17+ / .NET 8 Web API / Entity Framework Core / SQL Server / Docker  
> **Versión:** 2.0.0  
> **Commit:** `TaskFlow_upgrade_1`

---

## 📑 Índice

1. [Visión General del Proyecto](#1-visión-general-del-proyecto)
2. [Arquitectura: Por Qué Clean Architecture](#2-arquitectura-por-qué-clean-architecture)
3. [Backend: Capa por Capa](#3-backend-capa-por-capa)
   - 3.1 Domain
   - 3.2 Application
   - 3.3 Infrastructure
   - 3.4 API
4. [Frontend: Módulo por Módulo](#4-frontend-módulo-por-módulo)
   - 4.1 Estructura
   - 4.2 Angular Material
   - 4.3 Signals
   - 4.4 Lazy Loading
5. [Flujo Completo End-to-End](#5-flujo-completo-end-to-end)
6. [Seguridad](#6-seguridad)
7. [Base de Datos: Modelo y Migraciones](#7-base-de-datos-modelo-y-migraciones)
8. [Clean Code: Principios Aplicados](#8-clean-code-principios-aplicados)
9. [Nuevas Features v2 — Conceptos Avanzados](#9-nuevas-features-v2--conceptos-avanzados)
   - 9.1 Rate Limiting
   - 9.2 Debounced Search
   - 9.3 Memory Leaks (takeUntilDestroyed)
   - 9.4 Circuit Breaker (Polly)
   - 9.5 Health Checks
   - 9.6 Response Compression
   - 9.7 Resolvers
   - 9.8 Caché en Memoria
   - 9.9 API Externa (BFF Pattern)
   - 9.10 Docker
10. [Cómo Ejecutar el Proyecto](#10-cómo-ejecutar-el-proyecto)
11. [Errores Comunes](#11-errores-comunes)
12. [Próximos Pasos](#12-próximos-pasos)

---

## 1. Visión General del Proyecto

TaskFlow es un sistema de gestión de tareas empresarial (mini-Jira) diseñado como proyecto educativo.

**Cubre:**
- Backend: .NET 8 Web API con Clean Architecture (4 capas)
- Frontend: Angular 17+ Standalone Components + Angular Material
- Base de datos: SQL Server + Entity Framework Core
- Autenticación: JWT (JSON Web Tokens) + BCrypt
- Infraestructura: Docker + docker-compose
- Buenas prácticas: SOLID, DRY, Repository Pattern, Dependency Injection

El proyecto está **completamente comentado en español** para entender no solo QUÉ hace cada línea, sino **POR QUÉ** se tomó esa decisión.

---

## 2. Arquitectura: Por Qué Clean Architecture

```text
Domain (Entidades, Enums, Excepciones)
   ↑  NO depende de nadie
Application (DTOs, Interfaces, Servicios, Validadores)
   ↑  Depende SOLO de Domain
Infrastructure (DbContext, Repositorios, JWT, External APIs)
   ↑  Depende de Application y Domain
API (Controladores, Middleware, Program.cs)
   ↑  Capa más externa
```

### ¿Por qué esta estructura?

| Principio | Beneficio |
|-----------|-----------|
| **Separación de responsabilidades** | Domain no sabe de EF Core ni de Angular |
| **Dependencias hacia adentro** | Cambiar la BD no toca la lógica de negocio |
| **Testabilidad** | Cada capa se prueba de forma aislada |
| **Mantenibilidad** | Sabes exactamente dónde está cada cosa |

---

## 3. Backend: Capa por Capa

### 3.1 Domain (`TaskFlow.Domain`)

**Archivos:** `User.cs`, `Project.cs`, `TaskItem.cs`, enums, excepciones.

**Decisiones clave:**

- **Setters privados (`{ get; private set; }`)**: Encapsulación. El estado solo se modifica mediante métodos de la entidad (`ChangeStatus`, `AssignTo`). Esto evita bugs donde otra parte del código modifica la entidad incorrectamente.
- **GUIDs como PK**: No enumerables. Seguridad básica.
- **Soft Delete (`IsActive`)**: Preserva integridad referencial. Reversible.

### 3.2 Application (`TaskFlow.Application`)

**Archivos:** DTOs, interfaces, servicios, validadores, AutoMapper.

**¿Por qué DTOs y no exponer entidades directamente?**

- No expones campos sensibles (`PasswordHash`, `IsActive`)
- Evitas referencias circulares al serializar JSON
- Adaptas datos al consumidor sin modificar entidades
- El frontend recibe solo lo que necesita

**¿Por qué FluentValidation y no DataAnnotations?**

- Reglas en clases separadas (no contamina entidades)
- Soporta reglas complejas (password matching)
- Mensajes personalizables
- Totalmente testeable

### 3.3 Infrastructure (`TaskFlow.Infrastructure`)

**Archivos:** `AppDbContext`, configuraciones Fluent API, `Repository.cs`, `JwtTokenGenerator.cs`, `DevToApiClient.cs`.

**¿Por qué Fluent API y no DataAnnotations?**

- Entidades permanecen limpias (POCO)
- Separas dominio de persistencia
- Comportamientos complejos: `DeleteBehavior.Restrict`, `HasQueryFilter`, índices compuestos

**Repository Pattern:**

- Abstrae EF Core → cambiar a Dapper/Mongo solo modifica el repositorio
- Centraliza consultas comunes (`GetById`, `GetPaged`, `Count`)
- Facilita testing (mockeas `IRepository<T>`)

### 3.4 API (`TaskFlow.Api`)

**Archivos:** Controllers, Middleware, Extensions, `Program.cs`.

**Pipeline de Middleware (orden crítico):**

```text
Request → ExceptionHandling → RateLimiter → Compression → CORS → Auth → Controllers → Response
```

---

## 4. Frontend: Módulo por Módulo

### 4.1 Estructura

```text
core/        → Servicios singleton, guards, interceptores, resolvers
shared/      → Componentes, pipes, skeleton loaders
features/    → Módulos lazy-loaded (auth, projects, tasks, dashboard)
models/      → Interfaces TypeScript
services/    → Servicios HTTP
```

### 4.2 Angular Material (NUEVO v2)

| Antes | Ahora (Material) |
|-------|------------------|
| `<div>` + CSS | `<mat-card>` |
| `<table>` | `<mat-table>` |
| `<select>` | `<mat-select>` + `<mat-form-field>` |
| `<input>` | `<mat-form-field>` + `matInput` |
| Navbar CSS | `<mat-toolbar>` + `<mat-sidenav>` |
| Botón `<button>` | `<mat-raised-button>` |
| Spinner casero | `<mat-spinner>` |
| Badges CSS | `<mat-chip>` |
| Notificaciones | `<mat-snack-bar>` |
| Date picker | `<mat-datepicker>` |

### 4.3 Signals (NUEVO v2)

Angular 16+ introduce **Signals** — reactividad fina sin RxJS:

```typescript
// Antes: BehaviorSubject + async pipe
private projectsSubject = new BehaviorSubject<Project[]>([]);
projects$ = this.projectsSubject.asObservable();

// Ahora: Signals
projects = signal<Project[]>([]);
// En template: {{ projects() }}
```

**Ventajas:** Menos boilerplate, mejor rendimiento (glitch-free), más simple.

### 4.4 Lazy Loading

Cada feature se carga bajo demanda:

```typescript
loadComponent: () => import('./dashboard.component').then(m => m.DashboardComponent)
```

El bundle inicial es pequeño. El código se descarga solo cuando se navega a la ruta.

---

## 5. Flujo Completo End-to-End

### Ejemplo: Crear una tarea

```text
[Angular]
1. Usuario llena formulario → TaskFormComponent.onSubmit()
2. TaskService.create(dto) → HttpClient.post(url, dto)
3. authInterceptor agrega: Authorization: Bearer {token}

[RED - HTTPS]
4. Petición viaja al servidor

[ASP.NET Pipeline]
5. ExceptionHandling → RateLimiter → Compression → CORS → Auth
6. JWT validado: firma, expiración, claims extraídos
7. TasksController.Create() recibe CreateTaskItemDto

[Application]
8. FluentValidation ejecuta CreateTaskItemDtoValidator
9. TaskItemService.CreateAsync():
   - Verifica que el proyecto existe
   - Crea TaskItem (entidad de dominio)
   - Guarda via IRepository<TaskItem>.AddAsync()

[Infrastructure]
10. Repository.AddAsync() → DbSet.AddAsync() → SaveChangesAsync()
11. EF Core genera: INSERT INTO TaskItems (...) VALUES (...)
12. SQL Server ejecuta el INSERT

[Respuesta]
13. AutoMapper: TaskItem → TaskItemDto
14. Controller devuelve CreatedAtAction(result)
15. JSON viaja de vuelta al frontend
```

---

## 6. Seguridad

| Mecanismo | Qué protege |
|-----------|-------------|
| **JWT** | Autenticación stateless, escalable horizontalmente |
| **BCrypt** | Contraseñas nunca en texto plano, salt automático |
| **CORS** | Solo permite peticiones desde el frontend autorizado |
| **SQL Injection** | Prevenido por EF Core (consultas parametrizadas) |
| **DTOs** | No se exponen campos sensibles (`PasswordHash`) |
| **Rate Limiting** | Previene fuerza bruta en login/register (NUEVO v2) |
| **Exception Middleware** | 500 no muestran detalles internos en producción |
| **Docker** | Usuario no-root en contenedores (NUEVO v2) |

---

## 7. Base de Datos: Modelo y Migraciones

### Diagrama de tablas

```text
Users (1) ──< Projects (N)     [Owner]
Users (1) ──< TaskItems (N)    [AssignedTo]
Projects (1) ──< TaskItems (N) [belongs to]
```

### Migraciones (NUEVO v2)

Ahora usamos migraciones de EF Core reales en lugar de `EnsureCreated()`.

```bash
# Aplicar migraciones
cd src/TaskFlow.Api
dotnet ef database update

# O con scripts SQL independientes
sqlcmd -S localhost -U sa -P 'password' -i database/sql/001_create_database.sql
sqlcmd -S localhost -U sa -P 'password' -i database/sql/002_initial_schema.sql
sqlcmd -S localhost -U sa -P 'password' -i database/sql/003_seed_data.sql
```

**Ventajas de migraciones sobre EnsureCreated:**
- Versionado (sabes qué esquema está aplicado)
- Rollback posible (`dotnet ef database update PreviousMigration`)
- Seguro en producción (no recrea la BD si ya existe)

### Decisiones de diseño

| Decisión | Razón |
|----------|-------|
| GUIDs como PK | No predecibles, útiles en sistemas distribuidos |
| Enums como string | Legibles en BD (`SELECT * FROM Tasks` muestra "High" no 3) |
| DeleteBehavior Cascade | Borrar proyecto → borrar sus tareas |
| DeleteBehavior SetNull | Borrar usuario → desasigna tareas (no las borra) |
| HasQueryFilter | Soft delete: automáticamente filtra `IsActive = 1` |

---

## 8. Clean Code: Principios Aplicados

### Nombres Significativos

- Clases: `AuthService`, `ProjectService` (sustantivo + propósito)
- Métodos: `RegisterAsync`, `GetByIdAsync`, `ChangeStatus` (verbo + contexto)
- Variables: `pendingTasks`, `totalCount` (descriptivas)
- Rutas: `/api/auth/login`, `/api/projects/{id}` (semánticas)

### Funciones Pequeñas

Cada método hace UNA sola cosa:
- `CreateAsync`: valida + crea + guarda (no envía emails)
- `GetByIdAsync`: busca + mapea + retorna

### DRY

- `PagedResponse<T>` genérico para todas las entidades
- `Repository<T>` genérico para todas las entidades
- `ServiceExtensions`: configuración centralizada

### SOLID

| Letra | Ejemplo en el proyecto |
|-------|------------------------|
| **S** | `AuthService` no sabe de proyectos |
| **O** | Agregas validadores sin modificar servicios |
| **L** | `Repository<Project>` y `Repository<TaskItem>` son intercambiables |
| **I** | Interfaces pequeñas: `IAuthService` (2 métodos), `IProjectService` (5) |
| **D** | Controladores dependen de `IAuthService`, no de `AuthService` |

---

## 9. Nuevas Features v2 — Conceptos Avanzados

### 9.1 Rate Limiting

**Problema:** Un atacante puede intentar miles de contraseñas por segundo (fuerza bruta).

**Solución:** Rate limiting por IP.

```csharp
// 5 intentos de login por minuto
options.AddFixedWindowLimiter("AuthPolicy", config => {
    config.PermitLimit = 5;
    config.Window = TimeSpan.FromMinutes(1);
});
```

Si se excede → **429 Too Many Requests**.  
El atacante necesitaría miles de IPs para probar contraseñas.

### 9.2 Debounced Search (N+1 HTTP Calls)

**Problema:** El usuario escribe rápido en un filtro. Sin debounce, cada pulsación dispara una llamada HTTP. Si escribe "proyecto" → 8 llamadas al backend.

**Solución:** `debounceTime(300)` en RxJS:

```typescript
this.filterSubject.pipe(
  debounceTime(300),           // Espera 300ms de inactividad
  distinctUntilChanged(),       // Solo si el valor realmente cambió
  takeUntilDestroyed(this.destroyRef) // Previene memory leak
).subscribe(() => this.loadTasks());
```

**Resultado:** 1 llamada al backend en lugar de 8 ("proyecto" ya terminó de escribir).

### 9.3 Memory Leaks — takeUntilDestroyed

**Problema clásico en Angular:** Una suscripción a un Observable no se limpia cuando el componente se destruye.

```typescript
// ❌ MAL: Si el componente se destruye, esta suscripción sigue viva
this.taskService.getAll().subscribe(data => this.tasks = data);

// ✅ BIEN: takeUntilDestroyed cancela la suscripción al destruir
this.taskService.getAll()
  .pipe(takeUntilDestroyed(this.destroyRef))
  .subscribe(data => this.tasks.set(data));

// ✅ MEJOR: Async pipe en template (Angular maneja la suscripción)
// template: *ngFor="let task of tasks$ | async"
```

**¿Por qué importa?** En un SPA, los componentes se crean/destruyen constantemente. Suscripciones sin limpiar → acumulación de callbacks → fuga de memoria → aplicación lenta.

### 9.4 Circuit Breaker (Polly)

**Problema:** Si la API de Dev.to está caída, cada petición del dashboard falla. El sistema sigue intentando, consumiendo recursos.

**Solución:** Circuit Breaker con Polly.

```text
[Circuito Cerrado] → 3 fallos consecutivos → [Circuito Abierto]
                                                    ↓ (30 segundos)
                                            [Semi-Abierto]
                                                    ↓
                                    ¿Prueba exitosa? → Sí → [Cerrado]
                                                      No → [Abierto otra vez]
```

**Beneficio:** Si Dev.to falla, dejamos de llamarlo por 30s. El dashboard sigue funcionando (muestra "Sin artículos").

### 9.5 Health Checks

**Endpoint:** `GET /health`

```json
{
  "status": "Healthy",
  "checks": {
    "sqlserver": { "status": "Healthy" },
    "self": { "status": "Healthy" }
  }
}
```

**Usos:**
- **Kubernetes:** liveness/readiness probes
- **Load Balancers:** dejar de enviar tráfico a instancias unhealthy
- **Docker:** `HEALTHCHECK` en el Dockerfile reinicia el contenedor si falla

### 9.6 Response Compression

**Problema:** Respuestas JSON sin comprimir pueden ser grandes.

**Solución:** Brotli + GZip middleware.

- Respuesta sin comprimir: ~50KB
- Con GZip: ~12KB (76% menos)
- Con Brotli: ~9KB (82% menos)

La compresión se aplica automáticamente a `application/json` y `application/xml`.

### 9.7 Resolvers

**Problema:** Al navegar a `/projects/123`, el componente se monta, muestra spinner, carga datos.

**Solución:** `project.resolver.ts` carga los datos ANTES de navegar.

```typescript
// Sin resolver: flash de spinner
// Con resolver: datos disponibles al renderizar
{
  path: ':id',
  component: ProjectDetailComponent,
  resolve: { project: projectResolver }
}
```

### 9.8 Caché en Memoria

**Problema:** El dashboard recalcula métricas en cada carga (COUNT, GROUP BY en BD).

**Solución:** `IMemoryCache` con expiración.

```csharp
// Cache keys centralizadas (CacheKeys.cs)
public const string DashboardStats = "dashboard_stats";

// El cache expira cada 2 minutos
// Si 50 usuarios ven el dashboard en 2 min = 1 consulta a BD, no 50
```

### 9.9 API Externa (BFF Pattern)

**Problema:** Consumir Dev.to API directamente desde Angular expone la API key y mezcla dominios.

**Solución:** Backend For Frontend.

```text
[Angular] → GET /api/devto/articles → [.NET API] → GET https://dev.to/api/articles
             ↑ BFF cachea y limpia     ↑ Polly retry + circuit breaker
```

El frontend solo ve `/api/devto`. La API externa está aislada.

### 9.10 Docker

```bash
# Levantar todo el stack
docker-compose up -d

# Servicios:
# - SQL Server en :1433
# - API en :5098
# - Frontend en :4200
```

**Multi-stage builds:** La imagen final del backend pesa ~100MB (sin SDK).

---

## 10. Cómo Ejecutar el Proyecto

### Prerrequisitos

- .NET 8 SDK
- Node.js 18+
- SQL Server (local o Docker)
- Angular CLI: `npm install -g @angular/cli`

### Opción A: Docker (recomendado)

```bash
cd TaskFlow
docker-compose up -d
# Frontend: http://localhost:4200
# API: http://localhost:5098
# Swagger: http://localhost:5098/swagger
```

### Opción B: Desarrollo local

```bash
# 1. SQL Server (Docker)
docker run -e "ACCEPT_EULA=Y" -e "SA_PASSWORD=TaskFlow2024!" -p 1433:1433 -d mcr.microsoft.com/mssql/server:2022-latest

# 2. Aplicar migraciones
cd src/TaskFlow.Api
dotnet ef database update

# 3. Backend
dotnet run

# 4. Frontend (otra terminal)
cd taskflow-ui
npm install
ng serve
```

### Credenciales de prueba

Registra un nuevo usuario desde la UI o Swagger (`POST /api/auth/register`).  
Las credenciales seed requieren hash BCrypt real (se genera al registrarse).

---

## 11. Errores Comunes

| Error | Causa | Solución |
|-------|-------|----------|
| "Cannot connect to database" | SQL Server no está corriendo | Verifica Docker o connection string |
| "CORS policy blocked" | Origen no permitido | Revisa `Cors:AllowedOrigins` en appsettings.json |
| "401 Unauthorized" | Token expirado o no enviado | Re-login, verifica authInterceptor |
| "429 Too Many Requests" | Rate limit excedido | Espera 1 minuto |
| "Cannot find module @angular/material" | No ejecutaste `npm install` | `cd taskflow-ui && npm install` |
| "dotnet not found" | .NET SDK no instalado | https://dotnet.microsoft.com/download |
| N+1 queries | Falta `.Include()` en consultas | Agrega includes en el repositorio |

---

## 12. Próximos Pasos

Una vez que entiendas este proyecto:

1. **Pruebas:** xUnit + Moq (backend), Jasmine + Karma (frontend)
2. **Seguridad avanzada:** Refresh tokens, HTTPS enforcement, rate limiting por usuario
3. **Más features:** Comentarios en tareas, notificaciones email, adjuntos
4. **CQRS:** Separa comandos de consultas con MediatR
5. **Eventos de dominio:** Reaccionar a cambios (tarea completada → notificar)
6. **CI/CD:** GitHub Actions para build, test y deploy automático
7. **Observabilidad:** Application Insights, Prometheus + Grafana

---

## 📚 Conclusión

Este proyecto fue diseñado para que un estudiante pueda ver cómo se estructura un proyecto profesional real, entendiendo no solo el código sino las **decisiones** detrás de él.

**La clave no es memorizar el código, sino entender los POR QUÉS:**
- ¿Por qué separar en capas?
- ¿Por qué interfaces?
- ¿Por qué JWT y no cookies?
- ¿Por qué DTOs y no exponer entidades?
- ¿Por qué rate limiting?
- ¿Por qué debounce?
- ¿Por qué circuit breaker?

Si entiendes los por qués, puedes aplicar estos patrones en **cualquier proyecto, con cualquier lenguaje o framework.**

---

> **TaskFlow v2.0.0** — *Happy coding!* 🚀
