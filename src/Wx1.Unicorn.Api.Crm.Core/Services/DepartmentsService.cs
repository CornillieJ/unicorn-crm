using Wx1.Unicorn.Api.Crm.Core.Data;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services.Base;
using Wx1.Unicorn.Api.Crm.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Crm.Core.Services;

public class DepartmentsService : BaseService<Department>, IDepartmentsService
{
    public IPointsOfContactService PointsOfContact { get; set; }

    public DepartmentsService(
        ApplicationDbContext dbContext,
        IPointsOfContactService pointsOfContact
    )
        : base(dbContext, dbContext.Departments)
    {
        PointsOfContact = pointsOfContact;
    }

    protected override IQueryable<Department> IncludeProperties(IQueryable<Department> dbSet)
    {
        return dbSet;
    }

    public Task<ResultModel<Department>> CreateNewAsync(ICreateRequestModel requestModel) =>
        throw new NotImplementedException();

    public Task<ResultModel<Department>> UpdateAsync(IUpdateRequestModel requestModel) =>
        throw new NotImplementedException();
}
