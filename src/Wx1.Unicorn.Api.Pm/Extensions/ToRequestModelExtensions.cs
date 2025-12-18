using Wx1.Unicorn.Api.Contracts.Dtos;
using Wx1.Unicorn.Api.Contracts.Dtos.Pm;
using Wx1.Unicorn.Api.Pm.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;

namespace Wx1.Unicorn.Api.Pm.Extensions;

public static class ToRequestModelExtensions
{
    public static ICreateRequestModel ToCreateRequestModel(this IDto dto)
    {
        if (dto == null)
            return null;

        return dto switch
        {
            ClassificationLevelDto => dto.ToCreateRequestModel(),
            DocumentDto => dto.ToCreateRequestModel(),
            DocumentTypeDto => dto.ToCreateRequestModel(),
            EventDto => dto.ToCreateRequestModel(),
            MeetingDto => dto.ToCreateRequestModel(),
            MeetingRoomDto => dto.ToCreateRequestModel(),
            MeetingTypeDto m => m.ToCreateRequestModel(),
            ProgressStatusDto => dto.ToCreateRequestModel(),
            ProjectDto => dto.ToCreateRequestModel(),
            ProjectStatusDto => dto.ToCreateRequestModel(),
            ProjectTypeDto => dto.ToCreateRequestModel(),
            RequestStatusDto => dto.ToCreateRequestModel(),
            SecurityLevelDto => dto.ToCreateRequestModel(),
            SessionDto => dto.ToCreateRequestModel(),
            SessionTypeDto => dto.ToCreateRequestModel(),
            TopicDto => dto.ToCreateRequestModel(),
            _ => throw new NotImplementedException(
                $"Mapping not implemented for {dto.GetType().Name}"
            ),
        };
    }

    public static IUpdateRequestModel ToUpdateRequestModel(this IDto dto)
    {
        if (dto == null)
            return null;

        return dto switch
        {
            ClassificationLevelDto => dto.ToUpdateRequestModel(),
            DocumentDto => dto.ToUpdateRequestModel(),
            DocumentTypeDto => dto.ToUpdateRequestModel(),
            EventDto => dto.ToUpdateRequestModel(),
            MeetingDto => dto.ToUpdateRequestModel(),
            MeetingRoomDto => dto.ToUpdateRequestModel(),
            MeetingTypeDto m => m.ToUpdateRequestModel(),
            ProgressStatusDto => dto.ToUpdateRequestModel(),
            ProjectDto => dto.ToUpdateRequestModel(),
            ProjectStatusDto => dto.ToUpdateRequestModel(),
            ProjectTypeDto => dto.ToUpdateRequestModel(),
            RequestStatusDto => dto.ToUpdateRequestModel(),
            SecurityLevelDto => dto.ToUpdateRequestModel(),
            SessionDto => dto.ToUpdateRequestModel(),
            SessionTypeDto => dto.ToUpdateRequestModel(),
            TopicDto => dto.ToUpdateRequestModel(),
            _ => throw new NotImplementedException(
                $"Mapping not implemented for {dto.GetType().Name}"
            ),
        };
    }

    // ClassificationLevelDto
    public static ICreateRequestModel ToCreateRequestModel(this ClassificationLevelDto dto)
    {
        if (dto == null)
            return null;

        return new ClassificationLevelCreateRequestModel
        {
            Name = dto.Name,
            Description = dto.Description,
        };
    }

    public static IUpdateRequestModel ToUpdateRequestModel(this ClassificationLevelDto dto)
    {
        if (dto == null)
            return null;

        return new ClassificationLevelUpdateRequestModel
        {
            Id = dto.Id,
            Name = dto.Name,
            Description = dto.Description,
        };
    }

    // DocumentTypeDto and DocumentDto methods are defined later in the file

    // EventDto
    public static ICreateRequestModel ToCreateRequestModel(this EventDto dto)
    {
        if (dto == null)
            return null;

        return new EventCreateRequestModel
        {
            Name = dto.Name,
            Description = dto.Description,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            ProjectId = dto.Project?.Id ?? Guid.Empty,
        };
    }

    public static IUpdateRequestModel ToUpdateRequestModel(this EventDto dto)
    {
        if (dto == null)
            return null;

        return new EventUpdateRequestModel
        {
            Id = dto.Id,
            Name = dto.Name,
            Description = dto.Description,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            ProjectId = dto.Project?.Id ?? Guid.Empty,
        };
    }

