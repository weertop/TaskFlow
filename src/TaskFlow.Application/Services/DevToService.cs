using TaskFlow.Application.DTOs;
using TaskFlow.Application.Interfaces;

namespace TaskFlow.Application.Services;

/// <summary>
/// Servicio que consume la API de Dev.to para obtener articulos de programacion.
/// 
/// PATRONES DEMOSTRADOS:
/// - HttpClient inyectado (IHttpClientFactory): evita agotamiento de sockets
/// - Mapeo de respuestas externas a DTOs internos
/// - Fallback graceful: si la API externa falla, devuelve lista vacia (no crashea)
/// - Resiliencia con Polly (configurada en ServiceExtensions)
/// </summary>
public class DevToService : IDevToService
{
    private readonly IHttpClientFactory _httpClientFactory;

    public DevToService(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public async Task<List<DevToArticleDto>> GetLatestArticlesAsync(string tag = "programming", int count = 5)
    {
        return await GetArticlesByTagAsync(tag, count);
    }

    public async Task<List<DevToArticleDto>> GetArticlesByTagAsync(string tag, int count = 5)
    {
        try
        {
            var client = _httpClientFactory.CreateClient("DevToApi");

            // Endpoint: GET /articles?tag=dotnet&per_page=5
            var response = await client.GetAsync($"articles?tag={tag}&per_page={count}");

            // Si la API falla, devolvemos lista vacia (no crasheamos)
            // { } else { } catch { }: El frontend muestra "Sin articulos disponibles"
            if (!response.IsSuccessStatusCode)
            {
                return new List<DevToArticleDto>();
            }

            var articles = await response.Content.ReadFromJsonAsync<List<DevToArticleResponse>>();

            if (articles == null)
                return new List<DevToArticleDto>();

            // Mapear respuesta externa a DTO interno
            // Esto aisla al frontend de cambios en la API externa
            return articles.Select(a => new DevToArticleDto(
                a.Title,
                a.Url,
                a.Description ?? "Sin descripcion",
                a.Published_at,
                a.Tag_List ?? Array.Empty<string>(),
                a.Positive_Reactions_Count,
                a.Comments_Count
            )).ToList();
        }
        catch (Exception)
        {
            // Si la API externa esta caida, no crasheamos.
            // Devolvemos lista vacia para no interrumpir el dashboard.
            // En produccion: loggear el error con ILogger
            return new List<DevToArticleDto>();
        }
    }
}
