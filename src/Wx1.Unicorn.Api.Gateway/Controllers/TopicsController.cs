using Wx1.Unicorn.Api.Contracts.Dtos.Pm;
using Wx1.Unicorn.Api.Gateway.Controllers.Base;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;

namespace Wx1.Unicorn.Api.Gateway.Controllers;

public class TopicsController : PassThroughController<TopicDto>
{
    public TopicsController(IApiService apiService)
        : base(apiService, "api/topics", "http://localhost:5085/") { }
}
