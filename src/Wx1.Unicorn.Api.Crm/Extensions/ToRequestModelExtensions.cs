using Wx1.Unicorn.Api.Contracts.Dtos;
using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;

namespace Wx1.Unicorn.Api.Crm.Extensions;

public static class ToRequestModelExtensions
{
    public static ICreateRequestModel ToCreateRequestModel(this IDto dto)
    { return null; }
    public static IUpdateRequestModel ToUpdateRequestModel(this IDto dto)
    { return null; }

    // AmenityDto
    public static ICreateRequestModel ToCreateRequestModel(this AmenityDto dto)
    {
        if (dto == null)
            return null;

        return new AmenityCreateRequestModel { Name = dto.Name }; 
    }
    public static IUpdateRequestModel ToUpdateRequestModel(this AmenityDto dto)
    {
        if (dto == null)
            return null;

        return new AmenityUpdateRequestModel { Id = dto.Id, Name = dto.Name }; 
    }

    // ApplicationUserDto
    public static ICreateRequestModel ToCreateRequestModel(this ApplicationUserDto dto)
    {
        if (dto == null)
            return null;

        return new ApplicationUserCreateRequestModel { Email = dto.Email, UserName = dto.UserName };
    }

    public static IUpdateRequestModel ToUpdateRequestModel(this ApplicationUserDto dto)
    {
        if (dto == null)
            return null;

        return new ApplicationUserUpdateRequestModel
        {
            Id = Guid.Parse(dto.Id),
            Email = dto.Email,
            UserName = dto.UserName,
        };
    }

    // ClearanceLevelDto
    public static ICreateRequestModel ToCreateRequestModel(this ClearanceLevelDto dto)
    {
        if (dto == null)
            return null;

        return new ClearanceLevelCreateRequestModel { Name = dto.Name };
    }

    public static IUpdateRequestModel ToUpdateRequestModel(this ClearanceLevelDto dto)
    {
        if (dto == null)
            return null;

        return new ClearanceLevelUpdateRequestModel { Id = dto.Id, Name = dto.Name };
    }

    // CountryDto
    public static ICreateRequestModel ToCreateRequestModel(this CountryDto dto)
    {
        if (dto == null)
            return null;

        return new CountryCreateRequestModel { Name = dto.Name, Abbreviation = dto.Abbreviation };
    }

    public static IUpdateRequestModel ToUpdateRequestModel(this CountryDto dto)
    {
        if (dto == null)
            return null;

        return new CountryUpdateRequestModel
        {
            Id = dto.Id,
            Name = dto.Name,
            Abbreviation = dto.Abbreviation,
        };
    }

    // DepartmentDto
    public static ICreateRequestModel ToCreateRequestModel(this DepartmentDto dto)
    {
        if (dto == null)
            return null;

        return new DepartmentCreateRequestModel
        {
            Name = dto.Name,
            Description = dto.Description,
            Street = dto.Street,
            Number = dto.Number,
            PostalCode = dto.PostalCode,
            City = dto.City,
            OrganisationId = dto.OrganisationId,
        };
    }

    public static IUpdateRequestModel ToUpdateRequestModel(this DepartmentDto dto)
    {
        if (dto == null)
            return null;

        return new DepartmentUpdateRequestModel
        {
            Id = dto.Id,
            Name = dto.Name,
            Description = dto.Description,
            Street = dto.Street,
            Number = dto.Number,
            PostalCode = dto.PostalCode,
            City = dto.City,
            OrganisationId = dto.OrganisationId,
        };
    }

    // DocumentDto
    public static ICreateRequestModel ToCreateRequestModel(this DocumentDto dto)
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

    public static IUpdateRequestModel ToUpdateRequestModel(this DocumentDto dto)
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

    // DocumentTypeDto
    public static ICreateRequestModel ToCreateRequestModel(this DocumentTypeDto dto)
    {
        if (dto == null)
            return null;

        return new DocumentTypeCreateRequestModel
        {
            Name = dto.Name,
            Description = dto.Description,
        };
    }

    public static IUpdateRequestModel ToUpdateRequestModel(this DocumentTypeDto dto)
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

