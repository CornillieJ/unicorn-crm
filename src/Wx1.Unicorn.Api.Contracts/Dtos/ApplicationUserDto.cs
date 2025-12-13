using System;

namespace Wx1.Unicorn.Api.Contracts.Dtos;

public class ApplicationUserDto : IDto
{
    public string Id { get; set; }
    public string Email { get; set; }
    public string UserName { get; set; }
}
