using System;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;

namespace Wx1.Unicorn.Api.Gateway.Core.Services.Api.Models.RequestModels
{
    public class LogisticTypeUpdateRequestModel
        : LogisticTypeCreateRequestModel,
            IUpdateRequestModel
    {
        public Guid Id { get; set; }
    }
}
