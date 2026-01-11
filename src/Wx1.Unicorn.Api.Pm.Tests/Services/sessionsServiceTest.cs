using Microsoft.EntityFrameworkCore;
using Wx1.Unicorn.Api.Pm.Core.Data;
using Wx1.Unicorn.Api.Pm.Core.Entities;
using Wx1.Unicorn.Api.Pm.Core.Services;
using Wx1.Unicorn.Api.Pm.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared;

namespace Wx1.Unicorn.Api.Pm.Tests.Services
{
    public class sessionsServiceTest : IDisposable, IAsyncDisposable
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly List<SessionType> _sessionTypes;
        private readonly List<ProgressStatus> _progressStatuses;
        private readonly List<RequestStatus> _requestStatuses;
        private readonly List<Topic> _topics;
        private readonly List<Session> _sessions;
        private readonly List<Meeting> _meetings;
        private readonly SessionsService _service;

        public sessionsServiceTest()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            _dbContext = new ApplicationDbContext(options);

            _sessionTypes = new List<SessionType>
            {
                new()
                {
                    Id = Guid.Parse("99999999-3333-3333-3333-333333333001"),
                    Name = "Briefing",
                    Description = "Informatie/briefing sessie",
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    UpdatedAt = DateTime.UtcNow.AddDays(-30),
                },
                new()
                {
                    Id = Guid.Parse("99999999-3333-3333-3333-333333333002"),
                    Name = "Workshop",
                    Description = "Interactieve werksessie",
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    UpdatedAt = DateTime.UtcNow.AddDays(-30),
                },
            };
            _progressStatuses = new List<ProgressStatus>
            {
                new()
                {
                    Id = Guid.Parse("20000000-0000-0000-0000-000000000001"),
                    Name = "Scheduled",
                    Description = "Scheduled",
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    UpdatedAt = DateTime.UtcNow.AddDays(-30),
                },
                new()
                {
                    Id = Guid.Parse("20000000-0000-0000-0000-000000000002"),
                    Name = "Completed",
                    Description = "Completed",
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    UpdatedAt = DateTime.UtcNow.AddDays(-30),
                },
            };
            _requestStatuses = new List<RequestStatus>
            {
                new()
                {
                    Id = Guid.Parse("25000000-0000-0000-0000-000000000001"),
                    Name = "Pending",
                    Description = "Pending",
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    UpdatedAt = DateTime.UtcNow.AddDays(-30),
                },
                new()
                {
                    Id = Guid.Parse("25000000-0000-0000-0000-000000000002"),
                    Name = "Approved",
                    Description = "Approved",
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    UpdatedAt = DateTime.UtcNow.AddDays(-30),
                },
            };
            _topics = new List<Topic>
            {
                new()
                {
                    Id = Guid.Parse("17000000-0000-0000-0000-000000000001"),
                    Name = "Project Discussion",
                    Description = "General project discussion",
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    UpdatedAt = DateTime.UtcNow.AddDays(-30),
                },
                new()
                {
                    Id = Guid.Parse("17000000-0000-0000-0000-000000000002"),
                    Name = "Planning",
                    Description = "Planning, timing en deliverables",
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    UpdatedAt = DateTime.UtcNow.AddDays(-30),
                },
            };
            _sessions = new List<Session>
            {
                new()
                {
                    Id = Guid.Parse("1A000000-0000-0000-0000-000000000001"),
                    Name = "Morning Session",
                    Description = "Briefing in de ochtend",
                    StartDateTime = DateTime.UtcNow.AddHours(9),
                    EndDateTime = DateTime.UtcNow.AddHours(12),
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    UpdatedAt = DateTime.UtcNow.AddDays(-30),
                },
                new()
                {
                    Id = Guid.Parse("1A000000-0000-0000-0000-000000000002"),
                    Name = "Operational briefing",
                    Description = "Briefing over de operationele context en risico’s",
                    StartDateTime = new DateTime(2025, 03, 27, 9, 0, 0, DateTimeKind.Utc),
                    EndDateTime = new DateTime(2025, 03, 27, 10, 0, 0, DateTimeKind.Utc),
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    UpdatedAt = DateTime.UtcNow.AddDays(-30),
                },
                new()
                {
                    Id = Guid.Parse("1A000000-0000-0000-0000-000000000003"),
                    Name = "Cyber threat overview",
                    Description = "Overzicht actuele cyberdreigingen",
                    StartDateTime = DateTime.UtcNow.AddHours(9),
                    EndDateTime = DateTime.UtcNow.AddHours(12),
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    UpdatedAt = DateTime.UtcNow.AddDays(-30),
                },
            };
            _meetings = new List<Meeting>
            {
                new()
                {
                    Id = Guid.Parse("6A000000-0000-0000-0000-000000000001"),
                    Name = "Weekly Team Sync",
                    Description = "Weekly team sync meeting",
                    StartDate = DateTime.UtcNow.AddDays(1),
                    EndDate = DateTime.UtcNow.AddDays(1).AddHours(1),
                    ProgressStatusId = _progressStatuses[0].Id,
                    CreatedAt = DateTime.UtcNow.AddDays(-7),
                    UpdatedAt = DateTime.UtcNow.AddDays(-7),
                },
                new()
                {
                    Id = Guid.Parse("6A000000-0000-0000-0000-000000000002"),
                    Name = "Client Review",
                    Description = "Monthly client review meeting",
                    StartDate = DateTime.UtcNow.AddDays(2),
                    EndDate = DateTime.UtcNow.AddDays(2).AddHours(2),
                    ProgressStatusId = _progressStatuses[1].Id,
                    CreatedAt = DateTime.UtcNow.AddDays(-7),
                    UpdatedAt = DateTime.UtcNow.AddDays(-7),
                },
            };

