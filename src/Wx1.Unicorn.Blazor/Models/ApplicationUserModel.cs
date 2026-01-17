namespace Wx1.Unicorn.Blazor.Models;

public class ApplicationUserModel : IModel
{
    public Guid Id { get; set; }
    public string Email { get; set; }
    public string UserName { get; set; }
}
