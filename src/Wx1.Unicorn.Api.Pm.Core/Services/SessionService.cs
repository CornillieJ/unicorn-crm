using Wx1.Unicorn.Api.Pm.Core.Data;
using Wx1.Unicorn.Api.Pm.Core.Entities;
using Wx1.Unicorn.Api.Pm.Core.Services.Base;
using Wx1.Unicorn.Api.Pm.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Pm.Core.Services;

public class SessionService : BaseService<Session>, ISessionService
{
    public ISessionTypeService Types { get; }

    public SessionService(ApplicationDbContext dbContext, ISessionTypeService types)
        : base(dbContext, dbContext.Sessions)
    {
        Types = types;
    }


    public Task<ResultModel<Session>> CreateNewAsync(ICreateRequestModel requestModel)
    {
        throw new NotImplementedException();
    }

    public Task<ResultModel<Session>> UpdateAsync(IUpdateRequestModel requestModel)
    {
        throw new NotImplementedException();
    }
}
