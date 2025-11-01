using Wx1.Unicorn.Api.Contracts.Dtos;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared.Mappers.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;

namespace Wx1.Unicorn.Api.Crm.Mappers;

public class ApplicationUserMapper : IMapper<ApplicationUser, ApplicationUserDto>
{
    public ApplicationUserDto ToDto(ApplicationUser entity)
    {
        if (entity == null)
            return null;

        return new ApplicationUserDto
        {
            Id = entity.Id,
            Email = entity.Email,
            UserName = entity.UserName,
        };
    }

    public ICreateRequestModel ToCreateRequestModel(ApplicationUserDto dto)
    {
        if (dto == null)
            return null;

        return new ApplicationUserCreateRequestModel { Email = dto.Email, UserName = dto.UserName };
    }

    public IUpdateRequestModel ToUpdateRequestModel(ApplicationUserDto dto)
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
}
