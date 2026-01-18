using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Wx1.Unicorn.Api.Contracts.Dtos.Gateway
{
    public class PeopleDocumentTypeDto : IDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

        // Navigation
        [SwaggerIgnore]
        public ICollection<PeopleDocumentDto> Documents { get; set; }
    }
}
