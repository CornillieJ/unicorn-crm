using Wx1.Unicorn.Api.Contracts.Dtos;
using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Contracts.Dtos.Pm;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;
using Wx1.Unicorn.Api.Pm.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;

namespace Wx1.Unicorn.Api.Gateway.Extensions
{
    public static class ToRequestModelExtensions
    {
        public static ICreateRequestModel ToCreateRequestModel(this IDto dto)
        {
            if (dto == null)
                return null;

            return dto switch
            {
                AmenityDto a => a.ToCreateRequestModel(),
                ApplicationUserDto a => a.ToCreateRequestModel(),
                ClearanceLevelDto c => c.ToCreateRequestModel(),
                CountryDto c => c.ToCreateRequestModel(),
                DepartmentDto d => d.ToCreateRequestModel(),
                Contracts.Dtos.Crm.DocumentDto d => d.ToCreateRequestModel(),
                SimpleDocumentDto sd => sd.ToCreateRequestModel(),
                Contracts.Dtos.Crm.DocumentTypeDto d => d.ToCreateRequestModel(),
                HistoryDto h => h.ToCreateRequestModel(),
                HistoryTypeDto h => h.ToCreateRequestModel(),
                InsightDto i => i.ToCreateRequestModel(),
                InsightTypeDto i => i.ToCreateRequestModel(),
                LicensePlateDto l => l.ToCreateRequestModel(),
                OrganisationDto o => o.ToCreateRequestModel(),
                OrganisationTypeDto o => o.ToCreateRequestModel(),
                PersonDto p => p.ToCreateRequestModel(),
                PointOfContactDto p => p.ToCreateRequestModel(),
                PositionDto p => p.ToCreateRequestModel(),
                RelationDto r => r.ToCreateRequestModel(),
                ServiceDto s => s.ToCreateRequestModel(),
                ClassificationLevelDto c => c.ToCreateRequestModel(),
                Contracts.Dtos.Pm.DocumentDto d => d.ToCreateRequestModel(),
                Contracts.Dtos.Pm.DocumentTypeDto d => d.ToCreateRequestModel(),
                EventDto e => e.ToCreateRequestModel(),
                MeetingDto m => m.ToCreateRequestModel(),
                MeetingRoomDto m => m.ToCreateRequestModel(),
                MeetingTypeDto m => m.ToCreateRequestModel(),
                ProgressStatusDto p => p.ToCreateRequestModel(),
                ProjectDto p => p.ToCreateRequestModel(),
                ProjectStatusDto p => p.ToCreateRequestModel(),
                ProjectTypeDto p => p.ToCreateRequestModel(),
                RequestStatusDto r => r.ToCreateRequestModel(),
                SecurityLevelDto s => s.ToCreateRequestModel(),
                SessionDto s => s.ToCreateRequestModel(),
                SessionTypeDto s => s.ToCreateRequestModel(),
                TopicDto t => t.ToCreateRequestModel(),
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
                AmenityDto a => a.ToUpdateRequestModel(),
                ApplicationUserDto a => a.ToUpdateRequestModel(),
                ClearanceLevelDto c => c.ToUpdateRequestModel(),
                CountryDto c => c.ToUpdateRequestModel(),
                DepartmentDto d => d.ToUpdateRequestModel(),
                Contracts.Dtos.Crm.DocumentDto d => d.ToUpdateRequestModel(),
                SimpleDocumentDto sd => sd.ToUpdateRequestModel(),
                Contracts.Dtos.Crm.DocumentTypeDto d => d.ToUpdateRequestModel(),
                HistoryDto h => h.ToUpdateRequestModel(),
                HistoryTypeDto h => h.ToUpdateRequestModel(),
                InsightDto i => i.ToUpdateRequestModel(),
                InsightTypeDto i => i.ToUpdateRequestModel(),
                LicensePlateDto l => l.ToUpdateRequestModel(),
                OrganisationDto o => o.ToUpdateRequestModel(),
                OrganisationTypeDto o => o.ToUpdateRequestModel(),
                PersonDto p => p.ToUpdateRequestModel(),
                PointOfContactDto p => p.ToUpdateRequestModel(),
                PositionDto p => p.ToUpdateRequestModel(),
                RelationDto r => r.ToUpdateRequestModel(),
                ServiceDto s => s.ToUpdateRequestModel(),
                ClassificationLevelDto c => c.ToUpdateRequestModel(),
                Contracts.Dtos.Pm.DocumentDto d => d.ToUpdateRequestModel(),
                Contracts.Dtos.Pm.DocumentTypeDto d => d.ToUpdateRequestModel(),
                EventDto e => e.ToUpdateRequestModel(),
                MeetingDto m => m.ToUpdateRequestModel(),
                MeetingRoomDto m => m.ToUpdateRequestModel(),
                MeetingTypeDto m => m.ToUpdateRequestModel(),
                ProgressStatusDto p => p.ToUpdateRequestModel(),
                ProjectDto p => p.ToUpdateRequestModel(),
                ProjectStatusDto p => p.ToUpdateRequestModel(),
                ProjectTypeDto p => p.ToUpdateRequestModel(),
                RequestStatusDto r => r.ToUpdateRequestModel(),
                SecurityLevelDto s => s.ToUpdateRequestModel(),
                SessionDto s => s.ToUpdateRequestModel(),
                SessionTypeDto s => s.ToUpdateRequestModel(),
                TopicDto t => t.ToUpdateRequestModel(),
                _ => throw new NotImplementedException(
                    $"Mapping not implemented for {dto.GetType().Name}"
                ),
            };
        }

