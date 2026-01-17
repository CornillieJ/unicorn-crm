using Microsoft.EntityFrameworkCore;
using Wx1.Unicorn.Api.Crm.Core.Data;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Extensions;
using Wx1.Unicorn.Api.Crm.Core.Services.Base;
using Wx1.Unicorn.Api.Crm.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared;
using Wx1.Unicorn.Api.Shared.Helpers;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Crm.Core.Services;

public class PositionsService : BaseService<Position>, IPositionsService
{
    private readonly ApplicationDbContext _dbContext;

    public PositionsService(ApplicationDbContext dbContext)
        : base(dbContext, dbContext.Positions)
    {
        _dbContext = dbContext;
    }

    protected override IQueryable<Position> IncludeProperties(IQueryable<Position> dbSet)
    {
        return dbSet.Include(p => p.People).AsSplitQuery();
    }

    public async Task<ResultModel<Position>> CreateNewAsync(ICreateRequestModel requestModel)
    {
        if (requestModel is not PositionCreateRequestModel createRequestModel)
            return ResultModel<Position>.Failure(ErrorType.Forbidden, "Invalid request model");

        if (await DoesEntityAlreadyExist(createRequestModel))
            return ResultModel<Position>.Failure(
                ErrorType.Conflict,
                "A position with this title already exists"
            );

        if (createRequestModel.Title.IsShorterThan(3))
            return ResultModel<Position>.Failure(
                ErrorType.Validation,
                "Title must be at least 3 characters long"
            );

        return await ServiceHelper.TryAsync<Position>(async () =>
        {
            var position = new Position()
            {
                Title = createRequestModel.Title?.Trim(),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
            };

            var entry = await _dbContext.Positions.AddAsync(position);
            await _dbContext.SaveChangesAsync();
            return entry.Entity;
        });
    }

    public async Task<ResultModel<Position>> UpdateAsync(IUpdateRequestModel requestModel)
    {
        if (requestModel is not PositionUpdateRequestModel updateRequestModel)
            return ResultModel<Position>.Failure(ErrorType.Forbidden, "Invalid request model");

        if (await DoesEntityAlreadyExist(updateRequestModel))
            return ResultModel<Position>.Failure(
                ErrorType.Conflict,
                "A position with this title already exists"
            );

        if (updateRequestModel.Title?.IsShorterThan(3) ?? true)
            return ResultModel<Position>.Failure(
                ErrorType.Validation,
                "Title must be at least 3 characters long"
            );

        return await ServiceHelper.TryAsync<Position>(async () =>
        {
            var position = await _dbContext.Positions.FirstOrDefaultAsync(x =>
                x.Id == updateRequestModel.Id
            );

            if (position == null)
                throw new KeyNotFoundException();

            position.Title = updateRequestModel.Title?.Trim() ?? position.Title;
            position.UpdatedAt = DateTime.UtcNow;
            //Updating people's position is responsibility of Person update

            var entry = _dbContext.Positions.Update(position);
            await _dbContext.SaveChangesAsync();
            return entry.Entity;
        });
    }

    private async Task<bool> DoesEntityAlreadyExist(PositionCreateRequestModel requestModel)
    {
        string title = requestModel.Title?.Trim();

        if (requestModel is PositionUpdateRequestModel updateRequestModel)
            return await _dbContext.Positions.AnyAsync(x =>
                x.Title == title && x.Id != updateRequestModel.Id
            );

        return await _dbContext.Positions.AnyAsync(x => x.Title == title);
    }
}
