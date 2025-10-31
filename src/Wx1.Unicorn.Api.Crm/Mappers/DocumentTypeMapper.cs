using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared.Mappers.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;

namespace Wx1.Unicorn.Api.Crm.Mappers;

public class DocumentTypeMapper : IMapper<DocumentType, DocumentTypeDto>
{
    public DocumentTypeDto ToDto(DocumentType entity)
    {
        if (entity == null)
            return null;

        return new DocumentTypeDto
        {
            Id = entity.Id,
            Name = entity.Name,
            Description = entity.Description,
        };
    }

    public ICreateRequestModel ToCreateRequestModel(DocumentTypeDto dto)
    {
        if (dto == null)
            return null;

        return new DocumentTypeCreateRequestModel
        {
            Name = dto.Name,
            Description = dto.Description,
        };
    }

    public IUpdateRequestModel ToUpdateRequestModel(DocumentTypeDto dto)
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
