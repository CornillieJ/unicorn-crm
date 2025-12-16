using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
    public class AmenitiesService : BaseService<Amenity>, IAmenitiesService
    {
        private readonly ApplicationDbContext _dbContext;

        public AmenitiesService(ApplicationDbContext dbContext)
            : base(dbContext, dbContext.Amenities)
        {
            _dbContext = dbContext;
        }

        protected override IQueryable<Amenity> IncludeProperties(IQueryable<Amenity> dbSet)
        {
            return dbSet.Include(a => a.Services).AsSplitQuery();
        }

        public async Task<ResultModel<Amenity>> CreateNewAsync(ICreateRequestModel requestModel)
        {
            if (requestModel is not AmenityCreateRequestModel createRequestModel)
                return ResultModel<Amenity>.Failure(ErrorType.Forbidden, "Invalid request model");

            if (DoesEntityAlreadyExist(createRequestModel))
                return ResultModel<Amenity>.Failure(ErrorType.Conflict, "Amenity already exists");

            // Validate string properties
            if (createRequestModel.Name?.IsShorterThan(3) ?? true)
                return ResultModel<Amenity>.Failure(
                    ErrorType.Validation,
                    "Name must be at least 3 characters long"
                );

            return await ServiceHelper.TryAsync<Amenity>(async () =>
            {
                List<Service> services = new List<Service>();

                if (
                    createRequestModel.ServiceIds is not null
                    && createRequestModel.ServiceIds.Any()
                ) //Check serviceids only if provided
                {
                    foreach (var serviceId in createRequestModel.ServiceIds)
                    {
                        var service = await GetRelatedEntityByIdAsync(
                            _dbContext.Services,
                            serviceId
                        );
                        services.Add(service);
                    }
                }

                var amenity = new Amenity()
                {
                    Name = createRequestModel.Name?.Trim(),
                    Services = services ?? [],
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                };

                var entry = await _dbContext.Amenities.AddAsync(amenity);
                await _dbContext.SaveChangesAsync();
                return entry.Entity;
            });
        }

        public async Task<ResultModel<Amenity>> UpdateAsync(IUpdateRequestModel requestModel)
        {
            if (requestModel is not AmenityUpdateRequestModel updateRequestModel)
                return ResultModel<Amenity>.Failure(ErrorType.Forbidden, "Invalid request model");

            if (DoesEntityAlreadyExist(updateRequestModel))
                return ResultModel<Amenity>.Failure(ErrorType.Conflict, "Amenity already exists");

            // Validate string properties
            if (updateRequestModel.Name?.IsShorterThan(3) ?? true)
                return ResultModel<Amenity>.Failure(
                    ErrorType.Validation,
                    "Name must be at least 3 characters long"
                );

            return await ServiceHelper.TryAsync<Amenity>(async () =>
            {
                List<Service> services = new List<Service>();

                if (
                    updateRequestModel.ServiceIds is not null
                    && updateRequestModel.ServiceIds.Any()
                ) //Check serviceids only if provided
                {
                    foreach (var serviceId in updateRequestModel.ServiceIds)
                    {
                        var service = await GetRelatedEntityByIdAsync(
                            _dbContext.Services,
                            serviceId
                        );
                        services.Add(service);
                    }
                }

                //get the entity
                var amenity = await _dbContext
                    .Amenities.Include(x => x.Services)
                    .FirstOrDefaultAsync(x => x.Id == updateRequestModel.Id);

                if (amenity == null)
                    throw new KeyNotFoundException();

                //overwrite properties
                amenity.Name = updateRequestModel.Name?.Trim() ?? amenity.Name;
                amenity.UpdatedAt = DateTime.UtcNow;
                if (services is not null)
                {
                    amenity.Services?.Clear();
                    amenity.Services = services;
                }

                //update in db
                var entry = _dbContext.Amenities.Update(amenity);
                await _dbContext.SaveChangesAsync();
                return entry.Entity;
            });
        }

        private bool DoesEntityAlreadyExist(AmenityCreateRequestModel requestModel)
        {
            string name = requestModel.Name?.Trim() ?? string.Empty;

            if (requestModel is AmenityUpdateRequestModel updateRequestModel)
                return _dbContext.Amenities.Any(x =>
                    x.Name == name && x.Id != updateRequestModel.Id
                );

            return _dbContext.Amenities.Any(x => x.Name == name);
        }
    }
}
