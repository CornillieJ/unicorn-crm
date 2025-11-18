using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared.Mappers.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;
using MapsterMapper;

namespace Wx1.Unicorn.Api.Crm.Mappers;

public class DocumentTypeMapper : BaseMapper<DocumentType, DocumentTypeDto>
{
    public DocumentTypeMapper(IMapper mapper) : base(mapper)
    {
    }

    public override ICreateRequestModel ToCreateRequestModel(DocumentTypeDto dto)
    {
        if (dto == null)
            return null;

        return new DocumentTypeCreateRequestModel
        {
            Name = dto.Name,
            Description = dto.Description,
        };
    }

    public override IUpdateRequestModel ToUpdateRequestModel(DocumentTypeDto dto)
    {
        if (dto == null)
            return null;

        return new DocumentTypeUpdateRequestModel
        {
            Id = dto.Id,
            Name = dto.Name,
            Description = dto.Description,
        };
    }
}
