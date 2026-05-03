namespace TaskFlow.Application.DTOs;

/// <summary>
/// DTOs para la API de Dev.to.
/// 
/// Dev.to es una plataforma de blogging para desarrolladores.
/// Su API es gratuita, no requiere autenticacion para lecturas publicas.
/// Documentacion: https://developers.forem.com/api
/// 
/// DECISION: Mapeamos solo los campos que usamos en el frontend.
/// La API de Dev.to devuelve mas campos (user, organization, etc.)
/// pero solo necesitamos titulo, url, fecha y tags.
/// Esto reduce el tamano de los DTOs y el trafico de red.
/// </summary>

/// <summary>Articulo de Dev.to simplificado para mostrar en el dashboard</summary>
public record DevToArticleDto(
    string Title,
    string Url,
    string Description,
    DateTime PublishedAt,
    string[] Tags,
    int Reactions,
    int Comments
);

/// <summary>Respuesta de la API de Dev.to (solo campos que usamos)</summary>
public record DevToArticleResponse(
    string Title,
    string Url,
    string Description,
    DateTime Published_at,
    string[] Tag_List,
    int Positive_Reactions_Count,
    int Comments_Count
);