    // MeetingDto
    public static ICreateRequestModel ToCreateRequestModel(this MeetingDto dto)
    {
        if (dto == null)
            return null;

        return new MeetingCreateRequestModel
        {
            Name = dto.Name,
            Description = dto.Description,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            MeetingRoomId = dto.MeetingRoom?.Id ?? Guid.Empty,
            MeetingTypeId = dto.MeetingType?.Id ?? Guid.Empty,
            EventId = dto.Event?.Id ?? Guid.Empty,
            ClassificationLevelId = dto.ClassificationLevel?.Id ?? Guid.Empty,
            DocumentIds = dto.Documents?.Select(d => d.Id) ?? [],
            ExtraRequirements = dto.ExtraRequirements,
            ProgressStatusId = dto.ProgressStatus?.Id ?? Guid.Empty,
            RequestStatusId = dto.RequestStatus?.Id ?? Guid.Empty,
            SecurityLevelId = dto.SecurityLevel?.Id ?? Guid.Empty,
            SessionIds = dto.Sessions?.Select(s => s.Id) ?? [],
            TopicIds = dto.Topics?.Select(t => t.Id) ?? [],
        };
    }

    public static IUpdateRequestModel ToUpdateRequestModel(this MeetingDto dto)
    {
        if (dto == null)
            return null;

        return new MeetingUpdateRequestModel
        {
            Name = dto.Name,
            Description = dto.Description,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            MeetingRoomId = dto.MeetingRoom?.Id ?? Guid.Empty,
            MeetingTypeId = dto.MeetingType?.Id ?? Guid.Empty,
            EventId = dto.Event?.Id ?? Guid.Empty,
            ClassificationLevelId = dto.ClassificationLevel?.Id ?? Guid.Empty,
            DocumentIds = dto.Documents?.Select(d => d.Id) ?? [],
            ExtraRequirements = dto.ExtraRequirements,
            ProgressStatusId = dto.ProgressStatus?.Id ?? Guid.Empty,
            RequestStatusId = dto.RequestStatus?.Id ?? Guid.Empty,
            SecurityLevelId = dto.SecurityLevel?.Id ?? Guid.Empty,
            SessionIds = dto.Sessions?.Select(s => s.Id) ?? [],
            TopicIds = dto.Topics?.Select(t => t.Id) ?? [],
        };
    }

    // MeetingRoomDto
    public static ICreateRequestModel ToCreateRequestModel(this MeetingRoomDto dto)
    {
        if (dto == null)
            return null;

        return new MeetingRoomCreateRequestModel
        {
            Name = dto.Name,
            Description = dto.Description,
            AmountOfSeats = dto.Capacity,
            MeetingIds = dto.Meetings?.Select(m => m.Id) ?? [],
        };
    }

    public static IUpdateRequestModel ToUpdateRequestModel(this MeetingRoomDto dto)
    {
        if (dto == null)
            return null;

        return new MeetingRoomUpdateRequestModel
        {
            Id = dto.Id,
            Name = dto.Name,
            Description = dto.Description,
            AmountOfSeats = dto.Capacity,
            MeetingIds = dto.Meetings?.Select(m => m.Id) ?? [],
        };
    }

    // MeetingTypeDto
    public static ICreateRequestModel ToCreateRequestModel(this MeetingTypeDto dto)
    {
        if (dto == null)
            return null;

        return new MeetingTypeCreateRequestModel { Name = dto.Name, Description = dto.Description };
    }

    public static IUpdateRequestModel ToUpdateRequestModel(this MeetingTypeDto dto)
    {
        if (dto == null)
            return null;

        return new MeetingTypeUpdateRequestModel
        {
            Id = dto.Id,
            Name = dto.Name,
            Description = dto.Description,
        };
    }

    // ProgressStatusDto
    public static ICreateRequestModel ToCreateRequestModel(this ProgressStatusDto dto)
    {
        if (dto == null)
            return null;

        return new ProgressStatusCreateRequestModel
        {
            Name = dto.Name,
            Description = dto.Description,
        };
    }

    public static IUpdateRequestModel ToUpdateRequestModel(this ProgressStatusDto dto)
    {
        if (dto == null)
            return null;

        return new ProgressStatusUpdateRequestModel
        {
            Id = dto.Id,
            Name = dto.Name,
            Description = dto.Description,
        };
    }

