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

    public async Task<ResultModel<Insight>> CreateNewAsync(ICreateRequestModel requestModel)
    {
        if (requestModel is not InsightCreateRequestModel createRequestModel)
            return ResultModel<Insight>.Failure(ErrorType.Forbidden, "Invalid request model");

        if (await DoesEntityAlreadyExist(createRequestModel))
            return ResultModel<Insight>.Failure(
                ErrorType.Conflict,
                "An insight with this content already exists for this person"
            );

        return await ServiceHelper.TryAsync<Insight>(async () =>
        {
            // Check related entities
            var type = await GetRelatedEntityByIdAsync(
                DbContext.InsightTypes,
                createRequestModel.TypeId
            );

            var person = await GetRelatedEntityByIdAsync(
                DbContext.People,
                createRequestModel.PersonId
            );

            var insight = new Insight()
            {
                Content = createRequestModel.Content?.Trim(),
                TypeId = createRequestModel.TypeId,
                PersonId = createRequestModel.PersonId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
            };

            var entry = await DbContext.Insights.AddAsync(insight);
            await DbContext.SaveChangesAsync();
            return entry.Entity;
        });
    }

    public Task<ResultModel<Insight>> CreateNewAsync(ICreateRequestModel requestModel) =>
        throw new NotImplementedException();

    public Task<ResultModel<Insight>> UpdateAsync(IUpdateRequestModel requestModel) =>
        throw new NotImplementedException();
}
