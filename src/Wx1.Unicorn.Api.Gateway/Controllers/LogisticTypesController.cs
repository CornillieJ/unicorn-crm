using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Contracts.Dtos.Gateway;
using Wx1.Unicorn.Api.Contracts.Dtos.Pm;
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

        [HttpGet("{id:guid}/Logistics")]
        public async Task<IActionResult> GetLogisticsByLogisticTypeId(Guid id)
        {
            var typeResult = await Service.GetByIdAsync(id);

            if (!typeResult.IsSuccess || typeResult.Data == null)
                return NotFound();

            var logistics = typeResult.Data?.Logistics ?? [];

            // Als je een LogisticGwDto hebt:
            var dto = Mapper.Map<IEnumerable<LogisticGwDto>>(logistics);

            return Ok(dto);
        }
    }
}
