using Wx1.Unicorn.Api.Contracts.Dtos.Pm;
using Wx1.Unicorn.Api.Gateway.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Gateway.Core.Services.Interfaces
{
    public interface IMeetingService
    {
        Task<ResultModel<IEnumerable<MeetingDto>>> GetMeetingsInDepartment(
            DepartmentRequestModel department
        );
        Task<ResultModel<IEnumerable<MeetingDto>>> GetHostedMeetings(Guid countryId);
    }
}
