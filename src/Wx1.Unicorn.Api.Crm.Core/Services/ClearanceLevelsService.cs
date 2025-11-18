using Wx1.Unicorn.Api.Crm.Core.Data;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services.Base;
using Wx1.Unicorn.Api.Crm.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Crm.Core.Services;

public class ClearanceLevelsService : BaseService<ClearanceLevel>, IClearanceLevelService
{
    public ClearanceLevelsService(ApplicationDbContext dbContext)
        : base(dbContext, dbContext.ClearanceLevels) { }

    protected override IQueryable<ClearanceLevel> IncludeProperties(
        IQueryable<ClearanceLevel> dbSet
    )
    {
        return dbSet;
    }

    public Task<ResultModel<ClearanceLevel>> CreateNewAsync(ICreateRequestModel requestModel) =>
        throw new NotImplementedException();

    public Task<ResultModel<ClearanceLevel>> UpdateAsync(IUpdateRequestModel requestModel) =>
        throw new NotImplementedException();
}