        // AmenityDto
        public static ICreateRequestModel ToCreateRequestModel(this AmenityDto dto)
        {
            if (dto == null)
                return null;

            return new AmenityCreateRequestModel
            {
                Name = dto.Name,
                ServiceIds = dto.Services?.Select(s => s.Id) ?? [],
            };
        }

        public static IUpdateRequestModel ToUpdateRequestModel(this AmenityDto dto)
        {
            if (dto == null)
                return null;

            return new AmenityUpdateRequestModel
            {
                Id = dto.Id,
                Name = dto.Name,
                ServiceIds = dto.Services?.Select(s => s.Id) ?? [],
            };
        }

        // ApplicationUserDto
        public static ICreateRequestModel ToCreateRequestModel(this ApplicationUserDto dto)
        {
            if (dto == null)
                return null;

            return new ApplicationUserCreateRequestModel { Email = dto.Email, UserName = dto.UserName };
        }

        public static IUpdateRequestModel ToUpdateRequestModel(this ApplicationUserDto dto)
        {
            if (dto == null)
                return null;

            return new ApplicationUserUpdateRequestModel
            {
                Id = Guid.Parse(dto.Id),
                Email = dto.Email,
                UserName = dto.UserName,
            };
        }

        // ClearanceLevelDto
        public static ICreateRequestModel ToCreateRequestModel(this ClearanceLevelDto dto)
        {
            if (dto == null)
                return null;

            return new ClearanceLevelCreateRequestModel { Name = dto.Name };
        }

        public static IUpdateRequestModel ToUpdateRequestModel(this ClearanceLevelDto dto)
        {
            if (dto == null)
                return null;

            return new ClearanceLevelUpdateRequestModel { Id = dto.Id, Name = dto.Name };
        }

        // CountryDto
        public static ICreateRequestModel ToCreateRequestModel(this CountryDto dto)
        {
            if (dto == null)
                return null;

            return new CountryCreateRequestModel { Name = dto.Name, Abbreviation = dto.Abbreviation };
        }

        public static IUpdateRequestModel ToUpdateRequestModel(this CountryDto dto)
        {
            if (dto == null)
                return null;

            return new CountryUpdateRequestModel
            {
                Id = dto.Id,
                Name = dto.Name,
                Abbreviation = dto.Abbreviation,
            };
        }

        // DepartmentDto
        public static ICreateRequestModel ToCreateRequestModel(this DepartmentDto dto)
        {
            if (dto == null)
                return null;

            return new DepartmentCreateRequestModel
            {
                Name = dto.Name,
                Description = dto.Description,
                Street = dto.Street,
                Number = dto.Number,
                PostalCode = dto.PostalCode,
                City = dto.City,
                OrganisationId = dto.OrganisationId,
                PeopleIds = dto.People?.Select(p => p.Id) ?? [],
                LicensePlateIds = dto.LicensePlates?.Select(p => p.Id) ?? [],
                PointsOfContactIds = dto.PointsOfContact?.Select(p => p.Id) ?? [],
            };
        }

