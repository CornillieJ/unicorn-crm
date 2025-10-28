using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Shared.Services.Interfaces;

namespace Wx1.Unicorn.Api.Crm.Core.Services.Interfaces
{
    public interface IDocumentTypesService : IHasCrud<DocumentType>
    {
        public IDocumentTypesService DocumentTypes { get; set; }
    }
}
