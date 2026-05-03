# ============================================================================
# Dockerfile - TaskFlow API (Backend .NET 8)
# ============================================================================
#
# Multi-stage build para optimizar el tamano de la imagen final.
#
# ETAPAS:
# 1. build: compila la aplicacion (imagen grande con SDK)
# 2. runtime: solo lo necesario para ejecutar (imagen ligera)
#
# VENTAJAS:
# - Imagen final mas pequena (~100MB vs ~700MB)
# - No incluye el SDK en produccion (seguridad)
# - Las capas se cachean (builds mas rapidos)
# ============================================================================

# ── Etapa 1: Build ──
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copiar archivos de proyecto primero (aprovechar cache de capas)
COPY src/TaskFlow.Domain/TaskFlow.Domain.csproj src/TaskFlow.Domain/
COPY src/TaskFlow.Application/TaskFlow.Application.csproj src/TaskFlow.Application/
COPY src/TaskFlow.Infrastructure/TaskFlow.Infrastructure.csproj src/TaskFlow.Infrastructure/
COPY src/TaskFlow.Api/TaskFlow.Api.csproj src/TaskFlow.Api/

# Restaurar paquetes (esta capa se cachea si los csproj no cambian)
RUN dotnet restore src/TaskFlow.Api/TaskFlow.Api.csproj

# Copiar todo el codigo fuente y compilar
COPY src/ src/
RUN dotnet publish src/TaskFlow.Api/TaskFlow.Api.csproj -c Release -o /app/publish --no-restore

# ── Etapa 2: Runtime ──
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

# Crear usuario no-root (seguridad: el contenedor no corre como root)
RUN adduser --disabled-password --gecos "" appuser && chown -R appuser /app
USER appuser

# Copiar solo los binarios compilados
COPY --from=build /app/publish .

# Exponer el puerto de la API
EXPOSE 8080

# Configurar variables de entorno por defecto
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

# Health check: verifica que la API responda
HEALTHCHECK --interval=30s --timeout=5s --start-period=10s --retries=3 \
    CMD curl --fail http://localhost:8080/health || exit 1

ENTRYPOINT ["dotnet", "TaskFlow.Api.dll"]
