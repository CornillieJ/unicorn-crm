using Wx1.Unicorn.Api.Contracts.Dtos;
using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Contracts.Dtos.Pm;
using Wx1.Unicorn.Api.Gateway.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;

namespace Wx1.Unicorn.Api.Gateway.Extensions
{
    public static class ToRequestModelExtensions
    {
        public static IUpdateRequestModel ToRequestModel(this IDto dto)
        {
            if (dto == null)
                return null;

            return dto switch
            {
                DepartmentDto d => d.ToRequestModel(),
                EventDto e => e.ToRequestModel(),
                _ => throw new NotImplementedException(
                    $"Mapping not implemented for {dto.GetType().Name}"
                ),
            };
        }

        public static IUpdateRequestModel ToRequestModel(this DepartmentDto dto)
        {
            if (dto == null)
                return null;

            return new DepartmentRequestModel
            {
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
