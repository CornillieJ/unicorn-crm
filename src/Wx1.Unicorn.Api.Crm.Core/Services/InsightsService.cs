using Microsoft.EntityFrameworkCore;
using Wx1.Unicorn.Api.Crm.Core.Data;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services.Base;
using Wx1.Unicorn.Api.Crm.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared;
using Wx1.Unicorn.Api.Shared.Helpers;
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
        return dbSet.Include(i => i.Type).Include(i => i.Person).AsSplitQuery();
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

        // Validate string properties
        if (createRequestModel.Content?.IsShorterThan(5) ?? true)
            return ResultModel<Insight>.Failure(
                ErrorType.Validation,
                "Content must be at least 5 characters long"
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

    public async Task<ResultModel<Insight>> UpdateAsync(IUpdateRequestModel requestModel)
    {
        if (requestModel is not InsightUpdateRequestModel updateRequestModel)
            return ResultModel<Insight>.Failure(ErrorType.Forbidden, "Invalid request model");

        if (await DoesEntityAlreadyExist(updateRequestModel))
            return ResultModel<Insight>.Failure(
                ErrorType.Conflict,
                "An insight with this content already exists for this person"
            );

        // Validate string properties
        if (updateRequestModel.Content?.IsShorterThan(5) ?? true)
            return ResultModel<Insight>.Failure(
                ErrorType.Validation,
                "Content must be at least 5 characters long"
            );

        return await ServiceHelper.TryAsync<Insight>(async () =>
        {
            var insight = await DbContext.Insights.FirstOrDefaultAsync(x =>
                x.Id == updateRequestModel.Id
            );
            if (insight == null)
                throw new KeyNotFoundException("Insight not found");

            // Check related entities
            var type = await GetRelatedEntityByIdAsync(
                DbContext.InsightTypes,
                updateRequestModel.TypeId
            );

            var person = await GetRelatedEntityByIdAsync(
                DbContext.People,
                updateRequestModel.PersonId
            );

            insight.Content = updateRequestModel.Content?.Trim() ?? insight.Content;
            insight.TypeId = updateRequestModel.TypeId;
            insight.PersonId = updateRequestModel.PersonId;
            insight.UpdatedAt = DateTime.UtcNow;

            var entry = DbContext.Insights.Update(insight);
            await DbContext.SaveChangesAsync();
            return entry.Entity;
        });
    }

    private async Task<bool> DoesEntityAlreadyExist(InsightCreateRequestModel requestModel)
    {
        string content = requestModel.Content?.Trim() ?? string.Empty;
        if (requestModel is InsightUpdateRequestModel updateRequestModel)
            return await DbContext.Insights.AnyAsync(i =>
                i.Content == content
                && i.PersonId == updateRequestModel.PersonId
                && i.Id != updateRequestModel.Id
            );

        return await DbContext.Insights.AnyAsync(i =>
            i.Content == content && i.PersonId == requestModel.PersonId
        );
    }
}
