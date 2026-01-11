using Wx1.Unicorn.Api.Contracts.Dtos.Pm;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces
{
    public interface IEventService
    {
        Task<ResultModel<ProjectDto>> GetProjectByEventId(Guid id);
    }
}
