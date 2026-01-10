using Microsoft.EntityFrameworkCore;
using Wx1.Unicorn.Api.Crm.Core.Data;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services.Base;
using Wx1.Unicorn.Api.Crm.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared;
using Wx1.Unicorn.Api.Shared.Entities.Base;
using Wx1.Unicorn.Api.Shared.Helpers;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Crm.Core.Services;

public class DepartmentsService : BaseService<Department>, IDepartmentsService
{
    private readonly ApplicationDbContext _dbContext;

    public IPointsOfContactService PointsOfContact { get; set; }

    public DepartmentsService(
        ApplicationDbContext dbContext,
        IPointsOfContactService pointsOfContact
    )
        : base(dbContext, dbContext.Departments)
    {
        _dbContext = dbContext;
        PointsOfContact = pointsOfContact;
    }

    protected override IQueryable<Department> IncludeProperties(IQueryable<Department> dbSet)
    {
        return dbSet
            .Include(d => d.People)
            .Include(d => d.PointsOfContact)
            .Include(d => d.LicensePlates)
            .Include(d => d.Organisation)
            .AsSplitQuery();
    }

    public async Task<ResultModel<Department>> CreateNewAsync(ICreateRequestModel requestModel)
    {
        if (requestModel is not DepartmentCreateRequestModel createRequestModel)
            return ResultModel<Department>.Failure(ErrorType.Forbidden, "Invalid request model");

        if (await DoesEntityAlreadyExist(createRequestModel))
            return ResultModel<Department>.Failure(
                ErrorType.Conflict,
                "A department with this name already exists"
            );

        // Validate string properties
        if (createRequestModel.Name?.IsShorterThan(3) ?? true)
            return ResultModel<Department>.Failure(
                ErrorType.Validation,
                "Name must be at least 3 characters long"
            );

        if (createRequestModel.Description?.IsShorterThan(3) ?? false)
            return ResultModel<Department>.Failure(
                ErrorType.Validation,
                "Description must be at least 3 characters long or null"
            );

        if (createRequestModel.Street?.IsShorterThan(3) ?? false)
            return ResultModel<Department>.Failure(
                ErrorType.Validation,
                "Street must be at least 3 characters long or null"
            );

        if (createRequestModel.Number?.IsShorterThan(1) ?? false)
            return ResultModel<Department>.Failure(
                ErrorType.Validation,
                "Number must be at least 1 character long or null"
            );

        if (createRequestModel.PostalCode?.IsShorterThan(1) ?? false)
            return ResultModel<Department>.Failure(
                ErrorType.Validation,
                "Postal code must be at least 1 character long or null"
            );

        if (createRequestModel.City?.IsShorterThan(2) ?? false)
            return ResultModel<Department>.Failure(
                ErrorType.Validation,
                "City must be at least 2 characters long or null"
            );

        return await ServiceHelper.TryAsync<Department>(async () =>
        {
            var organisation = await _dbContext.Organisations.FindAsync(
                createRequestModel.OrganisationId
            );
            if (organisation == null)
                throw new KeyNotFoundException("Organisation not found");

            var licensePlates = await GetRelatedEntityByIdsAsync(
                _dbContext.LicensePlates,
                createRequestModel.LicensePlateIds
            );
            var pointsOfContact = await GetRelatedEntityByIdsAsync(
                _dbContext.PointsOfContact,
                createRequestModel.PointsOfContactIds
            );
            var people = await GetRelatedEntityByIdsAsync(
                _dbContext.People,
                createRequestModel.PeopleIds
            );

            var department = new Department()
            {
                Name = createRequestModel.Name?.Trim(),
                Description = createRequestModel.Description?.Trim(),
                Street = createRequestModel.Street?.Trim(),
                Number = createRequestModel.Number?.Trim(),
                PostalCode = createRequestModel.PostalCode?.Trim(),
                City = createRequestModel.City?.Trim(),
                OrganisationId = createRequestModel.OrganisationId,
                PointsOfContact = pointsOfContact ?? [],
                LicensePlates = licensePlates ?? [],
                People = people ?? [],
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
            };

            var entry = await _dbContext.Departments.AddAsync(department);
            await _dbContext.SaveChangesAsync();
            return entry.Entity;
        });
    }

