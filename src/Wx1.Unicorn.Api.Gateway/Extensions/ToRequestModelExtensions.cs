using Wx1.Unicorn.Api.Contracts.Dtos;
using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Contracts.Dtos.Gateway;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Models.RequestModels;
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
                _ => throw new NotImplementedException(
                    $"Mapping not implemented for {dto.GetType().Name}"
                ),
            };
        }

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
                LogisticProgressStatusGwDto l => l.ToUpdateRequestModel(),
                _ => throw new NotImplementedException(
                    $"Mapping not implemented for {dto.GetType().Name}"
                ),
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

        // DeparmtentDto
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

    }
}
