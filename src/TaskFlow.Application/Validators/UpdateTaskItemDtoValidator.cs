using FluentValidation;
using TaskFlow.Application.DTOs;
using TaskFlow.Domain.Enums;

namespace TaskFlow.Application.Validators;

public class UpdateTaskItemDtoValidator : AbstractValidator<UpdateTaskItemDto>
{
    public UpdateTaskItemDtoValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("El titulo es obligatorio")
            .MaximumLength(200);

        RuleFor(x => x.Priority)
            .Must(p => Enum.TryParse<PriorityEnum>(p, ignoreCase: true, out _))
            .When(x => !string.IsNullOrEmpty(x.Priority))
            .WithMessage("Prioridad no valida");

        RuleFor(x => x.Status)
            .Must(s => Enum.TryParse<TaskStatusEnum>(s, ignoreCase: true, out _))
            .When(x => !string.IsNullOrEmpty(x.Status))
            .WithMessage("Estado no valido");
    }
}
