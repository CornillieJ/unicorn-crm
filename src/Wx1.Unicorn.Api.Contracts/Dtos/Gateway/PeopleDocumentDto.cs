using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wx1.Unicorn.Api.Contracts.Dtos.Crm;

namespace Wx1.Unicorn.Api.Contracts.Dtos.Gateway
{
    public class PeopleDocumentDto : SimpleDocumentDto, IDto
    {
        public string ContentType { get; set; }

        // Navigation props
        [SwaggerIgnore]
        public PersonDto Person { get; set; }

        [SwaggerIgnore]
        public DocumentTypeDto Type { get; set; }
    }
}
