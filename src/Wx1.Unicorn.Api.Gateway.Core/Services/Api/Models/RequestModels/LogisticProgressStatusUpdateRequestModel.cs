using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;

namespace Wx1.Unicorn.Api.Gateway.Core.Services.Api.Models.RequestModels
{
    public class LogisticProgressStatusUpdateRequestModel
        : LogisticProgressStatusCreateRequestModel,
            IUpdateRequestModel
    {
        public Guid Id { get; set; }
    }
}
