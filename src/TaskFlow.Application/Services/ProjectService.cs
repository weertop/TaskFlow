using AutoMapper;
using TaskFlow.Application.DTOs;
using TaskFlow.Application.Interfaces;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Exceptions;

namespace TaskFlow.Application.Services;

/// <summary>
/// Servicio de proyectos: contiene la logica de negocio relacionada con proyectos.
/// 
/// PATRONES USADOS:
/// - Repository Pattern: acceso a datos abstracto
/// - AutoMapper: conversion Entity <-> DTO
/// - Guard Clause: validaciones tempranas que evitan anidamiento profundo
/// </summary>
public class ProjectService : IProjectService
{
    private readonly IRepository<Project> _projectRepository;
    private readonly IMapper _mapper;

    public ProjectService(IRepository<Project> projectRepository, IMapper mapper)
    {
        _projectRepository = projectRepository;
        _mapper = mapper;
    }

    public async Task<PagedResponse<ProjectDto>> GetAllAsync(int page = 1, int pageSize = 10)
    {
        // Solo proyectos activos (soft delete)
        // Include Owner para obtener el username sin N+1 queries
        var (items, totalCount) = await _projectRepository.GetPagedAsync(
            page, pageSize,
            filter: p => p.IsActive,
            orderBy: q => q.OrderByDescending(p => p.CreatedAt),
            includes: [p => p.Owner, p => p.Tasks]);

        var dtos = _mapper.Map<List<ProjectDto>>(items);
        return new PagedResponse<ProjectDto>(dtos, totalCount, page, pageSize);
    }

    public async Task<ProjectDto> GetByIdAsync(Guid id)
    {
        var project = await _projectRepository.GetByIdAsync(id, p => p.Owner, p => p.Tasks)
            ?? throw new NotFoundException(nameof(Project), id);

        if (!project.IsActive)
            throw new NotFoundException(nameof(Project), id);

        return _mapper.Map<ProjectDto>(project);
    }

    public async Task<ProjectDto> CreateAsync(CreateProjectDto dto, Guid ownerId)
    {
        var project = new Project(dto.Name, dto.Description, ownerId);
        await _projectRepository.AddAsync(project);

        // Recargar con relaciones para devolver datos completos
        var created = await _projectRepository.GetByIdAsync(project.Id, p => p.Owner, p => p.Tasks);
        return _mapper.Map<ProjectDto>(created!);
    }

    public async Task<ProjectDto> UpdateAsync(Guid id, UpdateProjectDto dto)
    {
        var project = await _projectRepository.GetByIdAsync(id, p => p.Owner, p => p.Tasks)
            ?? throw new NotFoundException(nameof(Project), id);

        project.Update(dto.Name, dto.Description);
        await _projectRepository.UpdateAsync(project);

        return _mapper.Map<ProjectDto>(project);
    }

    public async Task DeleteAsync(Guid id)
    {
        var project = await _projectRepository.GetByIdAsync(id)
            ?? throw new NotFoundException(nameof(Project), id);

        // Soft delete: no borramos fisicamente, solo desactivamos
        project.Deactivate();
        await _projectRepository.UpdateAsync(project);
    }
}