        public static IUpdateRequestModel ToUpdateRequestModel(this DepartmentDto dto)
        {
            if (dto == null)
                return null;

            return new DepartmentUpdateRequestModel
            {
                Id = dto.Id,
                Name = dto.Name,
                Description = dto.Description,
                Street = dto.Street,
                Number = dto.Number,
                PostalCode = dto.PostalCode,
                City = dto.City,
                OrganisationId = dto.OrganisationId,
                PeopleIds = dto.People?.Select(p => p.Id) ?? [],
                LicensePlateIds = dto.LicensePlates?.Select(p => p.Id) ?? [],
                PointsOfContactIds = dto.PointsOfContact?.Select(p => p.Id) ?? [],
            };
        }

        // DocumentDto
        public static ICreateRequestModel ToCreateRequestModel(this Contracts.Dtos.Crm.DocumentDto dto)
        {
            if (dto == null)
                return null;

            return new Crm.Core.Services.Models.RequestModels.DocumentCreateRequestModel
            {
                Name = dto.Name,
                Description = dto.Description,
                PersonId = dto.PersonId,
                TypeId = dto.TypeId,
            };
        }

        public static IUpdateRequestModel ToUpdateRequestModel(this Contracts.Dtos.Crm.DocumentDto dto)
        {
            if (dto == null)
                return null;

            return new Crm.Core.Services.Models.RequestModels.DocumentUpdateRequestModel
            {
                Id = dto.Id,
                Name = dto.Name,
                Description = dto.Description,
                PersonId = dto.PersonId,
                TypeId = dto.TypeId,
            };
        }

        // SimpleDocumentDto
        public static ICreateRequestModel ToCreateRequestModel(this SimpleDocumentDto dto)
        {
            if (dto == null)
                return null;

            return new Crm.Core.Services.Models.RequestModels.DocumentCreateRequestModel
            {
                Name = dto.Name,
                Description = dto.Description,
                PersonId = dto.PersonId,
                TypeId = dto.TypeId,
            };
        }

        public static IUpdateRequestModel ToUpdateRequestModel(this SimpleDocumentDto dto)
        {
            if (dto == null)
                return null;

            return new Crm.Core.Services.Models.RequestModels.DocumentUpdateRequestModel
            {
                Description = dto.Description,
                PersonId = dto.PersonId,
                TypeId = dto.TypeId,
            };
        }

        // DocumentTypeDto
        public static ICreateRequestModel ToCreateRequestModel(this Contracts.Dtos.Crm.DocumentTypeDto dto)
        {
            if (dto == null)
                return null;

            return new Crm.Core.Services.Models.RequestModels.DocumentTypeCreateRequestModel
            {
                Name = dto.Name,
                Description = dto.Description,
            };
        }

        public static IUpdateRequestModel ToUpdateRequestModel(this Contracts.Dtos.Crm.DocumentTypeDto dto)
        {
            if (dto == null)
                return null;

            return new Crm.Core.Services.Models.RequestModels.DocumentTypeUpdateRequestModel
            {
                Id = dto.Id,
                Name = dto.Name,
                Description = dto.Description,
            };
        }

        // HistoryDto
        public static ICreateRequestModel ToCreateRequestModel(this HistoryDto dto)
        {
            if (dto == null)
                return null;

            return new HistoryCreateRequestModel
            {
                Title = dto.Title,
                Description = dto.Description,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                PersonId = dto.PersonId,
                HistoryTypeId = dto.HistoryTypeId,
            };
        }

        public static IUpdateRequestModel ToUpdateRequestModel(this HistoryDto dto)
        {
            if (dto == null)
                return null;

            return new HistoryUpdateRequestModel
            {
                Id = dto.Id,
                Title = dto.Title,
                Description = dto.Description,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                PersonId = dto.PersonId,
                HistoryTypeId = dto.HistoryTypeId,
            };
        }

        // HistoryTypeDto
        public static ICreateRequestModel ToCreateRequestModel(this HistoryTypeDto dto)
        {
            if (dto == null)
                return null;

            return new HistoryTypeCreateRequestModel { Name = dto.Name, Description = dto.Description };
        }

        public static IUpdateRequestModel ToUpdateRequestModel(this HistoryTypeDto dto)
        {
            if (dto == null)
                return null;

            return new HistoryTypeUpdateRequestModel
            {
                Id = dto.Id,
                Name = dto.Name,
                Description = dto.Description,
            };
        }

