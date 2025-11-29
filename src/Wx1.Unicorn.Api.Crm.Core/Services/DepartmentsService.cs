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

        return await ServiceHelper.TryAsync<Department>(async () =>
        {
            var organisation = await _dbContext.Organisations.FindAsync(
                createRequestModel.OrganisationId
            );
            if (organisation == null)
                throw new KeyNotFoundException("Organisation not found");

            var licensePlates = await GetFromIds(
                _dbContext.LicensePlates,
                createRequestModel.LicensePlateIds
            );
            var pointsOfContact = await GetFromIds(
                _dbContext.PointsOfContact,
                createRequestModel.PointsOfContactIds
            );
            var people = await GetFromIds(_dbContext.People, createRequestModel.PeopleIds);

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

        return await ServiceHelper.TryAsync<Department>(async () =>
        {
            var department = await _dbContext
                .Departments.Include(d => d.People)
                .Include(d => d.PointsOfContact)
                .Include(d => d.LicensePlates)
                .FirstOrDefaultAsync(x => x.Id == updateRequestModel.Id);
            if (department == null)
                throw new KeyNotFoundException("Department not found");

            var licensePlates = await GetFromIds(
                _dbContext.LicensePlates,
                updateRequestModel.LicensePlateIds
            );
            var pointsOfContact = await GetFromIds(
                _dbContext.PointsOfContact,
                updateRequestModel.PointsOfContactIds
            );
            var people = await GetFromIds(_dbContext.People, updateRequestModel.PeopleIds);

            department.Name = updateRequestModel.Name?.Trim();
            department.Description = updateRequestModel.Description?.Trim();
            department.Street = updateRequestModel.Street?.Trim();
            department.Number = updateRequestModel.Number?.Trim();
            department.PostalCode = updateRequestModel.PostalCode?.Trim();
            department.City = updateRequestModel.City?.Trim();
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

    /// <summary>
    /// Gets entities from a collection of ids
    /// </summary>
    /// <param name="dbSet">The Dbset in the database</param>
    /// <param name="ids">the list of Ids, can be null</param>
    /// <typeparam name="T">The entity type</typeparam>
    /// <returns>The entities corresponding to the ids, or null if ids is null</returns>
    /// <exception cref="KeyNotFoundException">If any of the entities is not found by the id</exception>
    private async Task<List<T>> GetFromIds<T>(DbSet<T> dbSet, IEnumerable<Guid> ids)
        where T : BaseEntity
    {
        if (ids is null)
            return null;
        var idsArray = ids as Guid[] ?? ids.ToArray();

        var entities = await dbSet.Where(x => idsArray.Contains(x.Id)).ToListAsync();
        if (entities.Count != idsArray.Length)
            throw new KeyNotFoundException($"{nameof(T)} not found");

        return entities;
    }
}
