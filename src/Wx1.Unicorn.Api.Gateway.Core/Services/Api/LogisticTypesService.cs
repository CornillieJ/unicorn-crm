using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Wx1.Unicorn.Api.Gateway.Core.Data;
using Wx1.Unicorn.Api.Gateway.Core.Entities;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Models.RequestModels;
using Wx1.Unicorn.Api.Gateway.Core.Services.Base;
using Wx1.Unicorn.Api.Shared;
using Wx1.Unicorn.Api.Shared.Helpers;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Gateway.Core.Services.Api
{
    public class LogisticTypesService : BaseService<LogisticType>, ILogisticTypesService
    {
        private readonly ApplicationDbContext _dbContext;

        public LogisticTypesService(ApplicationDbContext dbContext)
            : base(dbContext, dbContext.LogisticTypes)
        {
            _dbContext = dbContext;
        }

        protected override IQueryable<LogisticType> IncludeProperties(
            IQueryable<LogisticType> dbSet
        )
        {
            return dbSet.Include(lt => lt.Logistics);
        }

        public async Task<ResultModel<LogisticType>> CreateNewAsync(
            ICreateRequestModel requestModel
        )
        {
            if (requestModel is not LogisticTypeCreateRequestModel createRequestModel)
                return ResultModel<LogisticType>.Failure(
                    ErrorType.Forbidden,
                    "Invalid request model"
                );

            if (string.IsNullOrWhiteSpace(createRequestModel.Name))
                return ResultModel<LogisticType>.Failure(ErrorType.Validation, "Name is required");

            if (await DoesEntityAlreadyExist(createRequestModel))
                return ResultModel<LogisticType>.Failure(
                    ErrorType.Conflict,
                    "A logistic type with this name already exists"
                );

            return await ServiceHelper.TryAsync<LogisticType>(async () =>
            {
                var logisticType = new LogisticType()
                {
                    Name = createRequestModel.Name?.Trim(),
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                };

                var entry = await _dbContext.LogisticTypes.AddAsync(logisticType);
                await _dbContext.SaveChangesAsync();
                return entry.Entity;
            });
        }

        public async Task<ResultModel<LogisticType>> UpdateAsync(IUpdateRequestModel requestModel)
        {
            if (requestModel is not LogisticTypeUpdateRequestModel updateRequestModel)
                return ResultModel<LogisticType>.Failure(
                    ErrorType.Forbidden,
                    "Invalid request model"
                );

            if (string.IsNullOrWhiteSpace(updateRequestModel.Name))
                return ResultModel<LogisticType>.Failure(ErrorType.Validation, "Name is required");

            if (await DoesEntityAlreadyExist(updateRequestModel))
                return ResultModel<LogisticType>.Failure(
                    ErrorType.Conflict,
                    "A logistic type with this name already exists"
                );

            return await ServiceHelper.TryAsync<LogisticType>(async () =>
            {
                var logisticType = await _dbContext.LogisticTypes.FirstOrDefaultAsync(sl =>
                    sl.Id == updateRequestModel.Id
                );

                if (logisticType == null)
                    throw new KeyNotFoundException("Logistic Type not found");
                logisticType.Name = updateRequestModel.Name?.Trim() ?? logisticType.Name;
                logisticType.UpdatedAt = DateTime.UtcNow;

                var entry = _dbContext.LogisticTypes.Update(logisticType);
                await _dbContext.SaveChangesAsync();
                return entry.Entity;
            });
        }

        private async Task<bool> DoesEntityAlreadyExist(LogisticTypeCreateRequestModel requestModel)
        {
            string name = requestModel.Name?.Trim();
            if (requestModel is LogisticTypeUpdateRequestModel updateRequestModel)
                return await _dbContext.LogisticTypes.AnyAsync(lt =>
                    lt.Name == name && lt.Id != updateRequestModel.Id
                );

            return await _dbContext.LogisticTypes.AnyAsync(lt => lt.Name == name);
        }
    }
}
