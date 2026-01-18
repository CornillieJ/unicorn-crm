using Microsoft.EntityFrameworkCore;
using Wx1.Unicorn.Api.Gateway.Core.Data;
using Wx1.Unicorn.Api.Gateway.Core.Entities;
using Wx1.Unicorn.Api.Gateway.Core.Services.Base;
using Wx1.Unicorn.Api.Gateway.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Gateway.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared;
using Wx1.Unicorn.Api.Shared.Helpers;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Gateway.Core.Services
{
    public class LocationsService : BaseService<Location>, ILocationsService
    {
        private readonly ApplicationDbContext _dbContext;

        public LocationsService(ApplicationDbContext dbContext)
            : base(dbContext, dbContext.Locations)
        {
            _dbContext = dbContext;
        }

        protected override IQueryable<Location> IncludeProperties(IQueryable<Location> dbSet)
        {
            return dbSet
                .Include(l => l.LogisticsWithThisStartLocation)
                .Include(l => l.LogisticsWithThisEndLocation)
                .Include(l => l.LocationMeetings);
        }

        public async Task<ResultModel<Location>> CreateNewAsync(ICreateRequestModel requestModel)
        {
            if (requestModel is not LocationCreateRequestModel createRequestModel)
                return ResultModel<Location>.Failure(ErrorType.Forbidden, "Invalid request model");

            if (await DoesEntityAlreadyExist(createRequestModel))
                return ResultModel<Location>.Failure(
                    ErrorType.Conflict,
                    "A location with this name and address already exists"
                );

            return await ServiceHelper.TryAsync(async () =>
            {
                var location = new Location()
                {
                    Name = createRequestModel.Name?.Trim(),
                    Street = createRequestModel.Street?.Trim(),
                    Number = createRequestModel.Number?.Trim(),
                    City = createRequestModel.City?.Trim(),
                    PostalCode = createRequestModel.PostalCode?.Trim(),
                    Latitude = (double)(createRequestModel.Latitude ?? 0),
                    Longitude = (double)(createRequestModel.Longitude ?? 0),
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                };

                var entry = await _dbContext.Locations.AddAsync(location);
                await _dbContext.SaveChangesAsync();
                return entry.Entity;
            });
        }

        public async Task<ResultModel<Location>> UpdateAsync(IUpdateRequestModel requestModel)
        {
            if (requestModel is not LocationUpdateRequestModel updateRequestModel)
                return ResultModel<Location>.Failure(ErrorType.Forbidden, "Invalid request model");

            if (await DoesEntityAlreadyExist(updateRequestModel))
                return ResultModel<Location>.Failure(
                    ErrorType.Conflict,
                    "A location with this name and address already exists"
                );

            return await ServiceHelper.TryAsync(async () =>
            {
                var location = await _dbContext.Locations.FirstOrDefaultAsync(l =>
                    l.Id == updateRequestModel.Id
                );

                if (location == null)
                    throw new KeyNotFoundException("Location not found");

                location.Name = updateRequestModel.Name?.Trim() ?? location.Name;
                location.Street = updateRequestModel.Street?.Trim() ?? location.Street;
                location.Number = updateRequestModel.Number?.Trim() ?? location.Number;
                location.City = updateRequestModel.City?.Trim() ?? location.City;
                location.PostalCode = updateRequestModel.PostalCode?.Trim() ?? location.PostalCode;
                location.Latitude = updateRequestModel.Latitude ?? location.Latitude;
                location.Longitude = updateRequestModel.Longitude ?? location.Longitude;
                location.UpdatedAt = DateTime.UtcNow;

                var entry = _dbContext.Locations.Update(location);
                await _dbContext.SaveChangesAsync();
                return entry.Entity;
            });
        }

        private async Task<bool> DoesEntityAlreadyExist(LocationCreateRequestModel requestModel)
        {
            string name = requestModel.Name?.Trim();
            string street = requestModel.Street?.Trim();
            string number = requestModel.Number?.Trim();
            string city = requestModel.City?.Trim();

            if (requestModel is LocationUpdateRequestModel updateRequestModel)
                return await _dbContext.Locations.AnyAsync(l =>
                    l.Name == name
                    && l.Street == street
                    && l.Number == number
                    && l.City == city
                    && l.Id != updateRequestModel.Id
                );

            return await _dbContext.Locations.AnyAsync(l =>
                l.Name == name && l.Street == street && l.Number == number && l.City == city
            );
        }
    }
}
