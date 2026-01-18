using Wx1.Unicorn.Api.Contracts.Dtos;
using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Contracts.Dtos.Gateway;
using Wx1.Unicorn.Api.Contracts.Dtos.Pm;
using Wx1.Unicorn.Api.Gateway.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;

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
                LogisticProgressStatusGwDto l => l.ToCreateRequestModel(),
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
                DepartmentDto d => d.ToRequestModel(),
                LogisticProgressStatusGwDto l => l.ToUpdateRequestModel(),
                EventDto e => e.ToRequestModel(),
                _ => throw new NotImplementedException(
                    $"Mapping not implemented for {dto.GetType().Name}"
                ),
            };
        }

        // Location
        public static ICreateRequestModel ToCreateRequestModel(this LocationGwDto dto)
        {
            if (dto == null)
                return null;
            return new LocationCreateRequestModel
            {
                Name = dto.Name,
                Street = dto.Street,
                Number = dto.Number,
                City = dto.City,
                PostalCode = dto.PostalCode,
                Latitude = dto.Latitude,
                Longitude = dto.Longitude,
            };
        }

        public static IUpdateRequestModel ToUpdateRequestModel(this LocationGwDto dto)
        {
            if (dto == null)
                return null;
            return new LocationUpdateRequestModel
            {
                Id = dto.Id,
                Name = dto.Name,
                Street = dto.Street,
                Number = dto.Number,
                City = dto.City,
                PostalCode = dto.PostalCode,
                Latitude = dto.Latitude,
                Longitude = dto.Longitude,
            };
        }

        // LogisticProgressStatusGwDto
        public static ICreateRequestModel ToCreateRequestModel(this LogisticProgressStatusGwDto dto)
        {
            if (dto == null)
                return null;
            return new LogisticProgressStatusCreateRequestModel
            {
                Name = dto.Name,
                Description = dto.Description,
            };
        }

        public static IUpdateRequestModel ToUpdateRequestModel(this LogisticProgressStatusGwDto dto)
        {
            if (dto == null)
                return null;
            return new LogisticProgressStatusUpdateRequestModel
            {
                Id = dto.Id,
                Name = dto.Name,
                Description = dto.Description,
            };
        }

        // DepartmentDto
        public static IUpdateRequestModel ToRequestModel(this DepartmentDto dto)
        {
            if (dto == null)
                return null;

            return new DepartmentRequestModel
            {
                Id = dto.Id,
                Name = dto.Name,
                Description = dto.Description,
                Street = dto.Street,
                Number = dto.Number,
                PostalCode = dto.PostalCode,
                City = dto.City,
                Organisation = dto.Organisation,
                People = dto.People ?? [],
                LicensePlates = dto.LicensePlates ?? [],
                PointsOfContact = dto.PointsOfContact ?? [],
            };
        }

        public static IUpdateRequestModel ToRequestModel(this EventDto dto)
        {
            if (dto == null)
                return null;
            return new EventRequestModel
            {
                Id = dto.Id,
                Name = dto.Name,
                Description = dto.Description,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                Project = dto.Project,
                Meetings = dto.Meetings ?? [],
            };
        }
    }
}
