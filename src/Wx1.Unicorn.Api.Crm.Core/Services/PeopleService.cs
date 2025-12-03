using Microsoft.EntityFrameworkCore;
using Wx1.Unicorn.Api.Crm.Core.Data;
using Wx1.Unicorn.Api.Crm.Core.Entities;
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
            .Include(p => p.Histories)
            .ThenInclude(h => h.HistoryType)
            .Include(p => p.ClearanceLevel)
            .AsSplitQuery();
    }

    public async Task<ResultModel<Person>> CreateNewAsync(ICreateRequestModel requestModel)
    {
        if (requestModel is not PersonCreateRequestModel createRequestModel)
            return ResultModel<Person>.Failure(ErrorType.Forbidden,"Invalid request model");
        if (await DoesEntityAlreadyExist(createRequestModel))
            return ResultModel<Person>.Failure(ErrorType.Conflict,"A person with this first name, last name, or email already exists.");
        if (!await DoesCountryExist(createRequestModel.CountryId))
            return ResultModel<Person>.Failure(ErrorType.Validation,"Country not found.");
        if (!await DoesDepartmentExist(createRequestModel.DepartmentId))
            return ResultModel<Person>.Failure(ErrorType.Validation, "Department not found.");
        if (!await DoesClearanceLevelExist(createRequestModel.ClearanceLevelId))
            return ResultModel<Person>.Failure(ErrorType.Validation, "Clearance level not found.");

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
            return entry.Entity;
        }); 
    }

    public async Task<ResultModel<Person>> UpdateAsync(IUpdateRequestModel requestModel)
    {
        if (requestModel is not PersonUpdateRequestModel updateRequestModel)
            return ResultModel<Person>.Failure(ErrorType.Forbidden,"Invalid request model");
        if (await DoesEntityAlreadyExist(updateRequestModel))
            return ResultModel<Person>.Failure(ErrorType.Conflict,"A person with this first name, last name, or email already exists.");

        return await ServiceHelper.TryAsync<Person>(async () =>
        {
            var person = await DbContext.People.FirstOrDefaultAsync(x => x.Id == updateRequestModel.Id);
            if (person == null)
                throw new KeyNotFoundException("Person not found");

            person.FirstName = updateRequestModel.FirstName?.Trim();
            person.LastName = updateRequestModel.LastName?.Trim();
            person.Email = updateRequestModel.Email?.Trim().ToLower();
            person.Phone = updateRequestModel.Phone?.Trim();
            person.Mobile = updateRequestModel.Mobile?.Trim();
            person.Street = updateRequestModel.Street?.Trim();
            person.Number = updateRequestModel.Number?.Trim();
            person.PostalCode = updateRequestModel.PostalCode?.Trim();
            person.City = updateRequestModel.City?.Trim();
            person.Website = updateRequestModel.Website?.Trim();
            person.DepartmentId = updateRequestModel.DepartmentId;
            person.CountryId = updateRequestModel.CountryId;
            person.ClearanceLevelId = updateRequestModel.ClearanceLevelId;
            person.UpdatedAt = DateTime.UtcNow;

            var entry = DbContext.People.Update(person);
            await DbContext.SaveChangesAsync();
            return entry.Entity;
        });
    }

    private async Task<bool> DoesEntityAlreadyExist(PersonCreateRequestModel requestModel)
    {
        string firstName = requestModel.FirstName?.Trim();
        string lastName = requestModel.LastName?.Trim();
        string email = requestModel.Email?.Trim().ToLower();

        if (requestModel is PersonUpdateRequestModel updateRequestModel)
        return await DbContext.People.AnyAsync(
            p =>
                (p.FirstName == firstName
                || p.LastName == lastName
                || p.Email == email)
                && p.Id != updateRequestModel.Id
        );

        return await DbContext.People.AnyAsync(
            p =>
                p.FirstName == firstName
                || p.LastName == lastName
                || p.Email == email
        );
    }

    private async Task<bool> DoesDepartmentExist(Guid id)
    {
       return await DbContext.Departments.AnyAsync(d => d.Id == id);
    }

    private async Task<bool> DoesCountryExist(Guid id)
    {
       return await DbContext.Countries.AnyAsync(c => c.Id == id);
    }

    private async Task<bool> DoesClearanceLevelExist(Guid id)
    {
       return await DbContext.ClearanceLevels.AnyAsync(c => c.Id == id);
    }
}
