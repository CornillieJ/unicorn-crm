using Microsoft.EntityFrameworkCore;
using Wx1.Unicorn.Api.Crm.Core.Data;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Extensions;
using Wx1.Unicorn.Api.Crm.Core.Services.Base;
using Wx1.Unicorn.Api.Crm.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared;
using Wx1.Unicorn.Api.Shared.Helpers;
using Wx1.Unicorn.Api.Shared.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Crm.Core.Services;

public class PeopleService : BaseService<Person>, IPeopleService
{
    public IPositionsService Positions { get; set; }
    public IRelationsService Relations { get; set; }
    public IInsightsService Insights { get; set; }
    public IDocumentsService Documents { get; set; }
    public IHistoriesService Histories { get; set; }
    public IClearanceLevelService ClearanceLevels { get; set; }

    public PeopleService(
        ApplicationDbContext dbContext,
        IPositionsService positions,
        IRelationsService relations,
        IDocumentsService documents
    )
        : base(dbContext, dbContext.People)
    {
        Positions = positions;
        Relations = relations;
        Documents = documents;
    }

    protected override IQueryable<Person> IncludeProperties(IQueryable<Person> dbSet)
    {
        // Includes for all get requests
        return dbSet
            .Include(p => p.Positions)
            .Include(p => p.RelationsAsPerson1)
            .Include(p => p.RelationsAsPerson2)
            .Include(p => p.Insights)
            .Include(p => p.Documents)
            .Include(p => p.Histories)
            .Include(p => p.ClearanceLevel)
            .Include(p => p.LicensePlates)
            .AsSplitQuery();
    }

    protected override IQueryable<Person> IncludePropertiesForOne(IQueryable<Person> dbSet)
    {
        //includes for a getbyid
        return dbSet
            .Include(p => p.Positions)
            .Include(p => p.RelationsAsPerson1)
            .ThenInclude(p => p.Person2)
            .Include(p => p.RelationsAsPerson2)
            .ThenInclude(p => p.Person1)
            .Include(p => p.Insights)
            .ThenInclude(i => i.Type)
            .Include(p => p.Documents)
            .ThenInclude(d => d.Type)
            .Include(p => p.Histories)
            .ThenInclude(h => h.HistoryType)
            .Include(p => p.ClearanceLevel)
            .Include(p => p.LicensePlates)
            .AsSplitQuery();
    }

    public async Task<ResultModel<IEnumerable<Person>>> GetByOrganisationId(Guid id)
    {
        return await ServiceHelper.TryAsync<IEnumerable<Person>>(async () =>
        {
            var people = await DbContext
                .People.Where(p =>
                    p.DepartmentId != null
                    && DbContext.Departments.Any(d =>
                        d.Id == p.DepartmentId && d.OrganisationId == id
                    )
                )
                .ToListAsync();

            return people;
        });
    }

    public async Task<ResultModel<Person>> CreateNewAsync(ICreateRequestModel requestModel)
    {
        if (requestModel is not PersonCreateRequestModel createRequestModel)
            return ResultModel<Person>.Failure(ErrorType.Forbidden, "Invalid request model");

        if (await DoesEntityAlreadyExist(createRequestModel))
            return ResultModel<Person>.Failure(
                ErrorType.Conflict,
                "A person with this first name, last name, or email already exists."
            );

        var validationResult = await ValidatePersonRequestAsync(createRequestModel);
        if (!validationResult.IsSuccess)
            return ResultModel<Person>.Failure(validationResult.ErrorType, validationResult.Errors);

        return await ServiceHelper.TryAsync<Person>(async () =>
        {
            var person = new Person()
            {
                FirstName = createRequestModel.FirstName?.Trim(),
                LastName = createRequestModel.LastName?.Trim(),
                Email = createRequestModel.Email?.Trim().ToLower(),
                Phone = createRequestModel.Phone?.Trim(),
                Mobile = createRequestModel.Mobile?.Trim(),
                Street = createRequestModel.Street?.Trim(),
                Number = createRequestModel.Number?.Trim(),
                PostalCode = createRequestModel.PostalCode?.Trim(),
                City = createRequestModel.City?.Trim(),
                Website = createRequestModel.Website?.Trim(),
                DepartmentId = createRequestModel.DepartmentId,
                CountryId = createRequestModel.CountryId,
                ClearanceLevelId = createRequestModel.ClearanceLevelId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
            };

            var entry = await DbContext.People.AddAsync(person);
            await DbContext.SaveChangesAsync();

            await UpdatePersonPositionsAsync(entry.Entity, createRequestModel.PositionIds);
            await UpdateLicensePlatesAsync(entry.Entity, createRequestModel.LicensePlateIds);
            await DbContext.SaveChangesAsync();

            return entry.Entity;
        });
    }

