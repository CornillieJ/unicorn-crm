using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
