using MapsterMapper;
using Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;

namespace Wx1.Unicorn.Api.Crm.Mappers;

public class ApplicationUserMapper : BaseMapper<ApplicationUser, ApplicationUserDto>
{
    public ApplicationUserMapper(IMapper mapper) : base(mapper) {}
    public override ICreateRequestModel ToCreateRequestModel(ApplicationUserDto dto)
    {
        if (dto == null)
            return null;

        return new ApplicationUserCreateRequestModel { Email = dto.Email, UserName = dto.UserName };
    }

    public override IUpdateRequestModel ToUpdateRequestModel(ApplicationUserDto dto)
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
