using Wx1.Unicorn.Api.Contracts.Dtos.Pm;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;

namespace Wx1.Unicorn.Api.Gateway.Core.Services.Models.RequestModels
{
    public class EventRequestModel : IUpdateRequestModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public ProjectDto Project { get; set; }
        public ICollection<MeetingDto> Meetings { get; set; }
    }
}
