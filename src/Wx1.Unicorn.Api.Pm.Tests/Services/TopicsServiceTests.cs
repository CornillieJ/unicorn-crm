using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Wx1.Unicorn.Api.Pm.Core.Data;
using Wx1.Unicorn.Api.Pm.Core.Entities;
using Wx1.Unicorn.Api.Pm.Core.Services;
using Wx1.Unicorn.Api.Pm.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared;
using Xunit;

namespace Wx1.Unicorn.Api.Pm.Tests.Services
{
    public class TopicsServiceTests : IDisposable, IAsyncDisposable
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly TopicsService _service;
        private readonly List<Topic> _topics;

        public TopicsServiceTests()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: $"TestDb_{Guid.NewGuid()}")
                .Options;

            _dbContext = new ApplicationDbContext(options);
            _service = new TopicsService(_dbContext);

            // Seed test data
            _topics = new List<Topic>
            {
                new()
                {
                    Id = Guid.Parse("10000000-0000-0000-0000-000000000001"),
                    Name = "Project Planning",
                    Description = "Planning related topics",
                    CreatedAt = DateTime.UtcNow.AddDays(-7),
                    UpdatedAt = DateTime.UtcNow.AddDays(-7),
                },
                new()
                {
                    Id = Guid.Parse("10000000-0000-0000-0000-000000000002"),
                    Name = "Technical Discussion",
                    Description = "Technical topics and discussions",
                    CreatedAt = DateTime.UtcNow.AddDays(-5),
                    UpdatedAt = DateTime.UtcNow.AddDays(-5),
                },
            };

            _dbContext.Topics.AddRange(_topics);
            _dbContext.SaveChanges();
        }

        [Fact]
        public async Task GetAllAsync_ReturnsAllTopics()
        {
            // Act
            var result = await _service.GetAllAsync();

            // Assert
            Assert.True(result.IsSuccess);
            var topics = result.Data.ToList();
            Assert.Equal(2, topics.Count);
            Assert.Contains(topics, t => t.Name == "Project Planning");
            Assert.Contains(topics, t => t.Name == "Technical Discussion");
        }

        [Fact]
        public async Task GetByIdAsync_WithValidId_ReturnsTopic()
        {
            // Arrange
            var id = _topics[0].Id;

            // Act
            var result = await _service.GetByIdAsync(id);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal("Project Planning", result.Data.Name);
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

        [Fact]
        public async Task CreateNewAsync_WithValidRequest_CreatesTopic()
        {
            // Arrange
            var newTopic = new TopicCreateRequestModel
            {
                Name = "New Topic",
                Description = "New topic description",
            };

            // Act
            var result = await _service.CreateNewAsync(newTopic);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal("New Topic", result.Data.Name);
            Assert.NotEqual(Guid.Empty, result.Data.Id);
        }

        [Fact]
        public async Task UpdateAsync_WithValidData_UpdatesTopic()
        {
            // Arrange
            var topicToUpdate = _topics[0];
            var lastUpdatedAt = topicToUpdate.UpdatedAt;
            var updateRequest = new TopicUpdateRequestModel
            {
                Id = topicToUpdate.Id,
                Name = "Updated Topic Name",
                Description = "Updated description",
            };

            // Act
            var result = await _service.UpdateAsync(updateRequest);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal("Updated Topic Name", result.Data.Name);
            Assert.Equal("Updated description", result.Data.Description);
            Assert.True(result.Data.UpdatedAt > lastUpdatedAt);
        }

        [Fact]
        public async Task DeleteAsync_WithValidId_DeletesTopic()
        {
            // Arrange
            var id = _topics[0].Id;

            // Act
            var result = await _service.DeleteAsync(id);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.True(result.Data);

            // Verify deleted from db
            var topicInDb = await _dbContext.Topics.FindAsync(id);
            Assert.Null(topicInDb);
        }

        [Fact]
        public async Task DeleteAsync_WithNonExistentId_ReturnsNotFound()
        {
            // Arrange
            var nonExistentId = Guid.NewGuid();

            // Act
            var result = await _service.DeleteAsync(nonExistentId);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorType.NotFound, result.ErrorType);
        }

        [Fact]
        public async Task CreateNewAsync_WithDuplicateName_ReturnsFailure()
        {
            // Arrange
            var duplicateTopic = new TopicCreateRequestModel
            {
                Name = "Project Planning", // Already exists
                Description = "Duplicate topic description",
            };

            // Act
            var result = await _service.CreateNewAsync(duplicateTopic);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorType.Conflict, result.ErrorType);
            Assert.Null(result.Data);
        }

        [Fact]
        public async Task UpdateAsync_WithDuplicateName_ReturnsFailure()
        {
            // Arrange
            var topicToUpdate = _topics[0];
            var updateRequest = new TopicUpdateRequestModel
            {
                Id = topicToUpdate.Id,
                Name = "Technical Discussion", // Already exists
                Description = topicToUpdate.Description,
            };

            // Act
            var result = await _service.UpdateAsync(updateRequest);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorType.Conflict, result.ErrorType);
            Assert.Null(result.Data);
        }

        public void Dispose()
        {
            _dbContext?.Dispose();
        }

        public async ValueTask DisposeAsync()
        {
            if (_dbContext != null)
            {
                await _dbContext.DisposeAsync();
            }
        }
    }
}