    // ProjectDto
    public static ICreateRequestModel ToCreateRequestModel(this ProjectDto dto)
    {
        if (dto == null)
            return null;

        return new ProjectCreateRequestModel
        {
            Name = dto.Name,
            Description = dto.Description,
            GeographicZone = dto.GeographicZone,
            ProjectTypeId = dto.ProjectType?.Id ?? Guid.Empty,
            ProjectStatusId = dto.ProjectStatus?.Id ?? Guid.Empty,
            ProgressStatusId = dto.ProgressStatus?.Id ?? Guid.Empty,
            RequestStatusId = dto.RequestStatus?.Id ?? Guid.Empty,
            EventIds = dto.Events?.Select(e => e.Id) ?? [],
            TopicIds = dto.Topics?.Select(t => t.Id) ?? [],
            DocumentIds = dto.Documents?.Select(d => d.Id) ?? [],
        };
    }

    public static IUpdateRequestModel ToUpdateRequestModel(this ProjectDto dto)
    {
        if (dto == null)
            return null;

        return new ProjectUpdateRequestModel
        {
            Id = dto.Id,
            Name = dto.Name,
            Description = dto.Description,
            GeographicZone = dto.GeographicZone,
            ProjectTypeId = dto.ProjectType?.Id ?? Guid.Empty,
            ProjectStatusId = dto.ProjectStatus?.Id ?? Guid.Empty,
            ProgressStatusId = dto.ProgressStatus?.Id ?? Guid.Empty,
            RequestStatusId = dto.RequestStatus?.Id ?? Guid.Empty,
            EventIds = dto.Events?.Select(e => e.Id) ?? [],
            TopicIds = dto.Topics?.Select(t => t.Id) ?? [],
            DocumentIds = dto.Documents?.Select(d => d.Id) ?? [],
        };
    }

    // ProjectStatusDto
    public static ICreateRequestModel ToCreateRequestModel(this ProjectStatusDto dto)
    {
        if (dto == null)
            return null;

        return new ProjectStatusCreateRequestModel
        {
            Name = dto.Name,
            Description = dto.Description,
        };
    }

    public static IUpdateRequestModel ToUpdateRequestModel(this ProjectStatusDto dto)
    {
        if (dto == null)
            return null;

        return new ProjectStatusUpdateRequestModel
        {
            Id = dto.Id,
            Name = dto.Name,
            Description = dto.Description,
        };
    }

    // ProjectTypeDto
    public static ICreateRequestModel ToCreateRequestModel(this ProjectTypeDto dto)
    {
        if (dto == null)
            return null;

        return new ProjectTypeCreateRequestModel { Name = dto.Name, Description = dto.Description };
    }

    public static IUpdateRequestModel ToUpdateRequestModel(this ProjectTypeDto dto)
    {
        if (dto == null)
            return null;

        return new ProjectTypeUpdateRequestModel
        {
            Id = dto.Id,
            Name = dto.Name,
            Description = dto.Description,
        };
    }

    // RequestStatusDto
    public static ICreateRequestModel ToCreateRequestModel(this RequestStatusDto dto)
    {
        if (dto == null)
            return null;

        return new RequestStatusCreateRequestModel
        {
            Name = dto.Name,
            Description = dto.Description,
        };
    }

    public static IUpdateRequestModel ToUpdateRequestModel(this RequestStatusDto dto)
    {
        if (dto == null)
            return null;

        return new RequestStatusUpdateRequestModel
        {
            Id = dto.Id,
            Name = dto.Name,
            Description = dto.Description,
        };
    }

    // SecurityLevelDto
    public static ICreateRequestModel ToCreateRequestModel(this SecurityLevelDto dto)
    {
        if (dto == null)
            return null;

        return new SecurityLevelCreateRequestModel
        {
            Name = dto.Name,
            Description = dto.Description,
        };
    }

    public static IUpdateRequestModel ToUpdateRequestModel(this SecurityLevelDto dto)
    {
        if (dto == null)
            return null;

        return new SecurityLevelUpdateRequestModel
        {
            Id = dto.Id,
            Name = dto.Name,
            Description = dto.Description,
        };
    }

