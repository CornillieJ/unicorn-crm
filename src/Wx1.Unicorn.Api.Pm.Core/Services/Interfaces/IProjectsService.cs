using Wx1.Unicorn.Api.Pm.Core.Entities;
using Wx1.Unicorn.Api.Shared.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Pm.Core.Services.Interfaces
{
    public interface IProjectsService : IHasCrud<Project>
    {
        IProgressStatusesService Statuses { get; }
        IProjectTypesService Types { get; }
        Task<ResultModel<IEnumerable<Project>>> GetByClassificationLevelIdAsync(
            Guid classificationId
        );
    }
}
