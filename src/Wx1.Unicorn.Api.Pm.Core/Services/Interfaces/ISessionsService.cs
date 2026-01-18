using Wx1.Unicorn.Api.Pm.Core.Entities;
using Wx1.Unicorn.Api.Shared.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Pm.Core.Services.Interfaces
{
    public interface ISessionsService : IHasCrud<Session>
    {
        public ISessionTypeService Types { get; set; }

        Task<ResultModel<IEnumerable<Session>>> GetByTypeIdAsync(Guid typeId);
    }
}
