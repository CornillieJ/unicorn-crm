using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Wx1.Unicorn.Api.Crm.Core.Data;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services;
using Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared;

namespace Wx1.Unicorn.Api.Crm.Tests.Services
{
    public class InsightsServiceTests
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly InsightsService _service;
        private readonly List<Insight> _insights;
        private readonly List<Person> _people;
        private readonly List<InsightType> _insightTypes;

        public InsightsServiceTests()
        {
            // Setup inMemory db
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _dbContext = new ApplicationDbContext(options);

            // Setup test data
            _insightTypes = new List<InsightType>
            {
                new()
                {
                    Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                    Name = "Allergieën",
                    Description = "Informatie over allergieën en intoleranties",
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    UpdatedAt = DateTime.UtcNow.AddDays(-30),
                },
                new()
                {
                    Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                    Name = "Voorkeuren",
                    Description = "Persoonlijke voorkeuren en gewoontes",
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    UpdatedAt = DateTime.UtcNow.AddDays(-30),
                },
                new()
                {
                    Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                    Name = "Hobby's",
                    Description = "Vrijetijdsbesteding en interesses",
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    UpdatedAt = DateTime.UtcNow.AddDays(-30),
                },
                new()
                {
                    Id = Guid.Parse("44444444-4444-4444-4444-444444444444"),
                    Name = "Medisch",
                    Description = "Belangrijke medische informatie",
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    UpdatedAt = DateTime.UtcNow.AddDays(-30),
                },
            };

            _people = new List<Person>
            {
                new Person()
                {
                    Id = Guid.Parse("55555555-5555-5555-5555-555555555555"),
                    FirstName = "First",
                    LastName = "Last",
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    UpdatedAt = DateTime.UtcNow.AddDays(-30),
                },
            };
            _insights = new List<Insight>
            {
                new()
                {
                    Id = Guid.Parse("672a4ca5-b2a7-43ef-a97c-df104b185051"),
                    Content = "Heeft een ernstige allergie voor pinda's (anafylactische reactie)",
                    TypeId = _insightTypes[0].Id, // Allergieën
                    PersonId = _people[0].Id,
                    CreatedAt = DateTime.UtcNow.AddDays(-5),
                    UpdatedAt = DateTime.UtcNow.AddDays(-5),
                },
                new()
                {
                    Id = Guid.Parse("75378667-821d-47ba-80c8-a355aef8cb02"),
                    Content = "Veganistisch dieet - geen dierlijke producten",
                    TypeId = _insightTypes[1].Id, // Voorkeuren
                    PersonId = _people[0].Id,
                    CreatedAt = DateTime.UtcNow.AddDays(-3),
                    UpdatedAt = DateTime.UtcNow.AddDays(-3),
                },
                new()
                {
                    Id = Guid.Parse("864b9778-932e-48c9-9e5f-b9c6d7e8f9a0"),
                    Content = "Actief in voetbalvereniging - speelt als middenvelder",
                    TypeId = _insightTypes[2].Id, // Hobby's
                    PersonId = _people[0].Id,
                    CreatedAt = DateTime.UtcNow.AddDays(-2),
                    UpdatedAt = DateTime.UtcNow.AddDays(-2),
                },
                new()
                {
                    Id = Guid.Parse("975c0a1b-2d3e-4f5a-b6c7-d8e9f0a1b2c3"),
                    Content = "Diabetes type 1 - gebruikt insuline",
                    TypeId = _insightTypes[3].Id, // Medisch
                    PersonId = _people[0].Id,
                    CreatedAt = DateTime.UtcNow.AddDays(-1),
                    UpdatedAt = DateTime.UtcNow.AddDays(-1),
                },
            };

            // Add test data to inMemory db
            _dbContext.InsightTypes.AddRange(_insightTypes);
            _dbContext.People.AddRange(_people);
            _dbContext.Insights.AddRange(_insights);
            _dbContext.SaveChanges();

            // Create service
            var insightTypesService = new InsightTypesService(_dbContext);
            _service = new InsightsService(_dbContext, insightTypesService);
        }

        #region Get All
        [Fact]
        public async Task GetAllAsync_ReturnsAllInsights()
        {
            // Act
            var result = await _service.GetAllAsync();

            // Assert
            Assert.True(result.IsSuccess);
            var insights = result.Data.ToList();
            Assert.Equal(4, insights.Count);
            Assert.Contains(
                insights,
                i =>
                    i.Content == "Heeft een ernstige allergie voor pinda's (anafylactische reactie)"
            );
            Assert.Contains(
                insights,
                i => i.Content == "Veganistisch dieet - geen dierlijke producten"
            );
        }
        #endregion