            _sessions[0].SessionType = _sessionTypes[0];
            _sessions[0].Meeting = _meetings[0];
            _sessions[0].Topic = _topics[0];
            _sessions[0].RequestStatus = _requestStatuses[0];
            _sessions[0].ProgressStatus = _progressStatuses[0];

            _sessions[1].SessionType = _sessionTypes[1];
            _sessions[1].Meeting = _meetings[1];
            _sessions[1].Topic = _topics[1];
            _sessions[1].RequestStatus = _requestStatuses[1];
            _sessions[1].ProgressStatus = _progressStatuses[1];

            _sessions[2].SessionType = _sessionTypes[0];
            _sessions[2].Meeting = _meetings[1];
            _sessions[2].Topic = _topics[0];
            _sessions[2].RequestStatus = _requestStatuses[1];
            _sessions[2].ProgressStatus = _progressStatuses[0];

            _dbContext.Sessions.AddRange(_sessions);
            _dbContext.SessionTypes.AddRange(_sessionTypes);
            _dbContext.Meetings.AddRange(_meetings);
            _dbContext.Topics.AddRange(_topics);
            _dbContext.RequestStatuses.AddRange(_requestStatuses);
            _dbContext.ProgressStatuses.AddRange(_progressStatuses);
            _dbContext.SaveChanges();

