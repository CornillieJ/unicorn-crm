using Mapster;
using Wx1.Unicorn.Api.Contracts.Dtos.Gateway;
using Wx1.Unicorn.Api.Gateway.Core.Entities;

namespace Wx1.Unicorn.Api.Gateway.Mapper
{
    public static class MappingConfig
    {
        public static void RegisterMappings()
        {
            //Entity to Dto
            TypeAdapterConfig<Logistic, LogisticGwDto>
                .NewConfig()
                .PreserveReference(true)
                .MaxDepth(2);

            //Dto to Entity
            TypeAdapterConfig<LogisticGwDto, Logistic>
                .NewConfig()
                .PreserveReference(true)
                .MaxDepth(2);
        }
    }
}
