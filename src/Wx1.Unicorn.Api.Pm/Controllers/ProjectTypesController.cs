using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Contracts.Dtos.Pm;
using Wx1.Unicorn.Api.Pm.Controllers.Base;
using Wx1.Unicorn.Api.Pm.Core.Entities;
using Wx1.Unicorn.Api.Pm.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Extensions;

namespace Wx1.Unicorn.Api.Pm.Controllers;

public class ProjectTypesController : CrudController<ProjectType, ProjectTypeDto, IProjectTypesService>
{
    private readonly IProjectsService _projectsService;

    public ProjectTypesController(
        IProjectsService projectsService,
        IMapper mapper
    )
        : base(projectsService.Types, mapper)
    {
        _projectsService = projectsService;
    }

    [HttpGet("{id:guid}/Projects")]
    public async Task<IActionResult> GetProjectsWithType(Guid id)
    {
        var typeResult = await _projectsService.Types.GetByIdAsync(id);
        if (!typeResult.IsSuccess)
            return typeResult.ToActionResult(this, null);
        var projectIds = typeResult.Data.Projects?.Select(p => p.Id)??[];
        
        var result = await _projectsService.GetByIdsAsync(projectIds);
        return result.ToActionResult(
            this,
            p =>
                Ok(Mapper.Map<IEnumerable<Project>, IEnumerable<ProjectDto>>(p))
        );
    }
}
