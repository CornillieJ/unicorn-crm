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

        //protected override IQueryable<OrganisationType> IncludeProperties(IQueryable<OrganisationType> dbSet)
        //{
        //    return dbSet.Include(ot => ot.Organisations).AsSplitQuery();
        //}

        public async Task<ResultModel<OrganisationType>> CreateNewAsync(
            ICreateRequestModel requestModel
        )
        {
            if (requestModel is not OrganisationTypeCreateRequestModel createRequestModel)
                return ResultModel<OrganisationType>.Failure(
                    ErrorType.Forbidden,
                    "Invalid request model"
                );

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

        public async Task<ResultModel<OrganisationType>> UpdateAsync(
            IUpdateRequestModel requestModel
        )
        {
            if (requestModel is not OrganisationTypeUpdateRequestModel updateRequestModel)
                return ResultModel<OrganisationType>.Failure(
                    ErrorType.Forbidden,
                    "Invalid request model"
                );

            if (!(this.DoesEntityExistAsync(updateRequestModel.Id)).Result.Data)
                return ResultModel<OrganisationType>.Failure(
                    ErrorType.NotFound,
                    "OrganisationType not found"
                );

            return await ServiceHelper.TryAsync<OrganisationType>(async () =>
            {
                //get the entity
                var organisationType = await _dbContext.OrganisationTypes.FirstOrDefaultAsync(ot =>
                    ot.Id == updateRequestModel.Id
                );

                //overwrite properties
                organisationType.Name = updateRequestModel.Name;
                organisationType.Description = updateRequestModel.Description;
                organisationType.UpdatedAt = DateTime.UtcNow;

                //update in db
                var entry = _dbContext.OrganisationTypes.Update(organisationType);
                await _dbContext.SaveChangesAsync();
                return entry.Entity;
            });
        }
    }
}
