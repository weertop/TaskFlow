namespace TaskFlow.Infrastructure.Caching;

/// <summary>
/// Constantes para claves de cache.
/// 
/// PROPOSITO: Centralizar las claves de cache evita typos y duplicidad.
/// Usar constantes en lugar de strings hardcodeados:
/// - Si cambia "dashboard_stats" a "dashboard_v2_stats", solo se modifica aqui
/// - Evita errores de escritura que causarian cache misses
/// </summary>
public static class CacheKeys
{
    /// <summary>Clave para los datos del dashboard (expira cada 2 minutos)</summary>
    public const string DashboardStats = "dashboard_stats";

    /// <summary>Clave para los articulos de Dev.to (expira cada 30 minutos)</summary>
    public const string DevToArticles = "devto_articles_{0}"; // {0} = tag
}
