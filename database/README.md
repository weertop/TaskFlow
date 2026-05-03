# Database Scripts

Scripts SQL para recrear la base de datos TaskFlow desde cero.

## Orden de ejecucion

Ejecuta los scripts en orden numerico:

```bash
# Con sqlcmd (SQL Server)
sqlcmd -S localhost -U sa -P 'TuPassword123!' -i database/sql/001_create_database.sql
sqlcmd -S localhost -U sa -P 'TuPassword123!' -i database/sql/002_initial_schema.sql
sqlcmd -S localhost -U sa -P 'TuPassword123!' -i database/sql/003_seed_data.sql
sqlcmd -S localhost -U sa -P 'TuPassword123!' -i database/sql/004_stored_procedures.sql
```

O ejecuta el script automatizado:

```bash
# Linux/Mac
bash database/migrate.sh

# Windows PowerShell
.\database\migrate.ps1
```

## Alternativa con Entity Framework

Si prefieres usar migraciones de EF Core:

```bash
cd src/TaskFlow.Api
dotnet ef database update
```

Esto aplicara la migracion `InitialCreate` ubicada en `src/TaskFlow.Infrastructure/Migrations/`.

## Nota sobre contrasenas

Las contrasenas en el seed data usan un hash BCrypt de ejemplo.
Para loguearte por primera vez, **registra un nuevo usuario** via:
- Frontend: http://localhost:4200/auth/register
- Swagger: http://localhost:5098/swagger -> POST /api/auth/register

Esto generara un hash BCrypt real para el nuevo usuario.
