using MapsterMapper;
using Wx1.Unicorn.Api.Contracts.Dtos.Pm;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;
namespace Wx1.Unicorn.Api.Crm.Mappers;

public abstract class BaseMapper<TEntity, TDto> : IMapper<TEntity, TDto>
{
    protected IMapper Mapper { get; }
    protected BaseMapper(IMapper mapper)
    {
        Mapper = mapper;
    }
    public TDto ToDto(TEntity entity)
    {
        try
        {
            return Mapper.Map<TEntity,TDto>(entity);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return default;
        }
    }
    public abstract ICreateRequestModel ToCreateRequestModel(TDto dto);
    public abstract IUpdateRequestModel ToUpdateRequestModel(TDto dto);
}