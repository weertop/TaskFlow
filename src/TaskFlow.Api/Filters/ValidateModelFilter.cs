using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace TaskFlow.Api.Filters;

/// <summary>
/// Filtro de accion para validar el ModelState antes de entrar al controlador.
/// 
/// PROPOSITO: Evitar que cada accion del controlador tenga que verificar
/// if (!ModelState.IsValid) return BadRequest(ModelState);
/// 
/// ALTERNATIVA: El atributo [ApiController] ya hace esto por defecto,
/// pero este filtro permite personalizar la respuesta de validacion.
/// Se deja como ejemplo educativo de Action Filters.
/// </summary>
public class ValidateModelFilter : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        if (!context.ModelState.IsValid)
        {
            var errors = context.ModelState
                .Where(e => e.Value!.Errors.Count > 0)
                .SelectMany(e => e.Value!.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();

            context.Result = new BadRequestObjectResult(new
            {
                error = "Error de validacion",
                details = errors
            });
        }

        base.OnActionExecuting(context);
    }
}
