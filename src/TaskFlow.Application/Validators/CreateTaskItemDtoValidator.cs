using FluentValidation;
using TaskFlow.Application.DTOs;
using TaskFlow.Domain.Enums;

namespace TaskFlow.Application.Validators;

public class CreateTaskItemDtoValidator : AbstractValidator<CreateTaskItemDto>
{
    public CreateTaskItemDtoValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("El titulo de la tarea es obligatorio")
            .MaximumLength(200).WithMessage("El titulo no puede exceder 200 caracteres");

        RuleFor(x => x.ProjectId)
            .NotEmpty().WithMessage("El proyecto es obligatorio");

        // Validacion de enum: el string recibido debe ser un valor valido del enum
        RuleFor(x => x.Priority)
            .NotEmpty().WithMessage("La prioridad es obligatoria")
            .Must(BeAValidPriority).WithMessage($"La prioridad debe ser: {string.Join(", ", Enum.GetNames<PriorityEnum>())}");
    }

    private static bool BeAValidPriority(string priority)
    {
        return Enum.TryParse<PriorityEnum>(priority, ignoreCase: true, out _);
    }
}
