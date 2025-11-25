using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
    public class AmenitiesService : BaseService<Amenity>, IAmenityService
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

            return await ServiceHelper.TryAsync<Amenity>(async () =>
            {
                var services = await _dbContext
                .Services.Where(s => createRequestModel.ServiceIds.Contains(s.Id))
                .ToListAsync();

                var amenity = new Amenity()
                {
                    Name = createRequestModel.Name,
                    Services = services ?? [],
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                };

                var entry = await _dbContext.Amenities.AddAsync(amenity);
                await _dbContext.SaveChangesAsync();
                return entry.Entity;
            });
        }

        public Task<ResultModel<Amenity>> UpdateAsync(IUpdateRequestModel requestModel) =>
            throw new NotImplementedException();

        private bool DoesEntityAlreadyExist(AmenityCreateRequestModel requestModel)
        {
            if (requestModel is AmenityUpdateRequestModel updateRequestModel)
                return _dbContext.Amenities.Any(x =>
                    x.Name == updateRequestModel.Name && x.Id != updateRequestModel.Id
                );

            return _dbContext.Amenities.Any(x => x.Name == requestModel.Name);
        }
    }
}
