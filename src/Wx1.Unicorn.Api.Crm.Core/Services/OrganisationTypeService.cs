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
    public class OrganisationTypeService : BaseService<OrganisationType>, IOrganisationTypesService
    {
        private readonly ApplicationDbContext _dbContext;

        public OrganisationTypeService(ApplicationDbContext dbContext)
            : base(dbContext, dbContext.OrganisationTypes)
        {
            _dbContext = dbContext;
        }

        protected override IQueryable<OrganisationType> IncludeProperties(IQueryable<OrganisationType> dbSet)
        {
            return dbSet.Include(ot => ot.Organisations).AsSplitQuery();
        }

        public async Task<ResultModel<OrganisationType>> CreateNewAsync(ICreateRequestModel requestModel)
        {
            if (requestModel is not OrganisationTypeCreateRequestModel createRequestModel)
                return ResultModel<OrganisationType>.Failure(ErrorType.Forbidden, "Invalid request model");

            return await ServiceHelper.TryAsync<OrganisationType>(async () =>
            {
                //Create the entity
                var organisationType = new OrganisationType()
                {
                    Name = createRequestModel.Name,
                    Description = createRequestModel.Description,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                };

                //Create in db
                var entry = await _dbContext.OrganisationTypes.AddAsync(organisationType);
                await _dbContext.SaveChangesAsync();
                return entry.Entity;
            });
        }

        public Task<ResultModel<OrganisationType>> UpdateAsync(IUpdateRequestModel requestModel)
        {
            throw new NotImplementedException();
        }
    }
}