    public async Task<ResultModel<Person>> UpdateAsync(IUpdateRequestModel requestModel)
    {
        if (requestModel is not PersonUpdateRequestModel updateRequestModel)
            return ResultModel<Person>.Failure(ErrorType.Forbidden, "Invalid request model");
        if (await DoesEntityAlreadyExist(updateRequestModel))
            return ResultModel<Person>.Failure(
                ErrorType.Conflict,
                "A person with this first name, last name, or email already exists."
            );

        var validationResult = await ValidatePersonRequestAsync(updateRequestModel);
        if (!validationResult.IsSuccess)
            return ResultModel<Person>.Failure(validationResult.ErrorType, validationResult.Errors);

        return await ServiceHelper.TryAsync<Person>(async () =>
        {
            var person = await DbContext
                .People.Include(p => p.LicensePlates)
                .Include(p => p.Positions)
                .FirstOrDefaultAsync(x => x.Id == updateRequestModel.Id);
            if (person == null)
                throw new KeyNotFoundException("Person not found");

            person.FirstName = updateRequestModel.FirstName?.Trim() ?? person.FirstName;
            person.LastName = updateRequestModel.LastName?.Trim() ?? person.LastName;
            person.Email = updateRequestModel.Email?.Trim().ToLower() ?? person.Email;
            person.Phone = updateRequestModel.Phone?.Trim() ?? person.Phone;
            person.Mobile = updateRequestModel.Mobile?.Trim() ?? person.Mobile;
            person.Street = updateRequestModel.Street?.Trim() ?? person.Street;
            person.Number = updateRequestModel.Number?.Trim() ?? person.Number;
            person.PostalCode = updateRequestModel.PostalCode?.Trim() ?? person.PostalCode;
            person.City = updateRequestModel.City?.Trim() ?? person.City;
            person.Website = updateRequestModel.Website?.Trim() ?? person.Website;
            person.DepartmentId = updateRequestModel.DepartmentId;
            person.CountryId = updateRequestModel.CountryId;
            person.ClearanceLevelId = updateRequestModel.ClearanceLevelId;
            person.UpdatedAt = DateTime.UtcNow;

            var entry = DbContext.People.Update(person);
            await UpdatePersonPositionsAsync(entry.Entity, updateRequestModel.PositionIds);
            await UpdateLicensePlatesAsync(entry.Entity, updateRequestModel.LicensePlateIds);
            await DbContext.SaveChangesAsync();
            return entry.Entity;
        });
    }

    private async Task<bool> DoesEntityAlreadyExist(PersonCreateRequestModel requestModel)
    {
        string firstName = requestModel.FirstName?.Trim();
        string email = requestModel.Email?.Trim().ToLower();

        if (requestModel is PersonUpdateRequestModel updateRequestModel)
            return await DbContext.People.AnyAsync(p =>
                (p.FirstName == firstName || p.Email == email) && p.Id != updateRequestModel.Id
            );

        return await DbContext.People.AnyAsync(p => p.FirstName == firstName || p.Email == email);
    }

    private async Task<bool> DoesDepartmentExist(Guid? id)
    {
        return await DbContext.Departments.AnyAsync(d => d.Id == id);
    }

    private async Task<bool> DoesCountryExist(Guid? id)
    {
        return await DbContext.Countries.AnyAsync(c => c.Id == id);
    }

    private async Task<bool> DoesClearanceLevelExist(Guid? id)
    {
        return await DbContext.ClearanceLevels.AnyAsync(c => c.Id == id);
    }

    private async Task UpdatePersonPositionsAsync(Person person, IEnumerable<Guid> positionIds)
    {
        if (positionIds == null)
            return;

        var newIds = positionIds?.Distinct().ToHashSet();

        person.Positions ??= new List<Position>();

        var currentPositions = person.Positions.ToList();
        var currentPositionIds = person.Positions.Select(p => p.Id).ToHashSet();

        var toRemove = currentPositions.Where(p => !newIds.Contains(p.Id)).ToList();
        foreach (var position in toRemove)
        {
            person.Positions.Remove(position);
        }

        var idsToAdd = newIds.Except(currentPositionIds).ToList();
        if (idsToAdd.Count == 0)
            return;

        var positionsToAdd = await DbContext
            .Positions.Where(p => idsToAdd.Contains(p.Id))
            .ToListAsync();
        foreach (var position in positionsToAdd)
        {
            person.Positions.Add(position);
        }
    }

    private async Task UpdateLicensePlatesAsync(Person person, IEnumerable<Guid> licensePlateIds)
    {
        if (licensePlateIds == null)
            return;

        var newIds = licensePlateIds?.Distinct().ToHashSet();

        person.LicensePlates ??= new List<LicensePlate>();
        var currentLicensePlates = person.LicensePlates.ToList();
        var currentLicensePlateIds = person.LicensePlates.Select(lp => lp.Id).ToHashSet();

        var toRemove = currentLicensePlates.Where(lp => !newIds.Contains(lp.Id)).ToList();
        foreach (var licensePlate in toRemove)
        {
            person.LicensePlates.Remove(licensePlate);
        }

        var idsToAdd = newIds.Except(currentLicensePlateIds).ToList();
        if (idsToAdd.Count == 0)
            return;

        var licensePlatesToAdd = await DbContext
            .LicensePlates.Where(lp => idsToAdd.Contains(lp.Id))
            .ToListAsync();
        foreach (var licensePlate in licensePlatesToAdd)
        {
            person.LicensePlates.Add(licensePlate);
        }
    }