    // HistoryDto
    public static ICreateRequestModel ToCreateRequestModel(this HistoryDto dto)
    {
        if (dto == null)
            return null;

        return new HistoryCreateRequestModel
        {
            Title = dto.Title,
            Description = dto.Description,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            PersonId = dto.PersonId,
            HistoryTypeId = dto.HistoryTypeId,
        };
    }

    public static IUpdateRequestModel ToUpdateRequestModel(this HistoryDto dto)
    {
        if (dto == null)
            return null;

        return new HistoryUpdateRequestModel
        {
            Id = dto.Id,
            Title = dto.Title,
            Description = dto.Description,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            PersonId = dto.PersonId,
            HistoryTypeId = dto.HistoryTypeId,
        };
    }

    // HistoryTypeDto
    public static ICreateRequestModel ToCreateRequestModel(this HistoryTypeDto dto)
    {
        if (dto == null)
            return null;

        return new HistoryTypeCreateRequestModel { Name = dto.Name, Description = dto.Description };
    }

    public static IUpdateRequestModel ToUpdateRequestModel(this HistoryTypeDto dto)
    {
        if (dto == null)
            return null;

        return new HistoryTypeUpdateRequestModel
        {
            Id = dto.Id,
            Name = dto.Name,
            Description = dto.Description,
        };
    }

    // InsightDto
    public static ICreateRequestModel ToCreateRequestModel(this InsightDto dto)
    {
        if (dto == null)
            return null;

        return new InsightCreateRequestModel
        {
            Content = dto.Content,
            PersonId = dto.PersonId,
            TypeId = dto.TypeId,
        };
    }

    public static IUpdateRequestModel ToUpdateRequestModel(this InsightDto dto)
    {
        if (dto == null)
            return null;

        return new InsightUpdateRequestModel
        {
            Id = dto.Id,
            Content = dto.Content,
            PersonId = dto.PersonId,
            TypeId = dto.TypeId,
        };
    }

    // InsightTypeDto
    public static ICreateRequestModel ToCreateRequestModel(this InsightTypeDto dto)
    {
        if (dto == null)
            return null;

        return new InsightTypeCreateRequestModel { Name = dto.Name, Description = dto.Description };
    }

    public static IUpdateRequestModel ToUpdateRequestModel(this InsightTypeDto dto)
    {
        if (dto == null)
            return null;

        return new InsightTypeUpdateRequestModel
        {
            Id = dto.Id,
            Name = dto.Name,
            Description = dto.Description,
        };
    }

    // LicensePlateDto
    public static ICreateRequestModel ToCreateRequestModel(this LicensePlateDto dto)
    {
        if (dto == null)
            return null;

        return new LicensePlateCreateRequestModel { Plate = dto.Plate };
    }

    public static IUpdateRequestModel ToUpdateRequestModel(this LicensePlateDto dto)
    {
        if (dto == null)
            return null;

        return new LicensePlateUpdateRequestModel { Id = dto.Id, Plate = dto.Plate };
    }

    // OrganisationDto
    public static ICreateRequestModel ToCreateRequestModel(this OrganisationDto dto)
    {
        if (dto == null)
            return null;

        return new OrganisationCreateRequestModel
        {
            Name = dto.Name,
            Description = dto.Description,
            TypeId = dto.TypeId,
            CountryId = dto.CountryId,
        };
    }

    public static IUpdateRequestModel ToUpdateRequestModel(this OrganisationDto dto)
    {
        if (dto == null)
            return null;

        return new OrganisationUpdateRequestModel
        {
            Id = dto.Id,
            Name = dto.Name,
            Description = dto.Description,
            TypeId = dto.TypeId,
            CountryId = dto.CountryId,
        };
    }

    // OrganisationTypeDto
    public static ICreateRequestModel ToCreateRequestModel(this OrganisationTypeDto dto)
    {
        if (dto == null)
            return null;

        return new OrganisationTypeCreateRequestModel
        {
            Name = dto.Name,
            Description = dto.Description,
        };
    }

