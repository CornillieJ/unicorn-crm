using Wx1.Unicorn.Api.Pm.Core.Entities;
using Wx1.Unicorn.Api.Shared.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Pm.Core.Services.Interfaces
{
    public interface IMeetingsService : IHasCrud<Meeting>
    {
        IMeetingRoomService Rooms { get; }
        IMeetingTypesService Types { get; }
        Task<ResultModel<IEnumerable<Meeting>>> GetByTypeIdAsync(Guid meetingTypeId);
        Task<ResultModel<IEnumerable<Meeting>>> GetBySecurityLevelIdAsync(Guid securityLevelId);
        Task<ResultModel<IEnumerable<Meeting>>> GetByClassificationLevelIdAsync(
            Guid securityLevelId
        );
        Task<ResultModel<IEnumerable<Meeting>>> GetByProjectIdAsync(Guid projectId);
        Task<ResultModel<IEnumerable<Meeting>>> GetByRoomIdAsync(Guid roomId);
        Task<ResultModel<IEnumerable<Meeting>>> GetByEventIdAsync(Guid eventId);
        Task<ResultModel<IEnumerable<Meeting>>> GetByDateAsync(DateTime date);
    }
}