    // SessionDto
    public static ICreateRequestModel ToCreateRequestModel(this SessionDto dto)
    {
        if (dto == null)
            return null;

        return new SessionCreateRequestModel
        {
            Name = dto.Name,
            Description = dto.Description,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            SessionTypeId = dto.SessionType?.Id ?? Guid.Empty,
            ProgressStatusId = dto.ProgressStatus?.Id ?? Guid.Empty,
            RequestStatusId = dto.RequestStatus?.Id ?? Guid.Empty,
            MeetingId = dto.Meeting?.Id ?? Guid.Empty,
            TopicId = dto.Topic?.Id ?? Guid.Empty,
        };
    }

    public static IUpdateRequestModel ToUpdateRequestModel(this SessionDto dto)
    {
        if (dto == null)
            return null;

        return new SessionUpdateRequestModel
        {
            Id = dto.Id,
            Name = dto.Name,
            Description = dto.Description,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            SessionTypeId = dto.SessionType?.Id ?? Guid.Empty,
            ProgressStatusId = dto.ProgressStatus?.Id ?? Guid.Empty,
            RequestStatusId = dto.RequestStatus?.Id ?? Guid.Empty,
            MeetingId = dto.Meeting?.Id ?? Guid.Empty,
            TopicId = dto.Topic?.Id ?? Guid.Empty,
        };
    }

    // SessionTypeDto
    public static ICreateRequestModel ToCreateRequestModel(this SessionTypeDto dto)
    {
        if (dto == null)
            return null;

        return new SessionTypeCreateRequestModel { Name = dto.Name, Description = dto.Description };
    }

    public static IUpdateRequestModel ToUpdateRequestModel(this SessionTypeDto dto)
    {
        if (dto == null)
            return null;

        return new SessionTypeUpdateRequestModel
        {
            Id = dto.Id,
            Name = dto.Name,
            Description = dto.Description,
        };
    }

    // TopicDto
    public static ICreateRequestModel ToCreateRequestModel(this TopicDto dto)
    {
        if (dto == null)
            return null;

        return new TopicCreateRequestModel
        {
            Name = dto.Name,
            Description = dto.Description,
            SessionIds = dto.Sessions?.Select(s => s.Id) ?? [],
            ProjectIds = dto.Projects?.Select(p => p.Id) ?? [],
            MeetingIds = dto.Meetings?.Select(m => m.Id) ?? [],
        };
    }

    public static IUpdateRequestModel ToUpdateRequestModel(this TopicDto dto)
    {
        if (dto == null)
            return null;

        return new TopicUpdateRequestModel
        {
            Id = dto.Id,
            Name = dto.Name,
            Description = dto.Description,
            SessionIds = dto.Sessions?.Select(s => s.Id) ?? [],
            ProjectIds = dto.Projects?.Select(p => p.Id) ?? [],
            MeetingIds = dto.Meetings?.Select(m => m.Id) ?? [],
        };
    }

    // DocumentDto
    public static ICreateRequestModel ToCreateRequestModel(this DocumentDto dto)
    {
        if (dto == null)
            return null;

        return new DocumentCreateRequestModel
        {
            Name = dto.Name,
            Description = dto.Description,
            TypeId = dto.TypeId,
            MeetingIds = dto.Meetings?.Select(m => m.Id) ?? [],
            ContentType = dto.ContentType,
            DocumentUrl = dto.DocumentUrl,
            ProjectIds = dto.Projects?.Select(p => p.Id) ?? [],
        };
    }

    public static IUpdateRequestModel ToUpdateRequestModel(this DocumentDto dto)
    {
        if (dto == null)
            return null;

        return new DocumentUpdateRequestModel
        {
            Id = dto.Id,
            Name = dto.Name,
            Description = dto.Description,
            TypeId = dto.TypeId,
            MeetingIds = dto.Meetings?.Select(m => m.Id) ?? [],
            ContentType = dto.ContentType,
            DocumentUrl = dto.DocumentUrl,
            ProjectIds = dto.Projects?.Select(p => p.Id) ?? [],
        };
    }

    // DocumentTypeDto
    public static ICreateRequestModel ToCreateRequestModel(this DocumentTypeDto dto)
    {
        if (dto == null)
            return null;

        return new DocumentTypeCreateRequestModel
        {
            Name = dto.Name,
            Description = dto.Description,
        };
    }

    public static IUpdateRequestModel ToUpdateRequestModel(this DocumentTypeDto dto)
    {
        if (dto == null)
            return null;

        return new DocumentTypeUpdateRequestModel
        {
            Id = dto.Id,
            Name = dto.Name,
            Description = dto.Description,
        };
    }
}
