using Microsoft.EntityFrameworkCore;
using Wx1.Unicorn.Api.Crm.Core.Data;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services.Base;
using Wx1.Unicorn.Api.Crm.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared;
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

    public Task<ResultModel<Person>> CreateNewAsync(ICreateRequestModel requestModel)
    {
        // Implementation for creating a new person
        throw new NotImplementedException();
    }

    public Task<ResultModel<Person>> UpdateAsync(IUpdateRequestModel requestModel)
    {
        // Implementation for updating a person
        throw new NotImplementedException();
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
}
