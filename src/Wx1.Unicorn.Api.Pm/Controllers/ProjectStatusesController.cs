using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Contracts.Dtos.Pm;
using Wx1.Unicorn.Api.Pm.Controllers.Base;
using Wx1.Unicorn.Api.Pm.Core.Entities;
using Wx1.Unicorn.Api.Pm.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Extensions;

namespace Wx1.Unicorn.Api.Pm.Controllers;

public class ProjectStatusesController : CrudController<ProjectStatus, ProjectStatusDto, IProjectStatusesService>
{
    private readonly IProjectsService _projectsService;

    public ProjectStatusesController(
        IProjectsService projectsService,
        IMapper mapper
    )
        : base(projectsService.Statuses, mapper)
    {
        _projectsService = projectsService;
    }

    [HttpGet("{id:guid}/Projects")]
    public async Task<IActionResult> GetProjectsWithStatus(Guid id)
    {
        var statusResult = await Service.GetByIdAsync(id);
        if (!statusResult.IsSuccess)
            return statusResult.ToActionResult(this, null);
        
        var projectIds = statusResult.Data.Projects?.Select(p => p.Id) ?? [];
        var result = await _projectsService.GetByIdsAsync(projectIds);
        
        return result.ToActionResult(
            this,
            p =>
                Ok(Mapper.Map<IEnumerable<Project>, IEnumerable<ProjectDto>>(p))
        );
    }
}
