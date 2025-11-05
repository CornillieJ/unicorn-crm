using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Shared.Entities.Base;
using Wx1.Unicorn.Api.Shared.Extensions;
using Wx1.Unicorn.Api.Shared.Mappers.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Interfaces;

namespace Wx1.Unicorn.Api.Shared.Controllers.Base;

public abstract class CrudController<TEntity, TDto, TService> : BaseController
    where TService : IHasCrud<TEntity>
    where TEntity : BaseEntity
{
    protected readonly TService Service;
    protected readonly IMapper<TEntity, TDto> Mapper;

    protected CrudController(TService service, IMapper<TEntity, TDto> mapper)
    {
        Service = service;
        Mapper = mapper;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public virtual async Task<IActionResult> GetAll()
    {
        var result = await Service.GetAllAsync();
        return result.ToActionResult(this, items => Ok(Mapper.ToDto(items)));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public virtual async Task<IActionResult> GetById(Guid id)
    {
        var result = await Service.GetByIdAsync(id);
        return result.ToActionResult(this, item => Ok(Mapper.ToDto(item)));
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public virtual async Task<IActionResult> Create([FromBody] TDto dto)
    {
        var result = await Service.CreateNewAsync(Mapper.ToCreateRequestModel(dto));
        return result.ToActionResult(
            this,
            created =>
                CreatedAtAction(nameof(GetById), new { id = created.Id }, Mapper.ToDto(created))
        );
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public virtual async Task<IActionResult> Update(Guid id, [FromBody] TDto dto)
    {
        var result = await Service.UpdateAsync(Mapper.ToUpdateRequestModel(dto));
        return result.ToActionResult(this, updated => Ok(Mapper.ToDto(updated)));
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public virtual async Task<IActionResult> Delete(Guid id)
    {
        var result = await Service.DeleteAsync(id);
        return result.ToActionResult(this, _ => NoContent());
    }
}
