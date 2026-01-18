using System;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;

namespace Wx1.Unicorn.Api.Gateway.Core.Services.Api.Models.RequestModels
{
    public class LogisticTypeCreateRequestModel : ICreateRequestModel
    {
        public string Name { get; set; }
        public string Description { get; set; }
    }
}
