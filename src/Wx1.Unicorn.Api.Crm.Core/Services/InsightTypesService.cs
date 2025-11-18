using Wx1.Unicorn.Api.Crm.Core.Data;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services.Base;
using Wx1.Unicorn.Api.Crm.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Crm.Core.Services;

public class InsightTypesService : BaseService<InsightType>, IInsightTypesService
{
    public InsightTypesService(ApplicationDbContext dbContext)
        : base(dbContext, dbContext.InsightTypes) { }

    protected override IQueryable<InsightType> IncludeProperties(IQueryable<InsightType> dbSet)
    {
        return dbSet;
    }

    public Task<ResultModel<InsightType>> CreateNewAsync(ICreateRequestModel requestModel) =>
        throw new NotImplementedException();

    public Task<ResultModel<InsightType>> UpdateAsync(IUpdateRequestModel requestModel) =>
        throw new NotImplementedException();
}
