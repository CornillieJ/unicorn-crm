using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Contracts.Dtos.Pm;
using Wx1.Unicorn.Api.Gateway.Controllers.Base;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;
using Wx1.Unicorn.Api.Gateway.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Extensions;

namespace Wx1.Unicorn.Api.Gateway.Controllers;

public class TopicsController : PassThroughController<TopicDto>
{
    private readonly ITopicsService _topicsService;
    public TopicsController(IApiService apiService, ITopicsService topicsService)
        : base(apiService, "api/topics") 
    {
        _topicsService = topicsService;
    }

    //{id}/Meetings endpoint
    public async Task<IActionResult> GetAllMeetingsWithinTopic(Guid id)
    {
        var result = await _topicsService.GetMeetingsWithinTopicAsync<IEnumerable<MeetingDto>>(EndpointUrl, id);
        return result.ToActionResult(this, x => Ok(x));
    }

    //{id}/Projects endpoint
    public async Task<IActionResult> GetAllProjectsWithinTopic(Guid id)
    {
        var result = await _topicsService.GetProjectsWithinTopicAsync<IEnumerable<ProjectDto>>(EndpointUrl, id);
        return result.ToActionResult(this, x => Ok(x));
    }

    //{id}/Sessions endpoint
    public async Task<IActionResult> GetAllSessionsWithinTopic(Guid id)
    {
        var result = await _topicsService.GetSessionsWithinTopicAsync<IEnumerable<SessionDto>>(EndpointUrl, id);
        return result.ToActionResult(this, x => Ok(x));
    }
}
