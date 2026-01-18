using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Gateway.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Gateway.Core.Services.Interfaces
{
    public interface IPeopleService
    {
        Task<ResultModel<IEnumerable<PersonDto>>> GetPeopleWithEvent(
            EventRequestModel eventRequestModel
        );
    }
}
