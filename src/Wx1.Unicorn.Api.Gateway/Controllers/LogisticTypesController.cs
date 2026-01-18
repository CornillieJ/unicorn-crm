using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Contracts.Dtos.Gateway;
using Wx1.Unicorn.Api.Contracts.Dtos.Pm;
using Wx1.Unicorn.Api.Gateway.Controllers.Base;
using Wx1.Unicorn.Api.Gateway.Core.Entities;
using Wx1.Unicorn.Api.Gateway.Core.Services;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;
using Wx1.Unicorn.Api.Gateway.Core.Services.Interfaces;

namespace Wx1.Unicorn.Api.Gateway.Controllers
{
    public class LogisticTypesController
        : CrudController<LogisticType, LogisticTypeGwDto, ILogisticTypesService>
    {
        private readonly ILogisticService _logisticService;

        public LogisticTypesController(
            ILogisticTypesService service,
            ILogisticService logisticService,
            IMapper mapper
        )
            : base(service, mapper)
        {
            _logisticService = logisticService;
        }

        [HttpGet("{id:guid}/Logistics")]
        public async Task<IActionResult> GetLogisticsByLogisticTypeId(Guid id)
        {
            var typeResult = await Service.GetByIdAsync(id);
            if (!typeResult.IsSuccess || typeResult.Data == null)
                return NotFound();

            var result = await _logisticService.GetLogisticsByTypeId(id);
            if (!result.IsSuccess)
            {
                return NotFound();
            }

            var dto = Mapper.Map<IEnumerable<LogisticGwDto>>(result.Data ?? []);
            return Ok(dto);
        }
    }
}
