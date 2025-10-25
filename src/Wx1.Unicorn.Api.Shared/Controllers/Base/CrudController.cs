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
    protected readonly TService _service;
    private readonly IBaseMapper<TEntity, TDto> _mapper;

    protected CrudController(TService service, IBaseMapper<TEntity, TDto> mapper)
    {
        _service = service;
        _mapper = mapper;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public virtual async Task<IActionResult> GetAll()
    {
        var result = await _service.GetAllAsync();
        return result.ToActionResult(this, items => Ok(_mapper.ToDto((IEnumerable<TEntity>)items)));
    }

    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public virtual async Task<IActionResult> GetById(Guid id)
    {
        var result = await _service.GetByIdAsync(id);
        return result.ToActionResult(this, item => Ok(_mapper.ToDto(item)));
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public virtual async Task<IActionResult> Create([FromBody] TDto dto)
    {
        var result = await _service.CreateNewAsync(_mapper.ToCreateRequestModel(dto));
        return result.ToActionResult(
            this,
            created =>
                CreatedAtAction(nameof(GetById), new { id = created.Id }, _mapper.ToDto(created))
        );
    }

    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public virtual async Task<IActionResult> Update(int id, [FromBody] TDto dto)
    {
        var result = await _service.UpdateAsync(_mapper.ToUpdateRequestModel(dto));
        return result.ToActionResult(this, updated => Ok(updated));
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public virtual async Task<IActionResult> Delete(Guid id)
    {
        var result = await _service.DeleteAsync(id);
        return result.ToActionResult(this, _ => NoContent());
    }
}
