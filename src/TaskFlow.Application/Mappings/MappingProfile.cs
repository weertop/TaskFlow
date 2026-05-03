using AutoMapper;
using TaskFlow.Application.DTOs;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Application.Mappings;

/// <summary>
/// Configuracion centralizada de AutoMapper.
/// 
/// AutoMapper evita escribir codigo repetitivo de mapeo (entity -> dto, dto -> entity).
/// Las reglas se definen una vez aqui y se reutilizan en todos los servicios.
/// Para casos complejos (ej: TasksCount), usamos .ForMember() con expresiones personalizadas.
/// </summary>
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Mapeo de Project -> ProjectDto
        // TasksCount es calculado: cuenta las tareas activas del proyecto
        CreateMap<Project, ProjectDto>()
            .ForMember(dest => dest.OwnerUsername,
                       opt => opt.MapFrom(src => src.Owner.Username))
            .ForMember(dest => dest.TasksCount,
                       opt => opt.MapFrom(src => src.Tasks.Count(t => t.Project != null)));

        // Mapeo de TaskItem -> TaskItemDto
        // ProjectName y AssignedToUsername vienen de las relaciones de navegacion
        CreateMap<TaskItem, TaskItemDto>()
            .ForMember(dest => dest.ProjectName,
                       opt => opt.MapFrom(src => src.Project.Name))
            .ForMember(dest => dest.AssignedToUsername,
                       opt => opt.MapFrom(src => src.AssignedTo != null ? src.AssignedTo.Username : null))
            .ForMember(dest => dest.Priority,
                       opt => opt.MapFrom(src => src.Priority.ToString()))
            .ForMember(dest => dest.Status,
                       opt => opt.MapFrom(src => src.Status.ToString()));
    }
}
