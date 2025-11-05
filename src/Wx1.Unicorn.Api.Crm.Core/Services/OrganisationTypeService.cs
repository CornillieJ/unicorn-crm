using Microsoft.EntityFrameworkCore;
using Wx1.Unicorn.Api.Crm.Core.Data;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services.Base;
using Wx1.Unicorn.Api.Crm.Core.Services.Interfaces;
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

        public Task<ResultModel<OrganisationType>> CreateNewAsync(ICreateRequestModel requestModel)
        {
            throw new NotImplementedException();
        }

        public Task<ResultModel<OrganisationType>> UpdateAsync(IUpdateRequestModel requestModel)
        {
            throw new NotImplementedException();
        }
    }
}