    private async Task<bool> DoPositionsExist(IEnumerable<Guid> positionIds)
    {
        if (positionIds == null || !positionIds.Any())
            return true;

        var distinctIds = positionIds.Distinct().ToList();
        var existingCount = await DbContext.Positions.CountAsync(p => distinctIds.Contains(p.Id));
        return existingCount == distinctIds.Count;
    }

    private async Task<bool> DoLicensePlatesExist(IEnumerable<Guid> licensePlateIds)
    {
        if (licensePlateIds == null || !licensePlateIds.Any())
            return true;

        var distinctIds = licensePlateIds.Distinct().ToList();
        var existingCount = await DbContext.LicensePlates.CountAsync(lp =>
            distinctIds.Contains(lp.Id)
        );
        return existingCount == distinctIds.Count;
    }

    private async Task<ResultModel<bool>> ValidatePersonRequestAsync(PersonCreateRequestModel model)
    {
        // Validate required string properties
        if (model.FirstName?.IsShorterThan(2) ?? true)
            return ResultModel<bool>.Failure(
                ErrorType.Validation,
                "First name must be at least 2 characters long."
            );

        if (model.LastName?.IsShorterThan(2) ?? true)
            return ResultModel<bool>.Failure(
                ErrorType.Validation,
                "Last name must be at least 2 characters long."
            );

        if (model.Email?.IsShorterThan(3) ?? true)
            return ResultModel<bool>.Failure(
                ErrorType.Validation,
                "Email must be at least 3 characters long."
            );

        // Validate optional string properties
        if (model.Phone?.IsShorterThan(5) ?? false)
            return ResultModel<bool>.Failure(
                ErrorType.Validation,
                "Phone must be at least 5 characters long or null."
            );

        if (model.Mobile?.IsShorterThan(5) ?? false)
            return ResultModel<bool>.Failure(
                ErrorType.Validation,
                "Mobile must be at least 5 characters long or null."
            );

        if (model.Street?.IsShorterThan(3) ?? false)
            return ResultModel<bool>.Failure(
                ErrorType.Validation,
                "Street must be at least 3 characters long or null."
            );

        if (model.Number?.IsShorterThan(1) ?? false)
            return ResultModel<bool>.Failure(
                ErrorType.Validation,
                "Number must be at least 1 character long or null."
            );

        if (model.PostalCode?.IsShorterThan(1) ?? false)
            return ResultModel<bool>.Failure(
                ErrorType.Validation,
                "Postal code must be at least 1 character long or null."
            );

        if (model.City?.IsShorterThan(2) ?? false)
            return ResultModel<bool>.Failure(
                ErrorType.Validation,
                "City must be at least 2 characters long or null."
            );

        if (model.Website?.IsShorterThan(5) ?? false)
            return ResultModel<bool>.Failure(
                ErrorType.Validation,
                "Website must be at least 5 characters long or null."
            );

        // Validate related entities
        if (model.DepartmentId == Guid.Empty)
            return ResultModel<bool>.Failure(ErrorType.Validation, "DepartmentId is required.");

        if (!await DoesDepartmentExist(model.DepartmentId))
            return ResultModel<bool>.Failure(ErrorType.Validation, "Department not found.");

        if (model.CountryId == Guid.Empty)
            return ResultModel<bool>.Failure(ErrorType.Validation, "CountryId is required.");

        if (!await DoesCountryExist(model.CountryId))
            return ResultModel<bool>.Failure(ErrorType.Validation, "Country not found.");

        if (model.ClearanceLevelId == Guid.Empty)
            return ResultModel<bool>.Failure(ErrorType.Validation, "ClearanceLevelId is required.");

        if (!await DoesClearanceLevelExist(model.ClearanceLevelId))
            return ResultModel<bool>.Failure(ErrorType.Validation, "Clearance level not found.");

        if (
            model.PositionIds != null
            && model.PositionIds.Any()
            && !await DoPositionsExist(model.PositionIds)
        )
            return ResultModel<bool>.Failure(
                ErrorType.Validation,
                "One or more positions not found."
            );

        if (
            model.LicensePlateIds != null
            && model.LicensePlateIds.Any()
            && !await DoLicensePlatesExist(model.LicensePlateIds)
        )
            return ResultModel<bool>.Failure(
                ErrorType.Validation,
                "One or more license plates not found."
            );

        return ResultModel<bool>.Success(true);
    }
}