    public static IUpdateRequestModel ToUpdateRequestModel(this OrganisationTypeDto dto)
    {
        if (dto == null)
            return null;

        return new OrganisationTypeUpdateRequestModel
        {
            Id = dto.Id,
            Name = dto.Name,
            Description = dto.Description,
        };
    }

    // PersonDto
    public static ICreateRequestModel ToCreateRequestModel(this PersonDto dto)
    {
        if (dto == null)
            return null;

        return new PersonCreateRequestModel
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
            Phone = dto.Phone,
            Mobile = dto.Mobile,
            Street = dto.Street,
            Number = dto.Number,
            PostalCode = dto.PostalCode,
            City = dto.City,
            Website = dto.Website,
            DepartmentId = dto.DepartmentId,
            CountryId = dto.CountryId,
            ClearanceLevelId = dto.ClearanceLevelId,
        };
    }

    public static IUpdateRequestModel ToUpdateRequestModel(this PersonDto dto)
    {
        if (dto == null)
            return null;

        return new PersonUpdateRequestModel
        {
            Id = dto.Id,
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
            Phone = dto.Phone,
            Mobile = dto.Mobile,
            Street = dto.Street,
            Number = dto.Number,
            PostalCode = dto.PostalCode,
            City = dto.City,
            Website = dto.Website,
            DepartmentId = dto.DepartmentId,
            CountryId = dto.CountryId,
            ClearanceLevelId = dto.ClearanceLevelId,
        };
    }

    // PointOfContactDto
    public static ICreateRequestModel ToCreateRequestModel(this PointOfContactDto dto)
    {
        if (dto == null)
            return null;

        return new PointOfContactCreateRequestModel
        {
            Name = dto.Name,
            EmailAddress = dto.EmailAddress,
            Phone = dto.Phone,
            Mobile = dto.Mobile,
            DepartmentId = dto.DepartmentId,
            PersonId = dto.PersonId,
        };
    }

    public static IUpdateRequestModel ToUpdateRequestModel(this PointOfContactDto dto)
    {
        if (dto == null)
            return null;

        return new PointOfContactUpdateRequestModel
        {
            Id = dto.Id,
            Name = dto.Name,
            EmailAddress = dto.EmailAddress,
            Phone = dto.Phone,
            Mobile = dto.Mobile,
            DepartmentId = dto.DepartmentId,
            PersonId = dto.PersonId,
        };
    }

    // PositionDto
    public static ICreateRequestModel ToCreateRequestModel(this PositionDto dto)
    {
        if (dto == null)
            return null;

        return new PositionCreateRequestModel { Title = dto.Title };
    }

    public static IUpdateRequestModel ToUpdateRequestModel(this PositionDto dto)
    {
        if (dto == null)
            return null;

        return new PositionUpdateRequestModel { Id = dto.Id, Title = dto.Title };
    }

    // RelationDto
    public static ICreateRequestModel ToCreateRequestModel(this RelationDto dto)
    {
        if (dto == null)
            return null;

        return new RelationCreateRequestModel
        {
            Person1Id = dto.Person1Id,
            Person2Id = dto.Person2Id,
        };
    }

    public static IUpdateRequestModel ToUpdateRequestModel(this RelationDto dto)
    {
        if (dto == null)
            return null;

        return new RelationUpdateRequestModel
        {
            Id = dto.Id,
            Person1Id = dto.Person1Id,
            Person2Id = dto.Person2Id,
        };
    }

    // ServiceDto
    public static ICreateRequestModel ToCreateRequestModel(this ServiceDto dto)
    {
        if (dto == null)
            return null;

        return new ServiceCreateRequestModel
        {
            Name = dto.Name,
            Street = dto.Street,
            Number = dto.Number,
            PostalCode = dto.PostalCode,
            City = dto.City,
            CountryId = dto.CountryId,
        };
    }

    public static IUpdateRequestModel ToUpdateRequestModel(this ServiceDto dto)
    {
        if (dto == null)
            return null;

        return new ServiceUpdateRequestModel
        {
            Id = dto.Id,
            Name = dto.Name,
            Street = dto.Street,
            Number = dto.Number,
            PostalCode = dto.PostalCode,
            City = dto.City,
            CountryId = dto.CountryId,
        };
    }
}