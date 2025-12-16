using Microsoft.EntityFrameworkCore;
using Wx1.Unicorn.Api.Pm.Core.Data;
using Wx1.Unicorn.Api.Pm.Core.Entities;
using Wx1.Unicorn.Api.Pm.Core.Services.Base;
using Wx1.Unicorn.Api.Pm.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Pm.Core.Services;

public class SecurityService : BaseService<SecurityLevel>, ISecurityService
{
    public SecurityService(ApplicationDbContext dbContext) : base(dbContext, dbContext.SecurityLevels)
    {
    }
    
    public Task<ResultModel<SecurityLevel>> CreateNewAsync(ICreateRequestModel requestModel)
    {
        throw new NotImplementedException();
    }
    
    public Task<ResultModel<SecurityLevel>> UpdateAsync(IUpdateRequestModel requestModel)
    {
        throw new NotImplementedException();
    }
}
