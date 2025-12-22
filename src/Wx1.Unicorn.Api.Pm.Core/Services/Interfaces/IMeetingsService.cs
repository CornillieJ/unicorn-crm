using Wx1.Unicorn.Api.Pm.Core.Entities;
using Wx1.Unicorn.Api.Shared.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Pm.Core.Services.Interfaces
{
    public interface IMeetingsService : IHasCrud<Meeting>
    {
        IMeetingRoomService Rooms { get; }
        Task<ResultModel<IEnumerable<Meeting>>> GetByTypeId(Guid meetingTypeId);
        Task<ResultModel<IEnumerable<Meeting>>> GetBySecurityLevelId(Guid securityLevelId);
        Task<ResultModel<IEnumerable<Meeting>>> GetByProjectId(Guid projectId);
        Task<ResultModel<IEnumerable<Meeting>>> GetByRoomId(Guid roomId);
        Task<ResultModel<IEnumerable<Meeting>>> GetByEventId(Guid eventId);
        Task<ResultModel<IEnumerable<Meeting>>> GetByDate(DateTime date);
    }
}
