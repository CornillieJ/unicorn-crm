using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wx1.Unicorn.Api.Pm.Core.Data;
using Wx1.Unicorn.Api.Pm.Core.Entities;
using Wx1.Unicorn.Api.Pm.Core.Services;
using Wx1.Unicorn.Api.Pm.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared;

namespace Wx1.Unicorn.Api.Pm.Tests.Services
{
    public class EventsServiceTests
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly List<ProjectType> _projectTypes;
        private readonly List<ProjectStatus> _projectStatuses;
        private readonly List<RequestStatus> _requestStatuses;
        private readonly List<ProgressStatus> _progressStatuses;
        private readonly List<Project> _projects;
        private readonly List<Event> _events;
        private readonly EventsService _service;
        private readonly ProjectsService _projectService;

        public EventsServiceTests()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            _dbContext = new ApplicationDbContext(options);

            // Seed lookup tables
            _projectTypes = new List<ProjectType>
            {
                new()
                {
                    Id = Guid.Parse("10000000-0000-0000-0000-000000000001"),
                    Name = "Type A",
                    Description = "A",
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    UpdatedAt = DateTime.UtcNow.AddDays(-30),
                },
                new()
                {
                    Id = Guid.Parse("10000000-0000-0000-0000-000000000002"),
                    Name = "Type B",
                    Description = "B",
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    UpdatedAt = DateTime.UtcNow.AddDays(-30),
                },
            };
            _projectStatuses = new List<ProjectStatus>
            {
                new()
                {
                    Id = Guid.Parse("20000000-0000-0000-0000-000000000001"),
                    Name = "Active",
                    Description = "Active",
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    UpdatedAt = DateTime.UtcNow.AddDays(-30),
                },
                new()
                {
                    Id = Guid.Parse("20000000-0000-0000-0000-000000000002"),
                    Name = "Closed",
                    Description = "Closed",
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    UpdatedAt = DateTime.UtcNow.AddDays(-30),
                },
            };
            _requestStatuses = new List<RequestStatus>
            {
                new()
                {
                    Id = Guid.Parse("30000000-0000-0000-0000-000000000001"),
                    Name = "Requested",
                    Description = "Requested",
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    UpdatedAt = DateTime.UtcNow.AddDays(-30),
                },
                new()
                {
                    Id = Guid.Parse("30000000-0000-0000-0000-000000000002"),
                    Name = "Approved",
                    Description = "Approved",
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    UpdatedAt = DateTime.UtcNow.AddDays(-30),
                },
            };
            _progressStatuses = new List<ProgressStatus>
            {
                new()
                {
                    Id = Guid.Parse("40000000-0000-0000-0000-000000000001"),
                    Name = "On Track",
                    Description = "On Track",
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    UpdatedAt = DateTime.UtcNow.AddDays(-30),
                },
                new()
                {
                    Id = Guid.Parse("40000000-0000-0000-0000-000000000002"),
                    Name = "Delayed",
                    Description = "Delayed",
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    UpdatedAt = DateTime.UtcNow.AddDays(-30),
                },
            };
            
            _projects = new List<Project>
            {
                new()
                {
                    Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa1"),
                    Name = "Project Alpha",
                    Description = "Alpha Desc",
                    GeographicZone = "EU",
                    ProjectTypeId = _projectTypes[0].Id,
                    ProjectStatusId = _projectStatuses[0].Id,
                    RequestStatusId = _requestStatuses[0].Id,
                    ProgressStatusId = _progressStatuses[0].Id,
                    CreatedAt = DateTime.UtcNow.AddDays(-10),
                    UpdatedAt = DateTime.UtcNow.AddDays(-10),
                },
                new()
                {
                    Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa2"),
                    Name = "Project Beta",
                    Description = "Beta Desc",
                    GeographicZone = "EU",
                    ProjectTypeId = _projectTypes[1].Id,
                    ProjectStatusId = _projectStatuses[1].Id,
                    RequestStatusId = _requestStatuses[1].Id,
                    ProgressStatusId = _progressStatuses[1].Id,
                    CreatedAt = DateTime.UtcNow.AddDays(-10),
                    UpdatedAt = DateTime.UtcNow.AddDays(-10),
                },
            };

