using System;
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
        _dbContext = dbContext;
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

        if (DoesEntityAlreadyExist(createRequestModel))
            return ResultModel<History>.Failure(ErrorType.Conflict, "History already exists");

        // Validate string properties
        if (createRequestModel.Title?.IsShorterThan(3) ?? true)
            return ResultModel<History>.Failure(
                ErrorType.Validation,
                "Title must be at least 3 characters long"
            );

        if (createRequestModel.Description?.IsShorterThan(3) ?? false)
            return ResultModel<History>.Failure(
                ErrorType.Validation,
                "Description must be at least 3 characters long or null"
            );

        return await ServiceHelper.TryAsync<History>(async () =>
        {
            // Check related entities
            var person = await GetRelatedEntityByIdAsync(
                _dbContext.People,
                createRequestModel.PersonId
            );
            var historyType = await GetRelatedEntityByIdAsync(
                _dbContext.HistoryTypes,
                createRequestModel.HistoryTypeId
            );

            if (person == null || historyType == null)
                throw new KeyNotFoundException("Person or HistoryType not found");

            var history = new History()
            {
                Description = createRequestModel.Description?.Trim(),
                Title = createRequestModel.Title?.Trim(),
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

    public async Task<ResultModel<History>> UpdateAsync(IUpdateRequestModel requestModel)
    {
        if (requestModel is not HistoryUpdateRequestModel updateRequestModel)
            return ResultModel<History>.Failure(ErrorType.Forbidden, "Invalid request model");

        if (DoesEntityAlreadyExist(updateRequestModel))
            return ResultModel<History>.Failure(ErrorType.Conflict, "History already exists");

        // Validate string properties
        if (updateRequestModel.Title?.IsShorterThan(3) ?? true)
            return ResultModel<History>.Failure(
                ErrorType.Validation,
                "Title must be at least 3 characters long"
            );

        if (updateRequestModel.Description?.IsShorterThan(3) ?? false)
            return ResultModel<History>.Failure(
                ErrorType.Validation,
                "Description must be at least 3 characters long or null"
            );

        return await ServiceHelper.TryAsync<History>(async () =>
        {
            var history = await _dbContext
                .Histories.Include(h => h.Person)
                .Include(h => h.HistoryType)
                .FirstOrDefaultAsync(h => h.Id == updateRequestModel.Id);

            if (history == null)
                throw new KeyNotFoundException("History not found");

            // Check related entities
            var person = await GetRelatedEntityByIdAsync(
                _dbContext.People,
                updateRequestModel.PersonId
            );
            var historyType = await GetRelatedEntityByIdAsync(
                _dbContext.HistoryTypes,
                updateRequestModel.HistoryTypeId
            );

            if (person == null || historyType == null)
                throw new KeyNotFoundException("Person or HistoryType not found");

            //only change metadata here, not the file itself, responsibility of fileService
            history.Description = updateRequestModel.Description.Trim() ?? history.Description;
            history.Title = updateRequestModel.Title.Trim() ?? history.Title;
            history.StartDate = updateRequestModel.StartDate;
            history.EndDate = updateRequestModel.EndDate;
            history.PersonId = person.Id;
            history.HistoryTypeId = historyType.Id;
            history.UpdatedAt = DateTime.UtcNow;

            _dbContext.Histories.Update(history);
            await _dbContext.SaveChangesAsync();
            return history;
        });
    }

    public async Task<ResultModel<IEnumerable<History>>> GetByTypeIdAsync(Guid typeId)
    {
        return await ServiceHelper.TryAsync<IEnumerable<History>>(async () =>
        {
            var typeResult = await HistoryTypes.GetByIdAsync(typeId);
            if (!typeResult.IsSuccess)
                throw new KeyNotFoundException("HistoryType not found");

            var histories = await IncludeProperties(_dbContext.Histories)
                .Where(h => h.HistoryTypeId == typeId)
                .ToListAsync();
            return histories;
        });
    }

    public async Task<ResultModel<IEnumerable<History>>> GetByTypeIdsAsync(
        IEnumerable<Guid> typeIds
    )
    {
        var ids = typeIds as Guid[] ?? typeIds.ToArray();

        if (ids.Length == 0)
            return ResultModel<IEnumerable<History>>.Failure(
                ErrorType.Validation,
                "Type IDs cannot be empty"
            );

        return await ServiceHelper.TryAsync<IEnumerable<History>>(async () =>
        {
            var typeResult = await HistoryTypes.GetByIdsAsync(typeIds);
            if (!typeResult.IsSuccess)
                throw new KeyNotFoundException("HistoryType not found");

            List<History> histories = new List<History>();

            foreach (var historyType in typeResult.Data)
            {
                var historiesWithType = await IncludeProperties(_dbContext.Histories)
                    .Where(h => h.HistoryTypeId == historyType.Id)
                    .ToListAsync();

                histories.AddRange(historiesWithType);
            }

            return histories;
        });
    }

    private bool DoesEntityAlreadyExist(HistoryCreateRequestModel requestModel)
    {
        string title = requestModel.Title?.Trim();
        if (requestModel is HistoryUpdateRequestModel updateRequestModel)
            return _dbContext.Histories.Any(x => x.Title == title && x.Id != updateRequestModel.Id);

        return _dbContext.Histories.Any(x => x.Title == title);
    }
}
