namespace Wx1.Unicorn.Api.Crm.Mappers;

using Mapster;
using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Crm.Core.Entities;

public static class MappingConfig
{
    public static void RegisterMappings()
    {
        //Entity to Dto
        TypeAdapterConfig<Country, CountryDto>.NewConfig().PreserveReference(true).MaxDepth(2);
        TypeAdapterConfig<Department, DepartmentDto>
            .NewConfig()
            .PreserveReference(true)
            .MaxDepth(2);
        TypeAdapterConfig<ClearanceLevel, ClearanceLevelDto>
            .NewConfig()
            .PreserveReference(true)
            .MaxDepth(2);
        TypeAdapterConfig<DocumentType, DocumentTypeDto>
            .NewConfig()
            .PreserveReference(true)
            .MaxDepth(2);
        TypeAdapterConfig<HistoryType, HistoryTypeDto>
            .NewConfig()
            .PreserveReference(true)
            .MaxDepth(2);
        TypeAdapterConfig<InsightType, InsightTypeDto>
            .NewConfig()
            .PreserveReference(true)
            .MaxDepth(2);
        TypeAdapterConfig<OrganisationType, OrganisationTypeDto>
            .NewConfig()
            .PreserveReference(true)
            .MaxDepth(2);
        TypeAdapterConfig<Organisation, OrganisationDto>
            .NewConfig()
            .PreserveReference(true)
            .MaxDepth(2);
        TypeAdapterConfig<Document, DocumentDto>.NewConfig().PreserveReference(true).MaxDepth(2);
        TypeAdapterConfig<History, HistoryDto>.NewConfig().PreserveReference(true).MaxDepth(2);
        TypeAdapterConfig<Insight, InsightDto>.NewConfig().PreserveReference(true).MaxDepth(2);
        TypeAdapterConfig<LicensePlate, LicensePlateDto>
            .NewConfig()
            .PreserveReference(true)
            .MaxDepth(2)
            .Map(dest => dest.Plate, src => src.Plate.ToUpper());
        TypeAdapterConfig<PointOfContact, PointOfContactDto>
            .NewConfig()
            .PreserveReference(true)
            .MaxDepth(2);
        TypeAdapterConfig<Position, PositionDto>.NewConfig().PreserveReference(true).MaxDepth(2);
        TypeAdapterConfig<Relation, RelationDto>.NewConfig().PreserveReference(true).MaxDepth(2);
        TypeAdapterConfig<Service, ServiceDto>.NewConfig().PreserveReference(true).MaxDepth(2);

        TypeAdapterConfig<Person, PersonDto>
            .NewConfig()
            .MaxDepth(3)
            .Map(dest => dest.DepartmentId, src => src.DepartmentId ?? Guid.Empty)
            .Map(dest => dest.CountryId, src => src.CountryId ?? Guid.Empty)
            .Map(dest => dest.ClearanceLevelId, src => src.ClearanceLevelId ?? Guid.Empty);

        //Dto to Entity
        TypeAdapterConfig<CountryDto, Country>.NewConfig();
        TypeAdapterConfig<DepartmentDto, Department>.NewConfig();
        TypeAdapterConfig<ClearanceLevelDto, ClearanceLevel>.NewConfig();
        TypeAdapterConfig<DocumentTypeDto, DocumentType>.NewConfig();
        TypeAdapterConfig<HistoryTypeDto, HistoryType>.NewConfig();
        TypeAdapterConfig<InsightTypeDto, InsightType>.NewConfig();
        TypeAdapterConfig<OrganisationTypeDto, OrganisationType>.NewConfig();
        TypeAdapterConfig<PersonDto, Person>.NewConfig();
        TypeAdapterConfig<OrganisationDto, Organisation>.NewConfig();
        TypeAdapterConfig<DocumentDto, Document>.NewConfig();
        TypeAdapterConfig<HistoryDto, History>.NewConfig();
        TypeAdapterConfig<InsightDto, Insight>.NewConfig();
        TypeAdapterConfig<LicensePlateDto, LicensePlate>.NewConfig();
        TypeAdapterConfig<PointOfContactDto, PointOfContact>.NewConfig();
        TypeAdapterConfig<PositionDto, Position>.NewConfig();
        TypeAdapterConfig<RelationDto, Relation>.NewConfig();
        TypeAdapterConfig<ServiceDto, Service>.NewConfig();
    }
}