    public async Task<ResultModel<Department>> UpdateAsync(IUpdateRequestModel requestModel)
    {
        if (requestModel is not DepartmentUpdateRequestModel updateRequestModel)
            return ResultModel<Department>.Failure(ErrorType.Forbidden, "Invalid request model");

        if (await DoesEntityAlreadyExist(updateRequestModel))
            return ResultModel<Department>.Failure(
                ErrorType.Conflict,
                "A department with this name already exists"
            );

        // Validate string properties
        if (updateRequestModel.Name?.IsShorterThan(3) ?? true)
            return ResultModel<Department>.Failure(
                ErrorType.Validation,
                "Name must be at least 3 characters long"
            );

        if (updateRequestModel.Description?.IsShorterThan(3) ?? false)
            return ResultModel<Department>.Failure(
                ErrorType.Validation,
                "Description must be at least 3 characters long or null"
            );

        if (updateRequestModel.Street?.IsShorterThan(3) ?? false)
            return ResultModel<Department>.Failure(
                ErrorType.Validation,
                "Street must be at least 3 characters long or null"
            );

        if (updateRequestModel.Number?.IsShorterThan(1) ?? false)
            return ResultModel<Department>.Failure(
                ErrorType.Validation,
                "Number must be at least 1 character long or null"
            );

        if (updateRequestModel.PostalCode?.IsShorterThan(1) ?? false)
            return ResultModel<Department>.Failure(
                ErrorType.Validation,
                "Postal code must be at least 1 character long or null"
            );

        if (updateRequestModel.City?.IsShorterThan(2) ?? false)
            return ResultModel<Department>.Failure(
                ErrorType.Validation,
                "City must be at least 2 characters long or null"
            );

        return await ServiceHelper.TryAsync<Department>(async () =>
        {
            var department = await _dbContext
                .Departments.Include(d => d.People)
                .Include(d => d.PointsOfContact)
                .Include(d => d.LicensePlates)
                .FirstOrDefaultAsync(x => x.Id == updateRequestModel.Id);
            if (department == null)
                throw new KeyNotFoundException("Department not found");

            var licensePlates = await GetRelatedEntityByIdsAsync(
                _dbContext.LicensePlates,
                updateRequestModel.LicensePlateIds
            );
            var pointsOfContact = await GetRelatedEntityByIdsAsync(
                _dbContext.PointsOfContact,
                updateRequestModel.PointsOfContactIds
            );
            var people = await GetRelatedEntityByIdsAsync(
                _dbContext.People,
                updateRequestModel.PeopleIds
            );

            department.Name = updateRequestModel.Name?.Trim() ?? department.Name;
            department.Description =
                updateRequestModel.Description?.Trim() ?? department.Description;
            department.Street = updateRequestModel.Street?.Trim() ?? department.Street;
            department.Number = updateRequestModel.Number?.Trim() ?? department.Number;
            department.PostalCode = updateRequestModel.PostalCode?.Trim() ?? department.PostalCode;
            department.City = updateRequestModel.City?.Trim() ?? department.City;
            department.OrganisationId = updateRequestModel.OrganisationId;
            department.UpdatedAt = DateTime.UtcNow;
            if (licensePlates is not null)
            {
                department.LicensePlates.Clear();
                department.LicensePlates = licensePlates;
            }
            if (pointsOfContact is not null)
            {
                department.PointsOfContact.Clear();
                department.PointsOfContact = pointsOfContact;
            }
            if (people is not null)
            {
                department.People.Clear();
                department.People = people;
            }

            var entry = _dbContext.Departments.Update(department);
            await _dbContext.SaveChangesAsync();
            return entry.Entity;
        });
    }

    private async Task<bool> DoesEntityAlreadyExist(DepartmentCreateRequestModel requestModel)
    {
        string name = requestModel.Name?.Trim();

        if (requestModel is DepartmentUpdateRequestModel updateRequestModel)
            return await _dbContext.Departments.AnyAsync(x =>
                x.Name == name && x.Id != updateRequestModel.Id
            );

        return await _dbContext.Departments.AnyAsync(x => x.Name == name);
    }
}
