using Wx1.Unicorn.Api.Crm.Core.Data;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services.Base;
using Wx1.Unicorn.Api.Crm.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Crm.Core.Services;

public class PointsOfContactService : BaseService<PointOfContact>, IPointsOfContactService
{
    public PointsOfContactService(ApplicationDbContext dbContext)
        : base(dbContext, dbContext.PointsOfContact) { }

    protected override IQueryable<PointOfContact> IncludeProperties(
        IQueryable<PointOfContact> dbSet
    )
    {
        return dbSet;
    }

    public Task<ResultModel<PointOfContact>> CreateNewAsync(ICreateRequestModel requestModel) =>
        throw new NotImplementedException();

    public Task<ResultModel<PointOfContact>> UpdateAsync(IUpdateRequestModel requestModel) =>
        throw new NotImplementedException();
}