        // InsightDto
        public static ICreateRequestModel ToCreateRequestModel(this InsightDto dto)
        {
            if (dto == null)
                return null;

            return new InsightCreateRequestModel
            {
                Content = dto.Content,
                PersonId = dto.PersonId,
                TypeId = dto.TypeId,
            };
        }

        public static IUpdateRequestModel ToUpdateRequestModel(this InsightDto dto)
        {
            if (dto == null)
                return null;

            return new InsightUpdateRequestModel
            {
                Id = dto.Id,
                Content = dto.Content,
                PersonId = dto.PersonId,
                TypeId = dto.TypeId,
            };
        }

        // InsightTypeDto
        public static ICreateRequestModel ToCreateRequestModel(this InsightTypeDto dto)
        {
            if (dto == null)
                return null;

            return new InsightTypeCreateRequestModel { Name = dto.Name, Description = dto.Description };
        }

        public static IUpdateRequestModel ToUpdateRequestModel(this InsightTypeDto dto)
        {
            if (dto == null)
                return null;

            return new InsightTypeUpdateRequestModel
            {
                Id = dto.Id,
                Name = dto.Name,
                Description = dto.Description,
            };
        }

        // LicensePlateDto
        public static ICreateRequestModel ToCreateRequestModel(this LicensePlateDto dto)
        {
            if (dto == null)
                return null;

            return new LicensePlateCreateRequestModel { Plate = dto.Plate };
        }

        public static IUpdateRequestModel ToUpdateRequestModel(this LicensePlateDto dto)
        {
            if (dto == null)
                return null;

            return new LicensePlateUpdateRequestModel { Id = dto.Id, Plate = dto.Plate };
        }

        // OrganisationDto
        public static ICreateRequestModel ToCreateRequestModel(this OrganisationDto dto)
        {
            if (dto == null)
                return null;

            return new OrganisationCreateRequestModel
            {
                Name = dto.Name,
                Description = dto.Description,
                TypeId = dto.TypeId,
                CountryId = dto.CountryId,
                DepartmentIds = dto.Departments?.Select(d => d.Id) ?? [],
            };
        }

        public static IUpdateRequestModel ToUpdateRequestModel(this OrganisationDto dto)
        {
            if (dto == null)
                return null;

            return new OrganisationUpdateRequestModel
            {
                Id = dto.Id,
                Name = dto.Name,
                Description = dto.Description,
                TypeId = dto.TypeId,
                CountryId = dto.CountryId,
                DepartmentIds = dto.Departments?.Select(d => d.Id) ?? [],
            };
        }

        // OrganisationTypeDto
        public static ICreateRequestModel ToCreateRequestModel(this OrganisationTypeDto dto)
        {
            if (dto == null)
                return null;

            return new OrganisationTypeCreateRequestModel
            {
                Name = dto.Name,
                Description = dto.Description,
            };
        }

        public static IUpdateRequestModel ToUpdateRequestModel(this OrganisationTypeDto dto)
        {
            if (dto == null)
                return null;

            return new OrganisationTypeUpdateRequestModel
            {
                Id = dto.Id,
                Name = dto.Name,
                Description = dto.Description,
            };
        }

        // PersonDto
        public static ICreateRequestModel ToCreateRequestModel(this PersonDto dto)
        {
            if (dto == null)
                return null;

            return new PersonCreateRequestModel
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                Phone = dto.Phone,
                Mobile = dto.Mobile,
                Street = dto.Street,
                Number = dto.Number,
                PostalCode = dto.PostalCode,
                City = dto.City,
                Website = dto.Website,
                DepartmentId = dto.DepartmentId,
                CountryId = dto.CountryId,
                ClearanceLevelId = dto.ClearanceLevelId,
                PositionIds = dto.PositionIds,
                LicensePlateIds = dto.LicensePlateIds,
            };
        }

        public static IUpdateRequestModel ToUpdateRequestModel(this PersonDto dto)
        {
            if (dto == null)
                return null;

            return new PersonUpdateRequestModel
            {
                Id = dto.Id,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                Phone = dto.Phone,
                Mobile = dto.Mobile,
                Street = dto.Street,
                Number = dto.Number,
                PostalCode = dto.PostalCode,
                City = dto.City,
                Website = dto.Website,
                DepartmentId = dto.DepartmentId,
                CountryId = dto.CountryId,
                ClearanceLevelId = dto.ClearanceLevelId,
                PositionIds = dto.PositionIds,
                LicensePlateIds = dto.LicensePlateIds,
            };
        }

