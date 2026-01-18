using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Contracts.Dtos;
using Wx1.Unicorn.Api.Gateway.Extensions;
using Wx1.Unicorn.Api.Shared.Controllers.Base;
using Wx1.Unicorn.Api.Shared.Entities.Base;
using Wx1.Unicorn.Api.Shared.Extensions;
using Wx1.Unicorn.Api.Shared.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Gateway.Controllers.Base
{
    public abstract class CrudController<TEntity, TDto, TService> : BaseController
        where TService : IHasCrud<TEntity>
        where TDto : IDto
        where TEntity : BaseEntity
    {
        protected readonly TService Service;
        protected readonly IMapper Mapper;

        protected CrudController(TService service, IMapper mapper)
        {
            Service = service;
            Mapper = mapper;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public virtual async Task<IActionResult> GetAll([FromQuery] List<Guid> ids)
        {
            ResultModel<IEnumerable<TEntity>> result;
            if (ids?.Count > 0)
                result = await Service.GetByIdsAsync(ids);
            else
                result = await Service.GetAllAsync();

            return result.ToActionResult(
                this,
                item => Ok(Mapper.Map<IEnumerable<TEntity>, IEnumerable<TDto>>(item))
            );
        }

        [HttpGet("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public virtual async Task<IActionResult> GetById(Guid id)
        {
            var result = await Service.GetByIdAsync(id);
            return result.ToActionResult(this, item => Ok(Mapper.Map<TEntity, TDto>(item)));
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        public virtual async Task<IActionResult> Create([FromBody] TDto dto)
        {
            var result = await Service.CreateNewAsync(dto.ToCreateRequestModel());
            return result.ToActionResult(
                this,
                created =>
                    CreatedAtAction(
                        nameof(GetById),
                        new { id = created.Id },
                        Mapper.Map<TDto>(created)
                    )
            );
        }

        [HttpPut]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public virtual async Task<IActionResult> Update([FromBody] TDto dto)
        {
            var result = await Service.UpdateAsync(dto.ToUpdateRequestModel());
            return result.ToActionResult(this, updated => Ok(Mapper.Map<TDto>(updated)));
        }

        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public virtual async Task<IActionResult> Delete(Guid id)
        {
            var result = await Service.DeleteAsync(id);
            return result.ToActionResult(this, _ => NoContent());
        }
    }
}
