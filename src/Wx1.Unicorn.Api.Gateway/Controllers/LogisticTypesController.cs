using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Contracts.Dtos.Gateway;
using Wx1.Unicorn.Api.Gateway.Controllers.Base;
using Wx1.Unicorn.Api.Gateway.Core.Entities;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;

namespace Wx1.Unicorn.Api.Gateway.Controllers
{
    public class LogisticTypesController
        : CrudController<LogisticType, LogisticTypeGwDto, ILogisticTypesService>
    {
        public LogisticTypesController(ILogisticTypesService service, IMapper mapper)
            : base(service, mapper) { }
    }
}