            _events = new List<Event>
            {
                new()
                {
                    Id = Guid.Parse("60000000-0000-0000-0000-000000000001"),
                    Name = "Kickoff",
                    Description = "kickoff",
                    ProjectId = _projects[0].Id,
                    CreatedAt = DateTime.UtcNow.AddDays(-9),
                    UpdatedAt = DateTime.UtcNow.AddDays(-9),
                },
                new()
                {
                    Id = Guid.Parse("60000000-0000-0000-0000-000000000002"),
                    Name = "Review",
                    Description = "review",
                    ProjectId = _projects[0].Id,
                    CreatedAt = DateTime.UtcNow.AddDays(-8),
                    UpdatedAt = DateTime.UtcNow.AddDays(-8),
                },
            };            

            _projects[0].Events = new List<Event> { _events[0], _events[1] };

            // Add to in-memory db
            _dbContext.ProjectTypes.AddRange(_projectTypes);
            _dbContext.ProjectStatuses.AddRange(_projectStatuses);
            _dbContext.RequestStatuses.AddRange(_requestStatuses);
            _dbContext.ProgressStatuses.AddRange(_progressStatuses);
            _dbContext.Projects.AddRange(_projects);
            _dbContext.Events.AddRange(_events);
            _dbContext.SaveChanges();

            var typeService = new ProjectTypesService(_dbContext);
            _projectService = new ProjectsService(_dbContext, typeService);

