using Microsoft.EntityFrameworkCore;
using Wx1.Unicorn.Api.Gateway.Core.Data;
using Wx1.Unicorn.Api.Gateway.Core.Entities;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Models.RequestModels;
using Wx1.Unicorn.Api.Shared;
using Wx1.Unicorn.Api.Shared.Helpers;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Gateway.Core.Services.Api
{
    public class LogisticProgressStatusService : ILogisticProgressStatusService
    {
        private readonly ApplicationDbContext _dbContext;

        public LogisticProgressStatusService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        protected IQueryable<LogisticProgressStatus> IncludeProperties(IQueryable<LogisticProgressStatus> dbSet)
        {
            return dbSet.Include(lps => lps.Logistics);
        }

        public async Task<ResultModel<IEnumerable<LogisticProgressStatus>>> GetAllAsync()
        {
            return await ServiceHelper.TryAsync<IEnumerable<LogisticProgressStatus>>(async () =>
            {
                return await IncludeProperties(_dbContext.LogisticsProgressStatuses).ToListAsync();
            });
        }

        public async Task<ResultModel<LogisticProgressStatus>> GetByIdAsync(Guid id)
        {
            return await ServiceHelper.TryAsync<LogisticProgressStatus>(async () =>
            {
                return await IncludeProperties(_dbContext.LogisticsProgressStatuses).FirstOrDefaultAsync(x => x.Id == id);
            });
        }

        public async Task<ResultModel<IEnumerable<LogisticProgressStatus>>> GetByIdsAsync(IEnumerable<Guid> ids)
        {
            if (ids is null)
                return ResultModel<IEnumerable<LogisticProgressStatus>>.Failure(ErrorType.Validation, "Invalid ids");

            return await ServiceHelper.TryAsync<IEnumerable<LogisticProgressStatus>>(async () =>
            {
                return await IncludeProperties(_dbContext.LogisticsProgressStatuses)
                    .Where(x => ids.Contains(x.Id))
                    .ToListAsync();
            });
        }
        public async Task<ResultModel<LogisticProgressStatus>> CreateNewAsync(ICreateRequestModel requestModel)
        {
            if (requestModel is not LogisticProgressStatusCreateRequestModel createRequestModel)
                return ResultModel<LogisticProgressStatus>.Failure(ErrorType.Forbidden, "Invalid request model");

            if (await DoesEntityAlreadyExist(createRequestModel))
                return ResultModel<LogisticProgressStatus>.Failure(ErrorType.Conflict, "A logistic progressstatus with this name already exists");

            return await ServiceHelper.TryAsync<LogisticProgressStatus>(async () =>
            {
                var logisticProgressStatus = new LogisticProgressStatus()
                {
                    Name = createRequestModel.Name?.Trim(),
                    Description = createRequestModel.Description?.Trim(),
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                };

                var entry = await _dbContext.LogisticsProgressStatuses.AddAsync(logisticProgressStatus);
                await _dbContext.SaveChangesAsync();
                return entry.Entity;
            });
        }

        public async Task<ResultModel<LogisticProgressStatus>> UpdateAsync(IUpdateRequestModel requestModel)
        {
            if (requestModel is not LogisticProgressStatusUpdateRequestModel updateRequestModel)
                return ResultModel<LogisticProgressStatus>.Failure(ErrorType.Forbidden, "Invalid request model");

            if (await DoesEntityAlreadyExist(updateRequestModel))
                return ResultModel<LogisticProgressStatus>.Failure(ErrorType.Conflict, "A logistic progressstatus with this name already exists");

            return await ServiceHelper.TryAsync<LogisticProgressStatus>(async () =>
            {
                var logisticProgressStatus = await _dbContext.LogisticsProgressStatuses.FirstOrDefaultAsync(sl =>
                    sl.Id == updateRequestModel.Id
                );

                if (logisticProgressStatus == null)
                    throw new KeyNotFoundException("Security level not found");

                logisticProgressStatus.Name = updateRequestModel.Name?.Trim() ?? logisticProgressStatus.Name;
                logisticProgressStatus.Description = updateRequestModel.Description?.Trim() ?? logisticProgressStatus.Description;
                logisticProgressStatus.UpdatedAt = DateTime.UtcNow;

                var entry = _dbContext.LogisticsProgressStatuses.Update(logisticProgressStatus);
                await _dbContext.SaveChangesAsync();
                return entry.Entity;
            });
        }

        public async Task<ResultModel<bool>> DeleteAsync(Guid id)
        {
            return await ServiceHelper.TryAsync<bool>(async () =>
            {
                var result = await _dbContext.LogisticsProgressStatuses.FirstOrDefaultAsync(x => x.Id == id);
                if (result is null)
                    throw new KeyNotFoundException("Invalid Id");

                _dbContext.LogisticsProgressStatuses.Remove(result);
                await _dbContext.SaveChangesAsync();
                return true;
            });
        }

        public async Task<ResultModel<bool>> DoesEntityExistAsync(Guid? id)
        {
            return await ServiceHelper.TryAsync(async () =>
                await _dbContext.LogisticsProgressStatuses.AnyAsync(e => e.Id == id));
        }

        private async Task<bool> DoesEntityAlreadyExist(LogisticProgressStatusCreateRequestModel requestModel)
        {
            string name = requestModel.Name?.Trim();
            if (requestModel is LogisticProgressStatusUpdateRequestModel updateRequestModel)
                return await _dbContext.LogisticsProgressStatuses.AnyAsync(lps =>
                    lps.Name == name && lps.Id != updateRequestModel.Id
                );

            return await _dbContext.LogisticsProgressStatuses.AnyAsync(lps => lps.Name == name);
        }
    }
}
