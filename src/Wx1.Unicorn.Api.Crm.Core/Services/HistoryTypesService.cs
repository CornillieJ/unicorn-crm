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

namespace Wx1.Unicorn.Api.Crm.Core.Services
{
    public class HistoryTypesService : BaseService<HistoryType>, IHistoryTypesService
    {
        private readonly ApplicationDbContext _dbContext;

        public HistoryTypesService(ApplicationDbContext dbContext)
            : base(dbContext, dbContext.HistoryTypes)
        {
            _dbContext = dbContext;
        }

        protected override IQueryable<HistoryType> IncludeProperties(IQueryable<HistoryType> dbSet)
        {
            return dbSet.Include(t => t.Histories);
        }

        public async Task<ResultModel<HistoryType>> CreateNewAsync(ICreateRequestModel requestModel)
        {
            if (requestModel is not HistoryTypeCreateRequestModel createModel)
                return ResultModel<HistoryType>.Failure(
                    ErrorType.Validation,
                    "Invalid request model"
                );
            if (await DoesEntityAlreadyExistAsync(createModel))
                return ResultModel<HistoryType>.Failure(
                    ErrorType.Validation,
                    "Name already exists"
                );

            // Validate string properties
            if (createModel.Name?.IsShorterThan(3) ?? true)
                return ResultModel<HistoryType>.Failure(
                    ErrorType.Validation,
                    "Name must be at least 3 characters long"
                );

            if (createModel.Description?.IsShorterThan(3) ?? false)
                return ResultModel<HistoryType>.Failure(
                    ErrorType.Validation,
                    "Description must be at least 3 characters long or null"
                );

            return await ServiceHelper.TryAsync<HistoryType>(async () =>
            {
                var historyType = new HistoryType
                {
                    Name = createModel.Name?.Trim(),
                    Description = createModel.Description?.Trim(),
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                };

                var entry = await _dbContext.HistoryTypes.AddAsync(historyType);
                await _dbContext.SaveChangesAsync();
                return entry.Entity;
            });
        }

        public async Task<ResultModel<HistoryType>> UpdateAsync(IUpdateRequestModel requestModel)
        {
            if (requestModel is not HistoryTypeUpdateRequestModel updateModel)
                return ResultModel<HistoryType>.Failure(
                    ErrorType.Validation,
                    "Invalid request model"
                );
            if (await DoesEntityAlreadyExistAsync(updateModel))
                return ResultModel<HistoryType>.Failure(
                    ErrorType.Validation,
                    "Name already exists"
                );

            // Validate string properties
            if (updateModel.Name?.IsShorterThan(3) ?? true)
                return ResultModel<HistoryType>.Failure(
                    ErrorType.Validation,
                    "Name must be at least 3 characters long"
                );

            if (updateModel.Description?.IsShorterThan(3) ?? false)
                return ResultModel<HistoryType>.Failure(
                    ErrorType.Validation,
                    "Description must be at least 3 characters long or null"
                );

            return await ServiceHelper.TryAsync<HistoryType>(async () =>
            {
                var historyType = await _dbContext.HistoryTypes.FirstOrDefaultAsync(ht =>
                    ht.Id == updateModel.Id
                );

                if (historyType == null)
                    throw new KeyNotFoundException("History type not found");

                historyType.Name = updateModel.Name?.Trim() ?? historyType.Name;
                historyType.Description =
                    updateModel.Description?.Trim() ?? historyType.Description;
                historyType.UpdatedAt = DateTime.UtcNow;

                _dbContext.HistoryTypes.Update(historyType);
                await _dbContext.SaveChangesAsync();
                return historyType;
            });
        }

        private async Task<bool> DoesEntityAlreadyExistAsync(
            HistoryTypeCreateRequestModel requestModel
        )
        {
            string name = requestModel.Name?.Trim() ?? string.Empty;

            if (requestModel is HistoryTypeUpdateRequestModel updateRequestModel)
                return await _dbContext.HistoryTypes.AnyAsync(x =>
                    x.Name == name && x.Id != updateRequestModel.Id
                );

            return await _dbContext.HistoryTypes.AnyAsync(x => x.Name == name);
        }
    }
}