            _service = new EventsService(_dbContext);
        }

        #region Get All
        [Fact]
        public async Task GetAllAsync_ReturnsAllEvents()
        {
            // Act
            var result = await _service.GetAllAsync();

            // Assert
            Assert.True(result.IsSuccess);
            var list = result.Data.ToList();
            Assert.Equal(2, list.Count);
            Assert.Contains(list, e => e.Name == "Kickoff");
            Assert.Contains(list, e => e.Name == "Review");
        }
        #endregion

        #region Get by Id
        [Fact]
        public async Task GetByIdAsync_WithValidId_ReturnsProject()
        {
            // Arrange
            var id = _events[0].Id;

            // Act
            var result = await _service.GetByIdAsync(id);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal("Kickoff", result.Data.Name);
        }

        [Fact]
        public async Task GetByIdAsync_WithValidId_IncludesNavigationProps()
        {
            // Arrange
            var id = _events[0].Id;

            // Act
            var result = await _service.GetByIdAsync(id);

            // Assert
            Assert.True(result.IsSuccess);
            var _event = result.Data;

            Assert.NotNull(_event.Project);
            Assert.Equal(_events[0].Project, _event.Project);

            Assert.NotNull(_event.Meetings);
            Assert.Equal(_events[0].Meetings, _event.Meetings);
        }

        [Fact]
        public async Task GetByIdAsync_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            var invalidId = Guid.NewGuid();

            // Act
            var result = await _service.GetByIdAsync(invalidId);

            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorType.NotFound, result.ErrorType);
        }
        #endregion

        #region Create
        [Fact]
        public async Task CreateNewAsync_WithValidRequest_CreatesEvent()
        {
            // Arrange
            var newEvent = new EventCreateRequestModel
            {
                Name = "Event_new",
                Description = "New event",
                StartDate = DateTime.Now,
                EndDate = DateTime.Now,
                ProjectId = _projects[0].Id,
                MeetingIds = []
            };

            // Act
            var result = await _service.CreateNewAsync(newEvent);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal("Event_new", result.Data.Name);

            // Verify persisted in db
            var eventInDb = await _dbContext
                .Events.Include(e => e.Project)
                .Include(e => e.Meetings)
                .FirstOrDefaultAsync(e => e.Id == result.Data.Id);

            Assert.NotNull(eventInDb);
            Assert.NotNull(eventInDb.Project);
            Assert.Single(eventInDb.Meetings);
        }

        [Fact]
        public async Task CreateNewAsync_WithDuplicateName_ReturnsConflict()
        {
            // Arrange
            var newProject = new EventCreateRequestModel
            {
                Name = _events[0].Name, // duplicate
                Description = "Dup",
                StartDate = DateTime.Now,
                EndDate = DateTime.Now,
                ProjectId = _projects[0].Id,
                MeetingIds = []
            };

            // Act
            var result = await _service.CreateNewAsync(newProject);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorType.Conflict, result.ErrorType);
        }        
        #endregion

        #region Update
        [Fact]
        public async Task UpdateAsync_WithValidData_UpdatesProject()
        {
            //Arrange
            var updatedProject = new ProjectUpdateRequestModel
            {
                Id = _projects[0].Id,
                Name = "Project Alpha Updated",
                Description = "Alpha Desc Upd",
                GeographicZone = "MEA",
                ProjectTypeId = _projectTypes[1].Id,
                ProjectStatusId = _projectStatuses[1].Id,
                RequestStatusId = _requestStatuses[1].Id,
                ProgressStatusId = _progressStatuses[1].Id,
                ClassificationLevelId = null, // remove association
            };

            //Act
            var result = await _service.UpdateAsync(updatedProject);

            //Assert
            Assert.True(result.IsSuccess);
            Assert.Equal("Project Alpha Updated", result.Data.Name);
            Assert.Equal("MEA", result.Data.GeographicZone);
            Assert.Equal(_projectTypes[1].Id, result.Data.ProjectTypeId);
            Assert.Null(result.Data.ClassificationLevelId);
        }

        [Fact]
        public async Task UpdateAsync_WithDuplicateName_ReturnsConflict()
        {
            //Arrange
            var updatedProject = new ProjectUpdateRequestModel
            {
                Id = _projects[0].Id,
                Name = _projects[1].Name, // name used by other record
                Description = "X",
                GeographicZone = "EU",
                ProjectTypeId = _projectTypes[0].Id,
                ProjectStatusId = _projectStatuses[0].Id,
                RequestStatusId = _requestStatuses[0].Id,
                ProgressStatusId = _progressStatuses[0].Id,
            };

            //Act
            var result = await _service.UpdateAsync(updatedProject);

            //Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorType.Conflict, result.ErrorType);
        }

        [Fact]
        public async Task UpdateAsync_WithNonExistentId_ReturnsNotFoundResult()
        {
            //Arrange
            var updatedProject = new ProjectUpdateRequestModel
            {
                Id = Guid.NewGuid(), // not in db
                Name = "Does Not Exist",
                Description = "N/A",
                GeographicZone = "EU",
                ProjectTypeId = _projectTypes[0].Id,
                ProjectStatusId = _projectStatuses[0].Id,
                RequestStatusId = _requestStatuses[0].Id,
                ProgressStatusId = _progressStatuses[0].Id,
            };

            //Act
            var result = await _service.UpdateAsync(updatedProject);

            //Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorType.NotFound, result.ErrorType);
        }

        [Fact]
        public async Task UpdateAsync_WithInvalidTypeId_ReturnsNotFound()
        {
            //Arrenge
            var updatedProject = new ProjectUpdateRequestModel
            {
                Id = _projects[0].Id,
                Name = "Alpha",
                Description = "X",
                GeographicZone = "EU",
                ProjectTypeId = Guid.NewGuid(), // invalid
                ProjectStatusId = _projectStatuses[0].Id,
                RequestStatusId = _requestStatuses[0].Id,
                ProgressStatusId = _progressStatuses[0].Id,
            };

            //Act
            var result = await _service.UpdateAsync(updatedProject);

            //Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorType.NotFound, result.ErrorType);
        }
        #endregion

        #region Delete
        [Fact]
        public async Task DeleteAsync_WithValidId_DeletesProject()
        {
            //Arrange
            var projectId = _projects[1].Id;

            //Act
            var result = await _service.DeleteAsync(projectId);

            //Assert
            Assert.True(result.IsSuccess);
            var deletedProject = await _dbContext.Projects.FindAsync(projectId);
            Assert.Null(deletedProject);
        }

        [Fact]
        public async Task DeleteAsync_WithNonExistentId_ReturnsNotFound()
        {
            // Arrange
            var nonExistentId = Guid.NewGuid();

            //Act
            var result = await _service.DeleteAsync(nonExistentId);

            //Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorType.NotFound, result.ErrorType);
        }
        #endregion
    }
}
