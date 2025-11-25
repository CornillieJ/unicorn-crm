using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wx1.Unicorn.Api.Crm.Core.Data;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services.Base;
using Wx1.Unicorn.Api.Crm.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Crm.Core.Services
{
    public class AmenitiesService : BaseService<Amenity>, IAmenityService
    {
        public AmenitiesService(ApplicationDbContext dbContext)
        : base(dbContext, dbContext.Amenities) { }

        protected override IQueryable<Amenity> IncludeProperties(
            IQueryable<Amenity> dbSet
        )
        {
            return dbSet;
        }

        public Task<ResultModel<Amenity>> CreateNewAsync(ICreateRequestModel requestModel) =>
            throw new NotImplementedException();

        public Task<ResultModel<Amenity>> UpdateAsync(IUpdateRequestModel requestModel) =>
            throw new NotImplementedException();
    }
}
