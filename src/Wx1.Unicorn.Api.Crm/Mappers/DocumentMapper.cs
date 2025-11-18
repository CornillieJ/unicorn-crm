using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared.Mappers.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;
using MapsterMapper;

namespace Wx1.Unicorn.Api.Crm.Mappers;

public class DocumentMapper : BaseMapper<Document, DocumentDto>
{
    private readonly IMapper<Person, PersonDto> _personMapper;
    private readonly IMapper<DocumentType, DocumentTypeDto> _documentTypeMapper;

    public DocumentMapper(
        IMapper mapper,
        IMapper<Person, PersonDto> personMapper,
        IMapper<DocumentType, DocumentTypeDto> documentTypeMapper
    ) : base(mapper)
    {
        _personMapper = personMapper;
        _documentTypeMapper = documentTypeMapper;
    }

    public override ICreateRequestModel ToCreateRequestModel(DocumentDto dto)
    {
        if (dto == null)
            return null;

        return new DocumentCreateRequestModel
        {
            DocumentUrl = dto.DocumentUrl,
            Description = dto.Description,
            PersonId = dto.PersonId,
            TypeId = dto.TypeId,
        };
    }

    public override IUpdateRequestModel ToUpdateRequestModel(DocumentDto dto)
    {
        if (dto == null)
            return null;

        return new DocumentUpdateRequestModel
        {
            Id = dto.Id,
            DocumentUrl = dto.DocumentUrl,
            Description = dto.Description,
            PersonId = dto.PersonId,
            TypeId = dto.TypeId,
        };
    }
}
