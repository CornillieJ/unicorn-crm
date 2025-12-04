using Wx1.Unicorn.Api.Crm.Core.Data;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services.Base;
using Wx1.Unicorn.Api.Crm.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Crm.Core.Services;

public class InsightsService : BaseService<Insight>, IInsightsService
{
    public IInsightTypesService InsightTypes { get; set; }

    public InsightsService(ApplicationDbContext dbContext, IInsightTypesService insightTypes)
        : base(dbContext, dbContext.Insights)
    {
        InsightTypes = insightTypes;
    }

    protected override IQueryable<Insight> IncludeProperties(IQueryable<Insight> dbSet)
    {
        return dbSet
            .Include(i => i.Type)
            .Include(i => i.Person)
            .AsSplitQuery();
    }
    }

    public Task<ResultModel<Insight>> CreateNewAsync(ICreateRequestModel requestModel) =>
        throw new NotImplementedException();

    public Task<ResultModel<Insight>> UpdateAsync(IUpdateRequestModel requestModel) =>
        throw new NotImplementedException();
}
