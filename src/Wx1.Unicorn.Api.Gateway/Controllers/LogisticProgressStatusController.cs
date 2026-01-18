using MapsterMapper;
using Wx1.Unicorn.Api.Contracts.Dtos.Gateway;
using Wx1.Unicorn.Api.Gateway.Controllers.Base;
using Wx1.Unicorn.Api.Gateway.Core.Entities;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;

namespace Wx1.Unicorn.Api.Gateway.Controllers
{
    public class LogisticProgressStatusController
        : CrudController<
            LogisticProgressStatus,
            LogisticProgressStatusGwDto,
            ILogisticProgressStatusService
        >
    {
        public LogisticProgressStatusController(
            ILogisticProgressStatusService service,
            IMapper mapper
        )
            : base(service, mapper) { }
    }
}
