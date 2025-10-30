using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;

namespace Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;

public class RelationCreateRequestModel : ICreateRequestModel
{
    public Guid Person1Id { get; set; }
    public Guid Person2Id { get; set; }
}
