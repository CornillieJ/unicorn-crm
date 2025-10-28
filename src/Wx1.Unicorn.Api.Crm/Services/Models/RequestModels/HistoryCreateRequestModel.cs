using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;

namespace Wx1.Unicorn.Api.Crm.Services.Models.RequestModels;

public class HistoryCreateRequestModel : ICreateRequestModel
{
    public string Title { get; set; }
    public string Description { get; set; }
    public string StartDate { get; set; }
    public string EndDate { get; set; }
    public Guid PersonId { get; set; }
    public Guid HistoryTypeId { get; set; }
}