        #region Get By Id
        [Fact]
        public async Task GetByIdAsync_WithValidId_ReturnsInsight()
        {
            // Arrange
            var insightId = _insights[0].Id;

            // Act
            var result = await _service.GetByIdAsync(insightId);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(
                "Heeft een ernstige allergie voor pinda's (anafylactische reactie)",
                result.Data.Content
            );
        }

        [Fact]
        public async Task GetByIdAsync_WithValidId_IncludesType()
        {
            // Arrange
            var insightId = _insights[0].Id;

            // Act
            var result = await _service.GetByIdAsync(insightId);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Data.Type);
            Assert.Equal(_insightTypes[0].Id, result.Data.Type.Id);
        }

        [Fact]
        public async Task GetByIdAsync_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            var invalidId = Guid.NewGuid();

            // Act
            var result = await _service.GetByIdAsync(invalidId);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorType.NotFound, result.ErrorType);
        }
        #endregion

        #region Create
        [Fact]
        public async Task CreateNewAsync_WithValidData_CreatesInsight()
        {
            // Arrange
            var newInsight = new InsightCreateRequestModel
            {
                Content = "Heeft een milde allergie voor katten",
                TypeId = _insightTypes[0].Id, // Allergieën
                PersonId = _people[0].Id,
            };

            // Act
            var result = await _service.CreateNewAsync(newInsight);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal("Heeft een milde allergie voor katten", result.Data.Content);
            Assert.NotEqual(Guid.Empty, result.Data.Id);
        }

        [Fact]
        public async Task CreateNewAsync_WithDuplicateContentForSamePerson_ReturnsConflict()
        {
            // Arrange
            var existingInsight = _insights[0];
            var duplicateInsight = new InsightCreateRequestModel
            {
                Content = existingInsight.Content,
                TypeId = existingInsight.TypeId,
                PersonId = existingInsight.PersonId,
            };

            // Act
            var result = await _service.CreateNewAsync(duplicateInsight);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorType.Conflict, result.ErrorType);
        }

        [Fact]
        public async Task CreateNewAsync_WithNonExistentType_ReturnsError()
        {
            // Arrange
            var newInsight = new InsightCreateRequestModel
            {
                Content = "Nieuwe allergie: noten",
                TypeId = Guid.NewGuid(), // Non-existent type
                PersonId = _insights[0].PersonId,
            };

            // Act
            var result = await _service.CreateNewAsync(newInsight);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorType.NotFound, result.ErrorType);
        }
        #endregion

        #region Update
        [Fact]
        public async Task UpdateAsync_WithValidData_UpdatesInsight()
        {
            // Arrange
            var existingInsight = _insights[0];
            var updateModel = new InsightUpdateRequestModel
            {
                Id = existingInsight.Id,
                Content = "Bijgewerkte allergie-informatie: nu met epi-pen",
                TypeId = existingInsight.TypeId,
                PersonId = existingInsight.PersonId,
            };

            // Act
            var result = await _service.UpdateAsync(updateModel);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal("Bijgewerkte allergie-informatie: nu met epi-pen", result.Data.Content);
        }

        [Fact]
        public async Task UpdateAsync_WithNonExistentId_ReturnsError()
        {
            // Arrange
            var updateModel = new InsightUpdateRequestModel
            {
                Id = Guid.NewGuid(), // Non-existent ID
                Content = "Nieuwe inhoud",
                TypeId = _insightTypes[0].Id,
                PersonId = _insights[0].PersonId,
            };

            // Act
            var result = await _service.UpdateAsync(updateModel);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorType.NotFound, result.ErrorType);
        }

        [Fact]
        public async Task UpdateAsync_WithNonExistentType_ReturnsError()
        {
            // Arrange
            var existingInsight = _insights[0];
            var updateModel = new InsightUpdateRequestModel
            {
                Id = existingInsight.Id,
                Content = existingInsight.Content,
                TypeId = Guid.NewGuid(), // Non-existent type
                PersonId = existingInsight.PersonId,
            };

            // Act
            var result = await _service.UpdateAsync(updateModel);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorType.NotFound, result.ErrorType);
        }

        [Fact]
        public async Task UpdateAsync_WithDuplicateContentForSamePerson_ReturnsConflict()
        {
            // Arrange
            var insight1 = _insights[0];
            var insight2 = _insights[1];
            var updateModel = new InsightUpdateRequestModel
            {
                Id = insight1.Id,
                Content = insight2.Content, // Duplicate content
                TypeId = insight1.TypeId,
                PersonId = insight1.PersonId,
            };

            // Act
            var result = await _service.UpdateAsync(updateModel);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorType.Conflict, result.ErrorType);
        }
        #endregion
    }
}
