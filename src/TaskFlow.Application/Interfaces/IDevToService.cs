using TaskFlow.Application.DTOs;

namespace TaskFlow.Application.Interfaces;

/// <summary>
/// Interfaz para consumir la API de Dev.to.
/// Separada en interfaz para:
/// 1. Inversion de dependencias: el controlador depende de IDevToService, no de la implementacion
/// 2. Testabilidad: se puede mockear en pruebas unitarias
/// 3. Cambio de proveedor: si cambiaramos a Medium API, solo cambia la implementacion
/// </summary>
public interface IDevToService
{
    /// <summary>Obtiene los articulos mas recientes de programacion</summary>
    Task<List<DevToArticleDto>> GetLatestArticlesAsync(string tag = "programming", int count = 5);

    /// <summary>Obtiene articulos de una etiqueta especifica</summary>
    Task<List<DevToArticleDto>> GetArticlesByTagAsync(string tag, int count = 5);
}