            var meetingRoomService = new MeetingRoomsService(_dbContext);
            var sessionTypeService = new SessionTypeService(_dbContext);
            _service = new SessionsService(_dbContext, sessionTypeService);
        }

        public void Dispose()
        {
            _dbContext.Dispose();
        }

        public async ValueTask DisposeAsync()
        {
            await _dbContext.DisposeAsync();
        }

        #region Get All
        [Fact]
        public async Task GetAllAsync_ReturnsAllSessions()
        {
            // Act
            var result = await _service.GetAllAsync();

            // Assert
            Assert.True(result.IsSuccess);
            var list = result.Data.ToList();
            Assert.Equal(3, list.Count);
            Assert.Contains(list, m => m.Name == "Morning Session");
            Assert.Contains(list, m => m.Name == "Operational briefing");
            Assert.Contains(list, m => m.Name == "Cyber threat overview");
        }
        #endregion

        #region Get by Id
        [Fact]
        public async Task GetByIdAsync_WithValidId_ReturnsSession()
        {
            // Arrange
            var id = _sessions[0].Id;

            // Act
            var result = await _service.GetByIdAsync(id);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal("Morning Session", result.Data.Name);
        }

        [Fact]
        public async Task GetByIdAsync_WithValidId_IncludesNavigationProps()
        {
            // Arrange
            var id = _sessions[0].Id;

            // Act
            var result = await _service.GetByIdAsync(id);

            // Assert
            Assert.True(result.IsSuccess);
            var session = result.Data;

            Assert.NotNull(session.SessionType);
            Assert.Equal(_sessionTypes[0].Id, session.SessionType.Id);

            Assert.NotNull(session.Meeting);
            Assert.Equal(_meetings[0].Id, session.Meeting.Id);

            Assert.NotNull(session.Topic);
            Assert.Equal(_topics[0].Id, session.Topic.Id);

            Assert.NotNull(session.RequestStatus);
            Assert.Equal(_requestStatuses[0].Id, session.RequestStatus.Id);

            Assert.NotNull(session.ProgressStatus);
            Assert.Equal(_progressStatuses[0].Id, session.ProgressStatus.Id);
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
        public async Task CreateNewAsync_WithValidRequest_CreatesSession()
        {
            // Arrange
            var newSession = new SessionCreateRequestModel
            {
                Name = "New Session",
                Description = "New session",
                StartDate = DateTime.UtcNow.AddDays(3),
                EndDate = DateTime.UtcNow.AddDays(3).AddHours(1),
                SessionTypeId = _sessionTypes[0].Id,
                MeetingId = _meetings[0].Id,
                TopicId = _topics[0].Id,
                RequestStatusId = _requestStatuses[0].Id,
                ProgressStatusId = _progressStatuses[0].Id,
            };

            // Act
            var result = await _service.CreateNewAsync(newSession);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal("New Session", result.Data.Name);

            // Verify persisted in db
            var sessionInDb = await _dbContext.Sessions.FirstOrDefaultAsync(s =>
                s.Id == result.Data.Id
            );

            Assert.NotNull(sessionInDb);
        }

        [Fact]
        public async Task CreateNewAsync_WithInvalidSessionTypeId_ReturnsNotFound()
        {
            // Arrange
            var newSession = new SessionCreateRequestModel
            {
                Name = "New Session",
                Description = "New session",
                StartDate = DateTime.UtcNow.AddDays(3),
                EndDate = DateTime.UtcNow.AddDays(3).AddHours(1),
                SessionTypeId = Guid.NewGuid(), // Invalid ID
                MeetingId = _meetings[0].Id,
                TopicId = _topics[0].Id,
                RequestStatusId = _requestStatuses[0].Id,
                ProgressStatusId = _progressStatuses[0].Id,
            };

            // Act
            var result = await _service.CreateNewAsync(newSession);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorType.NotFound, result.ErrorType);
        }

        [Fact]
        public async Task CreateNewAsync_WithSameNameDifferentDate_CreatesSession()
        {
            // Arrange - Create a meeting with same name but different date
            var newSession = new SessionCreateRequestModel
            {
                Name = "Morning Session",
                Description = "Briefing in de ochtend",
                StartDate = DateTime.UtcNow.AddDays(3),
                EndDate = DateTime.UtcNow.AddDays(3).AddHours(1),
                SessionTypeId = _sessionTypes[0].Id,
                MeetingId = _meetings[0].Id,
                TopicId = _topics[0].Id,
                RequestStatusId = _requestStatuses[0].Id,
                ProgressStatusId = _progressStatuses[0].Id,
            };

            // Act
            var result = await _service.CreateNewAsync(newSession);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal("Morning Session", result.Data.Name);
            Assert.Equal(DateTime.UtcNow.AddDays(3).Date, result.Data.StartDateTime.Date);
        }

        [Fact]
        public async Task CreateNewAsync_WithSameNameAndDate_ReturnsConflict()
        {
            // Arrange - Create a meeting with same name and same date as an existing meeting
            var existingSession = _sessions[0];
            var newSession = new SessionCreateRequestModel
            {
                Name = existingSession.Name,
                Description = "Briefing in de ochtend",
                StartDate = existingSession.StartDateTime,
                EndDate = existingSession.EndDateTime,
                SessionTypeId = _sessionTypes[0].Id,
                MeetingId = _meetings[0].Id,
                TopicId = _topics[0].Id,
                RequestStatusId = _requestStatuses[0].Id,
                ProgressStatusId = _progressStatuses[0].Id,
            };

            // Act
            var result = await _service.CreateNewAsync(newSession);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorType.Conflict, result.ErrorType);
        }
        #endregion

        #region Update
        [Fact]
        public async Task UpdateAsync_WithValidData_UpdatesSession()
        {
            // Arrange
            var sessionToUpdate = _sessions[0];
            var lastUpdated = sessionToUpdate.UpdatedAt;
            var updateRequest = new SessionUpdateRequestModel
            {
                Id = sessionToUpdate.Id,
                Name = "Updated session Sync",
                Description = sessionToUpdate.Description,
                StartDate = sessionToUpdate.StartDateTime,
                EndDate = sessionToUpdate.EndDateTime,
                SessionTypeId = _sessionTypes[0].Id,
                MeetingId = _meetings[0].Id,
                TopicId = _topics[0].Id,
                RequestStatusId = _requestStatuses[1].Id, // Update to Approved
                ProgressStatusId = _progressStatuses[1].Id, // Update status to Completed
            };

            // Act
            var result = await _service.UpdateAsync(updateRequest);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal("Updated session Sync", result.Data.Name);
            Assert.Equal(_progressStatuses[1].Id, result.Data.ProgressStatusId);
            Assert.True(result.Data.UpdatedAt > lastUpdated);
        }

        [Fact]
        public async Task UpdateAsync_WithNonExistentId_ReturnsNotFound()
        {
            // Arrange
            var updateRequest = new SessionUpdateRequestModel
            {
                Id = Guid.NewGuid(), // Non-existent ID
                Name = "Non-existent Meeting",
                Description = "This meeting doesn't exist",
                StartDate = DateTime.UtcNow,
                EndDate = DateTime.UtcNow.AddHours(1),
                SessionTypeId = _sessionTypes[0].Id,
                MeetingId = _meetings[0].Id,
                TopicId = _topics[0].Id,
                RequestStatusId = _requestStatuses[1].Id, // Update to Approved
                ProgressStatusId = _progressStatuses[1].Id, // Update status to Completed
            };

            // Act
            var result = await _service.UpdateAsync(updateRequest);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorType.NotFound, result.ErrorType);
        }

        [Fact]
        public async Task UpdateAsync_WithSameNameAndDateAsOtherSession_ReturnsConflict()
        {
            // Arrange - Get two different sessions
            var sessionToUpdate = _sessions[0];
            var otherSession = _sessions[1];

            // Try to update first session to have same name and date as second meeting
            var updateRequest = new SessionUpdateRequestModel
            {
                Id = sessionToUpdate.Id,
                Name = otherSession.Name, // Same name as other meeting
                Description = sessionToUpdate.Description,
                StartDate = otherSession.StartDateTime, // Same date as other meeting
                EndDate = otherSession.EndDateTime,
                SessionTypeId = otherSession.SessionTypeId,
                MeetingId = otherSession.MeetingId,
                TopicId = otherSession.TopicId,
                ProgressStatusId = sessionToUpdate.ProgressStatusId,
                RequestStatusId = _requestStatuses[0].Id,
            };

            // Act
            var result = await _service.UpdateAsync(updateRequest);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorType.Conflict, result.ErrorType);
        }
        #endregion

        #region Delete
        [Fact]
        public async Task DeleteAsync_WithValidId_DeletesSession()
        {
            // Arrange
            var id = _sessions[0].Id;

            // Act
            var result = await _service.DeleteAsync(id);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.True(result.Data);

            // Verify deleted from db
            var meetingInDb = await _dbContext.Sessions.FindAsync(id);
            Assert.Null(meetingInDb);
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
        #endregion
    }
}
