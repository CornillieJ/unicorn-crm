using Wx1.Unicorn.Api.Gateway.Core.Services.Models.RequestModels;
namespace Wx1.Unicorn.Api.Gateway.Mappers.Interfaces;

public interface IBaseMapper<TEntity, TDto>
{
    public TDto ToDto(TEntity entity);
    public IEnumerable<TDto> ToDto(IEnumerable<TEntity> entity) => entity.Select(ToDto);
    public ICreateRequestModel ToCreateRequestModel(TDto dto);
    public IUpdateRequestModel ToUpdateRequestModel(TDto dto);
}