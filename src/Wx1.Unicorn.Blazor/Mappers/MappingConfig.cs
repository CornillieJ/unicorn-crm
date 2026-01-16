using Mapster;
using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Contracts.Dtos.Pm;
using Wx1.Unicorn.Blazor.Models.Crm;
using Wx1.Unicorn.Blazor.Models.Pm;

namespace Wx1.Unicorn.Blazor.Mappers;

public static class MappingConfig
{
    public static void RegisterMappings()
    {
        RegisterCrmMappings();
        RegisterPmMappings();
    }

    public static void RegisterCrmMappings()
    {
        //Entity to Dto
        TypeAdapterConfig<CountryModel, CountryDto>
            .NewConfig()
            .PreserveReference(true)
            .MaxDepth(2);
        TypeAdapterConfig<DepartmentModel, DepartmentDto>
            .NewConfig()
            .PreserveReference(true)
            .MaxDepth(2);
        TypeAdapterConfig<ClearanceLevelModel, ClearanceLevelDto>
            .NewConfig()
            .PreserveReference(true)
            .MaxDepth(2);
        TypeAdapterConfig<
            Wx1.Unicorn.Blazor.Models.Crm.DocumentTypeModel,
            Wx1.Unicorn.Api.Contracts.Dtos.Crm.DocumentTypeDto
        >
            .NewConfig()
            .PreserveReference(true)
            .MaxDepth(2);
        TypeAdapterConfig<HistoryTypeModel, HistoryTypeDto>
            .NewConfig()
            .PreserveReference(true)
            .MaxDepth(2);
        TypeAdapterConfig<InsightTypeModel, InsightTypeDto>
            .NewConfig()
            .PreserveReference(true)
            .MaxDepth(2);
        TypeAdapterConfig<OrganisationTypeModel, OrganisationTypeDto>
            .NewConfig()
            .PreserveReference(true)
            .MaxDepth(2);
        TypeAdapterConfig<OrganisationModel, OrganisationDto>
            .NewConfig()
            .PreserveReference(true)
            .MaxDepth(2);
        TypeAdapterConfig<
            Wx1.Unicorn.Blazor.Models.Crm.DocumentModel,
            Wx1.Unicorn.Api.Contracts.Dtos.Crm.DocumentDto
        >
            .NewConfig()
            .PreserveReference(true)
            .MaxDepth(2);
        TypeAdapterConfig<HistoryModel, HistoryDto>.NewConfig().PreserveReference(true).MaxDepth(2);
        TypeAdapterConfig<InsightModel, InsightDto>.NewConfig().PreserveReference(true).MaxDepth(2);
        TypeAdapterConfig<LicensePlateModel, LicensePlateDto>
            .NewConfig()
            .PreserveReference(true)
            .MaxDepth(2)
            .Map(dest => dest.Plate, src => src.Plate.ToUpper());
        TypeAdapterConfig<PointOfContactModel, PointOfContactDto>
            .NewConfig()
            .PreserveReference(true)
            .MaxDepth(2);
        TypeAdapterConfig<PositionModel, PositionDto>
            .NewConfig()
            .PreserveReference(true)
            .MaxDepth(2);
        TypeAdapterConfig<RelationModel, RelationDto>
            .NewConfig()
            .PreserveReference(true)
            .MaxDepth(2);
        TypeAdapterConfig<ServiceModel, ServiceDto>.NewConfig().PreserveReference(true).MaxDepth(2);
        TypeAdapterConfig<PersonModel, PersonDto>.NewConfig().PreserveReference(true).MaxDepth(3);

        //Dto to Entity
        TypeAdapterConfig<CountryDto, CountryModel>.NewConfig();
        TypeAdapterConfig<DepartmentDto, DepartmentModel>.NewConfig();
        TypeAdapterConfig<ClearanceLevelDto, ClearanceLevelModel>.NewConfig();
        TypeAdapterConfig<
            Wx1.Unicorn.Api.Contracts.Dtos.Crm.DocumentTypeDto,
            Wx1.Unicorn.Blazor.Models.Crm.DocumentTypeModel
        >.NewConfig();
        TypeAdapterConfig<HistoryTypeDto, HistoryTypeModel>.NewConfig();
        TypeAdapterConfig<InsightTypeDto, InsightTypeModel>.NewConfig();
        TypeAdapterConfig<OrganisationTypeDto, OrganisationTypeModel>.NewConfig();
        TypeAdapterConfig<PersonDto, PersonModel>.NewConfig();
        TypeAdapterConfig<OrganisationDto, OrganisationModel>.NewConfig();
        TypeAdapterConfig<
            Wx1.Unicorn.Api.Contracts.Dtos.Crm.DocumentDto,
            Wx1.Unicorn.Blazor.Models.Crm.DocumentModel
        >.NewConfig();
        TypeAdapterConfig<HistoryDto, HistoryModel>.NewConfig();
        TypeAdapterConfig<InsightDto, InsightModel>.NewConfig();
        TypeAdapterConfig<LicensePlateDto, LicensePlateModel>.NewConfig();
        TypeAdapterConfig<PointOfContactDto, PointOfContactModel>.NewConfig();
        TypeAdapterConfig<PositionDto, PositionModel>.NewConfig();
        TypeAdapterConfig<RelationDto, RelationModel>.NewConfig();
        TypeAdapterConfig<ServiceDto, ServiceModel>.NewConfig();
    }

