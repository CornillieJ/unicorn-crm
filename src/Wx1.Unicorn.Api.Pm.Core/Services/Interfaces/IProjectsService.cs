using Wx1.Unicorn.Api.Pm.Core.Entities;
using Wx1.Unicorn.Api.Shared.Services.Interfaces;

namespace Wx1.Unicorn.Api.Pm.Core.Services.Interfaces
{
    public interface IProjectsService : IHasCrud<Project>
    {
        IProgressStatusesService Statuses { get; }
        IProjectTypesService Types { get; }
    }
}