        // PointOfContactDto
        public static ICreateRequestModel ToCreateRequestModel(this PointOfContactDto dto)
        {
            if (dto == null)
                return null;

            return new PointOfContactCreateRequestModel
            {
                Name = dto.Name,
                EmailAddress = dto.EmailAddress,
                Phone = dto.Phone,
                Mobile = dto.Mobile,
                DepartmentId = dto.DepartmentId,
                PersonId = dto.PersonId,
            };
        }

        public static IUpdateRequestModel ToUpdateRequestModel(this PointOfContactDto dto)
        {
            if (dto == null)
                return null;

            return new PointOfContactUpdateRequestModel
            {
                Id = dto.Id,
                Name = dto.Name,
                EmailAddress = dto.EmailAddress,
                Phone = dto.Phone,
                Mobile = dto.Mobile,
                DepartmentId = dto.DepartmentId,
                PersonId = dto.PersonId,
            };
        }

        // PositionDto
        public static ICreateRequestModel ToCreateRequestModel(this PositionDto dto)
        {
            if (dto == null)
                return null;

            return new PositionCreateRequestModel { Title = dto.Title };
        }

        public static IUpdateRequestModel ToUpdateRequestModel(this PositionDto dto)
        {
            if (dto == null)
                return null;

            return new PositionUpdateRequestModel { Id = dto.Id, Title = dto.Title };
        }

        // RelationDto
        public static ICreateRequestModel ToCreateRequestModel(this RelationDto dto)
        {
            if (dto == null)
                return null;

            return new RelationCreateRequestModel
            {
                Person1Id = dto.Person1Id,
                Person2Id = dto.Person2Id,
            };
        }

        public static IUpdateRequestModel ToUpdateRequestModel(this RelationDto dto)
        {
            if (dto == null)
                return null;

            return new RelationUpdateRequestModel
            {
                Id = dto.Id,
                Person1Id = dto.Person1Id,
                Person2Id = dto.Person2Id,
            };
        }

        // ServiceDto
        public static ICreateRequestModel ToCreateRequestModel(this ServiceDto dto)
        {
            if (dto == null)
                return null;

            return new ServiceCreateRequestModel
            {
                Name = dto.Name,
                Street = dto.Street,
                Number = dto.Number,
                PostalCode = dto.PostalCode,
                City = dto.City,
                CountryId = dto.CountryId,
            };
        }

        public static IUpdateRequestModel ToUpdateRequestModel(this ServiceDto dto)
        {
            if (dto == null)
                return null;

            return new ServiceUpdateRequestModel
            {
                Id = dto.Id,
                Name = dto.Name,
                Street = dto.Street,
                Number = dto.Number,
                PostalCode = dto.PostalCode,
                City = dto.City,
                CountryId = dto.CountryId,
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
        public static ICreateRequestModel ToCreateRequestModel(this Contracts.Dtos.Pm.DocumentDto dto)
        {
            if (dto == null)
                return null;

            return new Pm.Core.Services.Models.RequestModels.DocumentCreateRequestModel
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

        public static IUpdateRequestModel ToUpdateRequestModel(this Contracts.Dtos.Pm.DocumentDto dto)
        {
            if (dto == null)
                return null;

            return new Pm.Core.Services.Models.RequestModels.DocumentUpdateRequestModel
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
        public static ICreateRequestModel ToCreateRequestModel(this Contracts.Dtos.Pm.DocumentTypeDto dto)
        {
            if (dto == null)
                return null;

            return new Pm.Core.Services.Models.RequestModels.DocumentTypeCreateRequestModel
            {
                Name = dto.Name,
                Description = dto.Description,
            };
        }

        public static IUpdateRequestModel ToUpdateRequestModel(this Contracts.Dtos.Pm.DocumentTypeDto dto)
        {
            if (dto == null)
                return null;

            return new Pm.Core.Services.Models.RequestModels.DocumentTypeUpdateRequestModel
            {
                Id = dto.Id,
                Name = dto.Name,
                Description = dto.Description,
            };
        }
    }
}
