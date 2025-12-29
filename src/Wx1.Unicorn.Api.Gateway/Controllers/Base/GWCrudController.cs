using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Contracts.Dtos;
using Wx1.Unicorn.Api.Gateway.Core.Services.Base;
using Wx1.Unicorn.Api.Shared.Controllers.Base;
using Wx1.Unicorn.Api.Shared.Entities.Base;
using Wx1.Unicorn.Api.Shared.Extensions;
using Wx1.Unicorn.Api.Shared.Services.Interfaces;

namespace Wx1.Unicorn.Api.Gateway.Controllers.Base
{
    public abstract class GWCrudController<TEntity, TDto, TService> : BaseController
        where TEntity : BaseEntity
        where TDto : IDto
        where TService : IHasCrud<TEntity>
    {
        protected readonly TService Service;
        protected readonly IMapper Mapper;

        protected GWCrudController(TService service, IMapper mapper)
        {
            Service = service;
            Mapper = mapper;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public virtual async Task<IActionResult> GetAll()
        {
            var result = await Service.GetAllAsync();
            return result.ToActionResult(this, Ok);
        }

        [HttpGet("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public virtual async Task<IActionResult> GetById(Guid id)
        {
            var result = await Service.GetByIdAsync(id);
            return result.ToActionResult(this, Ok);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        public virtual async Task<IActionResult> Create([FromBody] TDto dto)
        {
            var result = await Service.CreateNewAsync(dto.ToCreateRequestModel());
            return result.ToActionResult(this, (dto) => CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto));
        }

        [HttpPut]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public virtual async Task<IActionResult> Update(Guid id, [FromBody] TDto dto)
        {
            if (id != dto.Id)
            {
                return BadRequest("ID in URL does not match ID in request body");
            }
            var result = await Service.UpdateAsync(dto.ToUpdateRequestModel());
            return result.ToActionResult(this, Ok);
        }

        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public virtual async Task<IActionResult> Delete(Guid id)
        {
            var result = await Service.DeleteAsync(id);
            return result.ToActionResult(this, _ => Ok());
        }
    }
}
