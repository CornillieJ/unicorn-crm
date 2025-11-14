using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared.Mappers.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;

namespace Wx1.Unicorn.Api.Crm.Mappers;

public class DocumentMapper : IMapper<Document, DocumentDto>
{
    private readonly IMapper<Person, PersonDto> _personMapper;
    private readonly IMapper<DocumentType, DocumentTypeDto> _documentTypeMapper;

    public DocumentMapper(
        IMapper<Person, PersonDto> personMapper,
        IMapper<DocumentType, DocumentTypeDto> documentTypeMapper
    )
    {
        _personMapper = personMapper;
        _documentTypeMapper = documentTypeMapper;
    }

    public DocumentDto ToDto(Document entity)
    {
        if (entity == null)
            return null;

        return new DocumentDto
        {
            Id = entity.Id,
            ContentType =  entity.ContentType,
            Name = entity.Name,
            Description = entity.Description,
            PersonId = entity.PersonId,
            TypeId = entity.TypeId,
            Person = _personMapper.ToDto(entity.Person),
            Type = _documentTypeMapper.ToDto(entity.Type),
        };
    }

    public ICreateRequestModel ToCreateRequestModel(DocumentDto dto)
    {
        if (dto == null)
            return null;

        return new DocumentCreateRequestModel
        {
            //Not url and contentType (from fileService)
            Name = dto.Name,
            Description = dto.Description,
            PersonId = dto.PersonId,
            TypeId = dto.TypeId,
        };
    }

    public IUpdateRequestModel ToUpdateRequestModel(DocumentDto dto)
    {
        if (dto == null)
            return null;

        return new DocumentUpdateRequestModel
        {
            Id = dto.Id,
            Name = dto.Name,
            Description = dto.Description,
            PersonId = dto.PersonId,
            TypeId = dto.TypeId,
        };
    }
}
