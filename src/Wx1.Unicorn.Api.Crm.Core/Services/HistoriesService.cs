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

public class HistoriesService : BaseService<History>, IHistoriesService
{
    private readonly ApplicationDbContext _dbContext;
    public IHistoryTypesService HistoryTypes { get; set; }

    public HistoriesService(ApplicationDbContext dbContext, IHistoryTypesService historyTypes)
        : base(dbContext, dbContext.Histories)
    {
        HistoryTypes = historyTypes;
    }

    protected override IQueryable<History> IncludeProperties(IQueryable<History> dbSet)
    {
        return dbSet.Include(h => h.Person).Include(h => h.HistoryType).AsSplitQuery();
    }

    public async Task<ResultModel<History>> CreateNewAsync(ICreateRequestModel requestModel) 
    {
        if (requestModel is not HistoryCreateRequestModel createRequestModel)
            return ResultModel<History>.Failure(ErrorType.Forbidden, "Invalid request model");

        return await ServiceHelper.TryAsync<History>(async () =>
        {
            var person = await _dbContext.People.FindAsync(createRequestModel.PersonId);
            var historyType = await _dbContext.HistoryTypes.FindAsync(createRequestModel.HistoryTypeId);

            if (person == null || historyType == null)
                throw new KeyNotFoundException("Person or HistoryType not found");

            var history = new History()
            {
                Description = createRequestModel.Description,
                Title = createRequestModel.Title,
                StartDate = createRequestModel.StartDate,
                EndDate = createRequestModel.EndDate,
                PersonId = person.Id,
                HistoryTypeId = historyType.Id,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
            };

            var entry = await _dbContext.Histories.AddAsync(history);
            await _dbContext.SaveChangesAsync();
            return entry.Entity;
        });
    }

    public Task<ResultModel<History>> UpdateAsync(IUpdateRequestModel requestModel) =>
        throw new NotImplementedException();
}
