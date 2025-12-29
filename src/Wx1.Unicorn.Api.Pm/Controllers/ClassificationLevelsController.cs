using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Contracts.Dtos.Pm;
using Wx1.Unicorn.Api.Pm.Controllers.Base;
using Wx1.Unicorn.Api.Pm.Core.Entities;
using Wx1.Unicorn.Api.Pm.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Extensions;

namespace Wx1.Unicorn.Api.Pm.Controllers;

public class ClassificationLevelsController
    : CrudController<ClassificationLevel, ClassificationLevelDto, IClassificationLevelsService>
{
    private readonly IProjectsService _projectsService;
    private readonly IMeetingsService _meetingsService;

    public ClassificationLevelsController(
        IProjectsService projectsService,
        IMeetingsService meetingsService,
        IClassificationLevelsService classificationLevelsService,
        IMapper mapper
    )
        : base(classificationLevelsService, mapper)
    {
        _projectsService = projectsService;
        _meetingsService = meetingsService;
    }

    [HttpGet("{id:guid}/Projects")]
    public async Task<IActionResult> GetProjectsWithClassificationLevel(Guid id)
    {
        var result = await _projectsService.GetByClassificationLevelIdAsync(id);
        return result.ToActionResult(
            this,
            p => Ok(Mapper.Map<IEnumerable<Project>, IEnumerable<ProjectDto>>(p))
        );
    }

    [HttpGet("{id:guid}/Meetings")]
    public async Task<IActionResult> GetMeetingsWithClassificationLevel(Guid id)
    {
        var result = await _meetingsService.GetByClassificationLevelIdAsync(id);
        return result.ToActionResult(
            this,
            m => Ok(Mapper.Map<IEnumerable<Meeting>, IEnumerable<MeetingDto>>(m))
        );
    }
}
