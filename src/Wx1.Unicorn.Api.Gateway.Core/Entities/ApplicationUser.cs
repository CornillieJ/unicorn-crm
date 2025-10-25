using Microsoft.AspNetCore.Identity;

namespace Wx1.Unicorn.Api.Gateway.Core.Entities;

public class ApplicationUser : IdentityUser
{
    //overrides to simplify normalization
    public override string Email
    {
        get => base.Email;
        set
        {
            base.Email = value;
            base.NormalizedEmail = value?.ToUpper();
        }
    }

    public override string UserName
    {
        get => base.UserName;
        set
        {
            base.UserName = value;
            base.NormalizedUserName = value?.ToUpper();
        }
    }
}
