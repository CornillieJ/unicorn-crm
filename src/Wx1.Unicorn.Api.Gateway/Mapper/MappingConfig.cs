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
            TypeAdapterConfig<LogisticProgressStatus, LogisticProgressStatusGwDto>
                .NewConfig()
                .PreserveReference(true)
                .MaxDepth(2);

            TypeAdapterConfig<Location, LocationGwDto>
                .NewConfig()
                .PreserveReference(true)
                .MaxDepth(2);


            //Dto to Entity
            TypeAdapterConfig<LogisticProgressStatusGwDto, LogisticProgressStatus>
                .NewConfig()
                .PreserveReference(true)
                .MaxDepth(2);

            TypeAdapterConfig<LocationGwDto, Location>
                .NewConfig()
                .PreserveReference(true)
                .MaxDepth(2);
        }
    }
}
