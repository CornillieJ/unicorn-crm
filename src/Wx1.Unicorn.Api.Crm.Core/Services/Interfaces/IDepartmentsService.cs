using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Shared.Services.Interfaces;

namespace Wx1.Unicorn.Api.Crm.Core.Services.Interfaces
{
    public interface IDepartmentsService : IHasCrud<Department>
    {
        public IPointsOfContactService PointsOfContact { get; set; }
    }
}
