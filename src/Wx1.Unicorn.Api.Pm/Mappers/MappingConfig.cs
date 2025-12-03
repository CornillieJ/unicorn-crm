using Wx1.Unicorn.Api.Contracts.Dtos.Pm;
using Wx1.Unicorn.Api.Pm.Core.Entities;

namespace Wx1.Unicorn.Api.Pm.Mappers;

using Mapster;

public static class MappingConfig
{
    public static void RegisterMappings()
    {
        // Entity to Dto
        TypeAdapterConfig<ClassificationLevel, ClassificationLevelDto>
            .NewConfig()
            .PreserveReference(true)
            .MaxDepth(2);
        TypeAdapterConfig<Document, DocumentDto>.NewConfig().PreserveReference(true).MaxDepth(2);
        TypeAdapterConfig<DocumentType, DocumentTypeDto>
            .NewConfig()
            .PreserveReference(true)
            .MaxDepth(2);
        TypeAdapterConfig<Event, EventDto>.NewConfig().PreserveReference(true).MaxDepth(2);
        TypeAdapterConfig<Meeting, MeetingDto>.NewConfig().PreserveReference(true).MaxDepth(2);
        TypeAdapterConfig<MeetingRoom, MeetingRoomDto>
            .NewConfig()
            .PreserveReference(true)
            .MaxDepth(2);
        TypeAdapterConfig<MeetingType, MeetingTypeDto>
            .NewConfig()
            .PreserveReference(true)
            .MaxDepth(2);
        TypeAdapterConfig<ProgressStatus, ProgressStatusDto>
            .NewConfig()
            .PreserveReference(true)
            .MaxDepth(2);
        TypeAdapterConfig<Project, ProjectDto>.NewConfig().PreserveReference(true).MaxDepth(2);
        TypeAdapterConfig<ProjectStatus, ProjectStatusDto>
            .NewConfig()
            .PreserveReference(true)
            .MaxDepth(2);
        TypeAdapterConfig<ProjectType, ProjectTypeDto>
            .NewConfig()
            .PreserveReference(true)
            .MaxDepth(2);
        TypeAdapterConfig<RequestStatus, RequestStatusDto>
            .NewConfig()
            .PreserveReference(true)
            .MaxDepth(2);
        TypeAdapterConfig<SecurityLevel, SecurityLevelDto>
            .NewConfig()
            .PreserveReference(true)
            .MaxDepth(2);
        TypeAdapterConfig<Session, SessionDto>.NewConfig().PreserveReference(true).MaxDepth(2);
        TypeAdapterConfig<SessionType, SessionTypeDto>
            .NewConfig()
            .PreserveReference(true)
            .MaxDepth(2);
        TypeAdapterConfig<Topic, TopicDto>.NewConfig().PreserveReference(true).MaxDepth(2);

        // Dto to Entity
        TypeAdapterConfig<ClassificationLevelDto, ClassificationLevel>
            .NewConfig()
            .PreserveReference(true)
            .MaxDepth(2);
        TypeAdapterConfig<DocumentDto, Document>.NewConfig().PreserveReference(true).MaxDepth(2);
        TypeAdapterConfig<DocumentTypeDto, DocumentType>
            .NewConfig()
            .PreserveReference(true)
            .MaxDepth(2);
        TypeAdapterConfig<EventDto, Event>.NewConfig().PreserveReference(true).MaxDepth(2);
        TypeAdapterConfig<MeetingDto, Meeting>.NewConfig().PreserveReference(true).MaxDepth(2);
        TypeAdapterConfig<MeetingRoomDto, MeetingRoom>
            .NewConfig()
            .PreserveReference(true)
            .MaxDepth(2);
        TypeAdapterConfig<MeetingTypeDto, MeetingType>
            .NewConfig()
            .PreserveReference(true)
            .MaxDepth(2);
        TypeAdapterConfig<ProgressStatusDto, ProgressStatus>
            .NewConfig()
            .PreserveReference(true)
            .MaxDepth(2);
        TypeAdapterConfig<ProjectDto, Project>.NewConfig().PreserveReference(true).MaxDepth(2);
        TypeAdapterConfig<ProjectStatusDto, ProjectStatus>
            .NewConfig()
            .PreserveReference(true)
            .MaxDepth(2);
        TypeAdapterConfig<ProjectTypeDto, ProjectType>
            .NewConfig()
            .PreserveReference(true)
            .MaxDepth(2);
        TypeAdapterConfig<RequestStatusDto, RequestStatus>
            .NewConfig()
            .PreserveReference(true)
            .MaxDepth(2);
        TypeAdapterConfig<SecurityLevelDto, SecurityLevel>
            .NewConfig()
            .PreserveReference(true)
            .MaxDepth(2);
        TypeAdapterConfig<SessionDto, Session>.NewConfig().PreserveReference(true).MaxDepth(2);
        TypeAdapterConfig<SessionTypeDto, SessionType>
            .NewConfig()
            .PreserveReference(true)
            .MaxDepth(2);
        TypeAdapterConfig<TopicDto, Topic>.NewConfig().PreserveReference(true).MaxDepth(2);
        TypeAdapterConfig<DocumentTypeDto, DocumentType>.NewConfig();
        TypeAdapterConfig<DocumentDto, Document>.NewConfig();
        TypeAdapterConfig<ProjectDto, Project>.NewConfig();
        TypeAdapterConfig<SessionDto, Session>.NewConfig();
        TypeAdapterConfig<MeetingDto, Meeting>.NewConfig();
    }
}
