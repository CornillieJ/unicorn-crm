namespace Wx1.Unicorn.Blazor.Models.Pm;

public class RequestStatusModel : IModel
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }

    public ICollection<SessionModel> Sessions { get; set; }
}
