using Wx1.Unicorn.Api.Contracts.Dtos.Pm;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Blazor.Services.Api.Interfaces;

public interface IPMApiService
{
    Task<ResultModel<List<EventDto>>> GetAllEventsAsync();
    Task<ResultModel<EventDto>> GetEventAsync(Guid eventId);
    Task<ResultModel<List<MeetingDto>>> GetMeetingsByEventAsync(Guid eventId);
    Task<ResultModel<MeetingDto>> GetMeetingAsync(Guid meetingId);
    Task<ResultModel<ProjectDto>> GetProjectAsync(Guid projectId);
    Task<ResultModel<List<ProjectDto>>> GetAllProjectsAsync(); 
    Task<ResultModel<List<MeetingDto>>> GetAllMeetingsAsync();
}