    public static void RegisterPmMappings()
    {
        // Entity to Dto
        TypeAdapterConfig<ClassificationLevelModel, ClassificationLevelDto>
            .NewConfig()
            .PreserveReference(true)
            .MaxDepth(2);
        TypeAdapterConfig<
            Wx1.Unicorn.Blazor.Models.Pm.DocumentModel,
            Wx1.Unicorn.Api.Contracts.Dtos.Pm.DocumentDto
        >
            .NewConfig()
            .PreserveReference(true)
            .MaxDepth(2);
        TypeAdapterConfig<
            Wx1.Unicorn.Blazor.Models.Pm.DocumentTypeModel,
            Wx1.Unicorn.Api.Contracts.Dtos.Pm.DocumentTypeDto
        >
            .NewConfig()
            .PreserveReference(true)
            .MaxDepth(2);
        TypeAdapterConfig<EventModel, EventDto>.NewConfig().PreserveReference(true).MaxDepth(2);
        TypeAdapterConfig<MeetingModel, MeetingDto>.NewConfig().PreserveReference(true).MaxDepth(2);
        TypeAdapterConfig<MeetingRoomModel, MeetingRoomDto>
            .NewConfig()
            .PreserveReference(true)
            .MaxDepth(2);
        TypeAdapterConfig<MeetingTypeModel, MeetingTypeDto>
            .NewConfig()
            .PreserveReference(true)
            .MaxDepth(2);
        TypeAdapterConfig<ProgressStatusModel, ProgressStatusDto>
            .NewConfig()
            .PreserveReference(true)
            .MaxDepth(2);
        TypeAdapterConfig<ProjectModel, ProjectDto>.NewConfig().PreserveReference(true).MaxDepth(2);
        TypeAdapterConfig<ProjectTypeModel, ProjectTypeDto>
            .NewConfig()
            .PreserveReference(true)
            .MaxDepth(2);
        TypeAdapterConfig<RequestStatusModel, RequestStatusDto>
            .NewConfig()
            .PreserveReference(true)
            .MaxDepth(2);
        TypeAdapterConfig<SecurityLevelModel, SecurityLevelDto>
            .NewConfig()
            .PreserveReference(true)
            .MaxDepth(2);
        TypeAdapterConfig<SessionModel, SessionDto>.NewConfig().PreserveReference(true).MaxDepth(2);
        TypeAdapterConfig<SessionTypeModel, SessionTypeDto>
            .NewConfig()
            .PreserveReference(true)
            .MaxDepth(2);
        TypeAdapterConfig<TopicModel, TopicDto>.NewConfig().PreserveReference(true).MaxDepth(2);

        // Dto to Entity
        TypeAdapterConfig<ClassificationLevelDto, ClassificationLevelModel>
            .NewConfig()
            .PreserveReference(true)
            .MaxDepth(2);
        TypeAdapterConfig<
            Wx1.Unicorn.Api.Contracts.Dtos.Pm.DocumentDto,
            Wx1.Unicorn.Blazor.Models.Pm.DocumentModel
        >
            .NewConfig()
            .PreserveReference(true)
            .MaxDepth(2);
        TypeAdapterConfig<
            Wx1.Unicorn.Api.Contracts.Dtos.Pm.DocumentTypeDto,
            Wx1.Unicorn.Blazor.Models.Pm.DocumentTypeModel
        >
            .NewConfig()
            .PreserveReference(true)
            .MaxDepth(2);
        TypeAdapterConfig<EventDto, EventModel>.NewConfig().PreserveReference(true).MaxDepth(2);
        TypeAdapterConfig<MeetingDto, MeetingModel>.NewConfig().PreserveReference(true).MaxDepth(2);
        TypeAdapterConfig<MeetingRoomDto, MeetingRoomModel>
            .NewConfig()
            .PreserveReference(true)
            .MaxDepth(2);
        TypeAdapterConfig<MeetingTypeDto, MeetingTypeModel>
            .NewConfig()
            .PreserveReference(true)
            .MaxDepth(2);
        TypeAdapterConfig<ProgressStatusDto, ProgressStatusModel>
            .NewConfig()
            .PreserveReference(true)
            .MaxDepth(2);
        TypeAdapterConfig<ProjectDto, ProjectModel>.NewConfig().PreserveReference(true).MaxDepth(2);
        TypeAdapterConfig<ProjectTypeDto, ProjectTypeModel>
            .NewConfig()
            .PreserveReference(true)
            .MaxDepth(2);
        TypeAdapterConfig<RequestStatusDto, RequestStatusModel>
            .NewConfig()
            .PreserveReference(true)
            .MaxDepth(2);
        TypeAdapterConfig<SecurityLevelDto, SecurityLevelModel>
            .NewConfig()
            .PreserveReference(true)
            .MaxDepth(2);
        TypeAdapterConfig<SessionDto, SessionModel>.NewConfig().PreserveReference(true).MaxDepth(2);
        TypeAdapterConfig<SessionTypeDto, SessionTypeModel>
            .NewConfig()
            .PreserveReference(true)
            .MaxDepth(2);
        TypeAdapterConfig<TopicDto, TopicModel>.NewConfig().PreserveReference(true).MaxDepth(2);
        TypeAdapterConfig<
            Wx1.Unicorn.Api.Contracts.Dtos.Pm.DocumentTypeDto,
            Wx1.Unicorn.Blazor.Models.Pm.DocumentTypeModel
        >.NewConfig();
        TypeAdapterConfig<
            Wx1.Unicorn.Api.Contracts.Dtos.Pm.DocumentDto,
            Wx1.Unicorn.Blazor.Models.Pm.DocumentModel
        >.NewConfig();
        TypeAdapterConfig<ProjectDto, ProjectModel>.NewConfig();
        TypeAdapterConfig<SessionDto, SessionModel>.NewConfig();
        TypeAdapterConfig<MeetingDto, MeetingModel>.NewConfig();
    }
}
