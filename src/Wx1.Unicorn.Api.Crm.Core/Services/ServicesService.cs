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

public class ServicesService : BaseService<Service>, IServicesService
{
    private readonly ApplicationDbContext _dbContext;

    public ServicesService(ApplicationDbContext dbContext)
        : base(dbContext, dbContext.Services)
    {
        _dbContext = dbContext;
    }

    protected override IQueryable<Service> IncludeProperties(IQueryable<Service> dbSet)
    {
        return dbSet.Include(s => s.Amenities).Include(s => s.Country);
    }

    public async Task<ResultModel<Service>> CreateNewAsync(ICreateRequestModel requestModel)
    {
        if (requestModel is not ServiceCreateRequestModel createModel)
            return ResultModel<Service>.Failure(ErrorType.Validation, "Invalid request model");
        if (await DoesEntityAlreadyExistAsync(createModel))
            return ResultModel<Service>.Failure(ErrorType.Conflict, "Service already exists");

        // Validate string properties
        if (createModel.Name?.IsShorterThan(3) ?? true)
            return ResultModel<Service>.Failure(
                ErrorType.Validation,
                "Name must be at least 3 characters long"
            );

        if (createModel.Street?.IsShorterThan(3) ?? false)
            return ResultModel<Service>.Failure(
                ErrorType.Validation,
                "Street must be at least 3 characters long or null"
            );

        if (createModel.Number?.IsShorterThan(1) ?? false)
            return ResultModel<Service>.Failure(
                ErrorType.Validation,
                "Number must be at least 1 character long or null"
            );

        if (createModel.PostalCode?.IsShorterThan(1) ?? false)
            return ResultModel<Service>.Failure(
                ErrorType.Validation,
                "Postal code must be at least 1 character long or null"
            );

        if (createModel.City?.IsShorterThan(2) ?? false)
            return ResultModel<Service>.Failure(
                ErrorType.Validation,
                "City must be at least 2 characters long or null"
            );

        return await ServiceHelper.TryAsync<Service>(async () =>
        {
            var amenities = await GetRelatedEntityByIdsAsync(
                _dbContext.Amenities,
                createModel.AmenitiesIds ?? Enumerable.Empty<Guid>()
            );

            if (createModel.CountryId != null && createModel.CountryId != Guid.Empty) //Check country only if provided
                _ = await GetRelatedEntityByIdAsync(_dbContext.Countries, createModel.CountryId);

            var service = new Service
            {
                Name = createModel.Name?.Trim(),
                Street = createModel.Street?.Trim(),
                Number = createModel.Number?.Trim(),
                PostalCode = createModel.PostalCode?.Trim(),
                City = createModel.City?.Trim(),
                CountryId = createModel.CountryId,
                Amenities = amenities ?? [],
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
            };

            var entry = await _dbContext.Services.AddAsync(service);
            await _dbContext.SaveChangesAsync();
            return entry.Entity;
        });
    }

    public async Task<ResultModel<Service>> UpdateAsync(IUpdateRequestModel requestModel)
    {
        if (requestModel is not ServiceUpdateRequestModel updateModel)
            return ResultModel<Service>.Failure(ErrorType.Validation, "Invalid request model");
        if (await DoesEntityAlreadyExistAsync(updateModel))
            return ResultModel<Service>.Failure(ErrorType.Conflict, "Service already exists");

        // Validate string properties
        if (updateModel.Name?.IsShorterThan(3) ?? true)
            return ResultModel<Service>.Failure(
                ErrorType.Validation,
                "Name must be at least 3 characters long"
            );

        if (updateModel.Street?.IsShorterThan(3) ?? false)
            return ResultModel<Service>.Failure(
                ErrorType.Validation,
                "Street must be at least 3 characters long or null"
            );

        if (updateModel.Number?.IsShorterThan(1) ?? false)
            return ResultModel<Service>.Failure(
                ErrorType.Validation,
                "Number must be at least 1 character long or null"
            );

        if (updateModel.PostalCode?.IsShorterThan(1) ?? false)
            return ResultModel<Service>.Failure(
                ErrorType.Validation,
                "Postal code must be at least 1 character long or null"
            );

        if (updateModel.City?.IsShorterThan(2) ?? false)
            return ResultModel<Service>.Failure(
                ErrorType.Validation,
                "City must be at least 2 characters long or null"
            );

        return await ServiceHelper.TryAsync<Service>(async () =>
        {
            var service = await _dbContext
                .Services.Include(s => s.Amenities)
                .FirstOrDefaultAsync(s => s.Id == updateModel.Id);

            if (service == null)
                throw new KeyNotFoundException("Service not found");

            var amenities = await GetRelatedEntityByIdsAsync(
                _dbContext.Amenities,
                updateModel.AmenitiesIds
            );

            if (updateModel.CountryId != null && updateModel.CountryId != Guid.Empty) //Check country only if provided
                _ = await GetRelatedEntityByIdAsync(_dbContext.Countries, updateModel.CountryId);

            service.Name = updateModel.Name?.Trim() ?? service.Name;
            service.Street = updateModel.Street?.Trim() ?? service.Street;
            service.Number = updateModel.Number?.Trim() ?? service.Number;
            service.PostalCode = updateModel.PostalCode?.Trim() ?? service.PostalCode;
            service.City = updateModel.City?.Trim() ?? service.City;
            service.CountryId = updateModel.CountryId;
            service.UpdatedAt = DateTime.UtcNow;
            service.Amenities = amenities ?? service.Amenities;

            _dbContext.Services.Update(service);
            await _dbContext.SaveChangesAsync();
            return service;
        });
    }

    private async Task<bool> DoesEntityAlreadyExistAsync(ServiceCreateRequestModel requestModel)
    {
        string name = requestModel.Name?.Trim() ?? string.Empty;
        string street = requestModel.Street?.Trim() ?? string.Empty;
        string number = requestModel.Number?.Trim() ?? string.Empty;

        if (requestModel is ServiceUpdateRequestModel updateRequestModel)
            return await _dbContext.Services.AnyAsync(x =>
                x.Name == name
                && x.Street == street
                && x.Number == number
                && x.Id != updateRequestModel.Id
            );

        return await _dbContext.Services.AnyAsync(x =>
            x.Name == name && x.Street == street && x.Number == number
        );
    }

    public async Task<ResultModel<IEnumerable<Service>>> GetByAmenityId(Guid amenityId)
    {
        return await ServiceHelper.TryAsync<IEnumerable<Service>>(async () =>
        {
            return IncludeProperties(_dbContext.Services)
                .Where(s => s.Amenities.Any(a => a.Id == amenityId))
                .ToList();
        });
    }
    
    public async Task<ResultModel<IEnumerable<Service>>> GetByAmenityIds(
        IEnumerable<Guid> amenityIds
    )
    {
        return await ServiceHelper.TryAsync<IEnumerable<Service>>(async () =>
        {
            var allServices = (await GetAllAsync()).Data;

            if (amenityIds is null)
                return allServices;

            return allServices.Where(s => amenityIds.All(id => s.Amenities.Any(a => a.Id == id)));
        });
    }
}
