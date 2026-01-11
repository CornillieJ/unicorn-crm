using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wx1.Unicorn.Api.Contracts.Dtos.Pm;

namespace Wx1.Unicorn.Api.Contracts.Dtos.Gateway
{
    public class PMDocumentDto : IDto
    {
        public Guid Id { get; set; }
        public string DocumentUrl { get; set; }
        public string Description { get; set; }
        public string Name { get; set; }
        public string ContentType { get; set; }

        [SwaggerIgnore]
        public DocumentTypeDto Type { get; set; }

        [SwaggerIgnore]
        public ICollection<ProjectDto> Projects { get; set; }

        [SwaggerIgnore]
        public ICollection<MeetingDto> Meetings { get; set; }

        public Guid TypeId { get; set; }
    }
}
