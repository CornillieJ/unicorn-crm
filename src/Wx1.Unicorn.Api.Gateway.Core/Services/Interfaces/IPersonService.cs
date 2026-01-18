using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wx1.Unicorn.Api.Contracts.Dtos.Pm;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Gateway.Core.Services.Interfaces
{
    public interface IPersonService
    {
        Task<ResultModel<IEnumerable<ProjectDto>>> GetProjectsByPersonId(Guid personId);
        Task<ResultModel<IEnumerable<MeetingDto>>> GetMeetingsByPersonId(Guid personId);
        Task<ResultModel<IEnumerable<EventDto>>> GetEventsByPersonId(Guid personId);

    }
}
