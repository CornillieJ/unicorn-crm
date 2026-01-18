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
                .MaxDepth(2)
                .Map(
                    d => d.MeetingIds,
                    s =>
                        (s.LocationMeetings ?? Enumerable.Empty<LocationMeeting>())
                            .Select(m => m.MeetingId)
                            .ToList()
                )
                .Map(
                    d => d.LogisticsWithThisStartLocation,
                    s =>
                        (s.LogisticsWithThisStartLocation ?? Enumerable.Empty<Logistic>())
                            .Select(l => l.Id)
                            .ToList()
                )
                .Map(
                    d => d.LogisticsWithThisEndLocation,
                    s =>
                        (s.LogisticsWithThisEndLocation ?? Enumerable.Empty<Logistic>())
                            .Select(l => l.Id)
                            .ToList()
                );

            //Dto to Entity
            TypeAdapterConfig<LogisticProgressStatusGwDto, LogisticProgressStatus>
                .NewConfig()
                .PreserveReference(true)
                .MaxDepth(2);

            //Entity to Dto
            TypeAdapterConfig<LogisticType, LogisticTypeGwDto>
                .NewConfig()
                .PreserveReference(true)
                .MaxDepth(2);

            //Dto to Entity
            TypeAdapterConfig<LogisticTypeGwDto, LogisticType>
                .NewConfig()
                .PreserveReference(true)
                .MaxDepth(2);
            TypeAdapterConfig<LogisticGwDto, Logistic>
                .NewConfig()
                .PreserveReference(true)
                .MaxDepth(2);
            TypeAdapterConfig<LocationGwDto, Location>
                .NewConfig()
                .PreserveReference(true)
                .MaxDepth(2)
                .Ignore(d => d.LocationMeetings)
                .Ignore(d => d.LogisticsWithThisStartLocation)
                .Ignore(d => d.LogisticsWithThisEndLocation);
        }
    }
}
