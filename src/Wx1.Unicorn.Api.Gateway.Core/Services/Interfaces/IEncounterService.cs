using Wx1.Unicorn.Api.Contracts.Dtos.Gateway;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Gateway.Core.Services.Interfaces
{
    public interface IEncounterService
    {
        Task<ResultModel<IEnumerable<EncounterGwDto>>> GetByRelationId(Guid relationId);
    }
}
