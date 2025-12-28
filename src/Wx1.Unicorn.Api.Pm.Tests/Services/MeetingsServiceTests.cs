using Microsoft.EntityFrameworkCore;
using Wx1.Unicorn.Api.Pm.Core.Data;
using Wx1.Unicorn.Api.Pm.Core.Entities;
using Wx1.Unicorn.Api.Pm.Core.Services;
using Wx1.Unicorn.Api.Pm.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared;

namespace Wx1.Unicorn.Api.Pm.Tests.Services
{
    public class MeetingsServiceTests : IDisposable, IAsyncDisposable
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly List<SecurityLevel> _securityLevels;
        private readonly List<MeetingRoom> _meetingRooms;
        private readonly List<Topic> _topics;
        private readonly List<Session> _sessions;
        private readonly List<ClassificationLevel> _classificationLevels;
        private readonly List<MeetingType> _meetingTypes;
        private readonly List<ProgressStatus> _progressStatuses;
        private readonly List<RequestStatus> _requestStatuses;
        private readonly List<Event> _events;
        private readonly List<Document> _documents;
        private readonly List<Meeting> _meetings;
        private readonly MeetingsService _service;

        public MeetingsServiceTests()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            _dbContext = new ApplicationDbContext(options);

            // Seed lookup tables
            _meetingTypes = new List<MeetingType>
            {
                new()
                {
                    Id = Guid.Parse("10000000-0000-0000-0000-000000000001"),
                    Name = "Team Meeting",
                    Description = "Team Meeting",
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    UpdatedAt = DateTime.UtcNow.AddDays(-30),
                },
                new()
                {
                    Id = Guid.Parse("10000000-0000-0000-0000-000000000002"),
                    Name = "Client Call",
                    Description = "Client Call",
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

            // Add Security Levels
            _securityLevels = new List<SecurityLevel>
            {
                new()
                {
                    Id = Guid.Parse("15000000-0000-0000-0000-000000000001"),
                    Name = "Confidential",
                    Description = "Confidential information",
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    UpdatedAt = DateTime.UtcNow.AddDays(-30),
                },
            };

            // Add Meeting Rooms
            _meetingRooms = new List<MeetingRoom>
            {
                new()
                {
                    Id = Guid.Parse("16000000-0000-0000-0000-000000000001"),
                    Name = "Room 101",
                    Description = "Meeting room 101",
                    AmountOfSeats = 10,
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    UpdatedAt = DateTime.UtcNow.AddDays(-30),
                },
            };

            // Add Topics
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
            };

            // Add Sessions
            _sessions = new List<Session>
            {
                new()
                {
                    Id = Guid.Parse("1A000000-0000-0000-0000-000000000001"),
                    Name = "Morning Session",
                    StartDateTime = DateTime.UtcNow.AddHours(9),
                    EndDateTime = DateTime.UtcNow.AddHours(12),
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    UpdatedAt = DateTime.UtcNow.AddDays(-30),
                },
            };

            // Add Classification Levels
            _classificationLevels = new List<ClassificationLevel>
            {
                new()
                {
                    Id = Guid.Parse("2A000000-0000-0000-0000-000000000001"),
                    Name = "Internal Use",
                    Description = "For internal use only",
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    UpdatedAt = DateTime.UtcNow.AddDays(-30),
                },
            };

            // Create a project for the events
            var project = new Project
            {
                Id = Guid.Parse("3A000000-0000-0000-0000-000000000001"),
                Name = "Test Project",
                Description = "Test Project",
                ProjectTypeId = Guid.NewGuid(),
                ProjectStatusId = Guid.NewGuid(),
                RequestStatusId = Guid.NewGuid(),
                ProgressStatusId = Guid.NewGuid(),
                CreatedAt = DateTime.UtcNow.AddDays(-10),
                UpdatedAt = DateTime.UtcNow.AddDays(-10),
            };

            _events = new List<Event>
            {
                new()
                {
                    Id = Guid.Parse("4A000000-0000-0000-0000-000000000001"),
                    Name = "Kickoff",
                    Description = "Kickoff meeting",
                    ProjectId = project.Id,
                    CreatedAt = DateTime.UtcNow.AddDays(-9),
                    UpdatedAt = DateTime.UtcNow.AddDays(-9),
                },
                new()
                {
                    Id = Guid.Parse("4A000000-0000-0000-0000-000000000002"),
                    Name = "Review",
                    Description = "Review meeting",
                    ProjectId = project.Id,
                    CreatedAt = DateTime.UtcNow.AddDays(-8),
                    UpdatedAt = DateTime.UtcNow.AddDays(-8),
                },
            };

            _documents = new List<Document>
            {
                new()
                {
                    Id = Guid.Parse("5A000000-0000-0000-0000-000000000001"),
                    Name = "Agenda.docx",
                    Description = "Meeting agenda",
                    DocumentUrl = "/documents/agenda1.docx",
                    CreatedAt = DateTime.UtcNow.AddDays(-2),
                    UpdatedAt = DateTime.UtcNow.AddDays(-2),
                },
                new()
                {
                    Id = Guid.Parse("5A000000-0000-0000-0000-000000000002"),
                    Name = "Minutes.docx",
                    Description = "Meeting minutes",
                    DocumentUrl = "/documents/minutes1.docx",
                    CreatedAt = DateTime.UtcNow.AddDays(-1),
                    UpdatedAt = DateTime.UtcNow.AddDays(-1),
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
                    MeetingTypeId = _meetingTypes[0].Id,
                    ProgressStatusId = _progressStatuses[0].Id,
                    EventId = _events[0].Id,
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
                    MeetingTypeId = _meetingTypes[1].Id,
                    ProgressStatusId = _progressStatuses[1].Id,
                    EventId = _events[1].Id,
                    CreatedAt = DateTime.UtcNow.AddDays(-7),
                    UpdatedAt = DateTime.UtcNow.AddDays(-7),
                },
            };

            // Set up relationships
            _meetings[0].Documents = new List<Document> { _documents[0] };
            _meetings[1].Documents = new List<Document> { _documents[1] };

            // Set additional properties for meetings
            foreach (var meeting in _meetings)
            {
                meeting.SecurityLevelId = _securityLevels[0].Id;
                meeting.ClassificationLevelId = _classificationLevels[0].Id;
                meeting.RequestStatusId = _requestStatuses[0].Id;
                meeting.MeetingRoomId = _meetingRooms[0].Id;
                meeting.Topics = new List<Topic> { _topics[0] };
                meeting.Sessions = new List<Session> { _sessions[0] };
            }
            // Add to in-memory db
            _dbContext.SecurityLevels.AddRange(_securityLevels);
            _dbContext.MeetingRooms.AddRange(_meetingRooms);
            _dbContext.Topics.AddRange(_topics);
            _dbContext.Sessions.AddRange(_sessions);
            _dbContext.MeetingTypes.AddRange(_meetingTypes);
            _dbContext.ClassificationLevels.AddRange(_classificationLevels);
            _dbContext.ProgressStatuses.AddRange(_progressStatuses);
            _dbContext.RequestStatuses.AddRange(_requestStatuses);
            _dbContext.Projects.Add(project);
            _dbContext.Events.AddRange(_events);
            _dbContext.Documents.AddRange(_documents);
            _dbContext.Meetings.AddRange(_meetings);
            _dbContext.SaveChanges();

            var meetingRoomService = new MeetingRoomsService(_dbContext);
            var meetingTypesService = new MeetingTypesService(_dbContext);
            _service = new MeetingsService(_dbContext, meetingRoomService, meetingTypesService);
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
        public async Task GetAllAsync_ReturnsAllMeetings()
        {
            // Act
            var result = await _service.GetAllAsync();

            // Assert
            Assert.True(result.IsSuccess);
            var list = result.Data.ToList();
            Assert.Equal(2, list.Count);
            Assert.Contains(list, m => m.Name == "Weekly Team Sync");
            Assert.Contains(list, m => m.Name == "Client Review");
        }
        #endregion

        #region Get by Id
        [Fact]
        public async Task GetByIdAsync_WithValidId_ReturnsMeeting()
        {
            // Arrange
            var id = _meetings[0].Id;

            // Act
            var result = await _service.GetByIdAsync(id);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal("Weekly Team Sync", result.Data.Name);
        }

        [Fact]
        public async Task GetByIdAsync_WithValidId_IncludesNavigationProps()
        {
            // Arrange
            var id = _meetings[0].Id;

            // Act
            var result = await _service.GetByIdAsync(id);

            // Assert
            Assert.True(result.IsSuccess);
            var meeting = result.Data;

            Assert.NotNull(meeting.MeetingType);
            Assert.Equal(_meetingTypes[0].Id, meeting.MeetingType.Id);

            Assert.NotNull(meeting.ProgressStatus);
            Assert.Equal(_progressStatuses[0].Id, meeting.ProgressStatus.Id);

            Assert.NotNull(meeting.Event);
            Assert.Equal(_events[0].Id, meeting.Event.Id);

            Assert.NotNull(meeting.Documents);
            Assert.Single(meeting.Documents);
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
        public async Task CreateNewAsync_WithValidRequest_CreatesMeeting()
        {
            // Arrange
            var newMeeting = new MeetingCreateRequestModel
            {
                Name = "New Team Meeting",
                Description = "New team sync",
                StartDate = DateTime.UtcNow.AddDays(3),
                EndDate = DateTime.UtcNow.AddDays(3).AddHours(1),
                MeetingTypeId = _meetingTypes[0].Id,
                ProgressStatusId = _progressStatuses[0].Id,
                EventId = _events[0].Id,
                SecurityLevelId = _securityLevels[0].Id,
                ClassificationLevelId = _classificationLevels[0].Id,
                RequestStatusId = _requestStatuses[0].Id,
                MeetingRoomId = _meetingRooms[0].Id,
                DocumentIds = new[] { _documents[0].Id },
                TopicIds = new[] { _topics[0].Id },
                SessionIds = new[] { _sessions[0].Id },
                ExtraRequirements = "Projector needed",
            };

            // Act
            var result = await _service.CreateNewAsync(newMeeting);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal("New Team Meeting", result.Data.Name);

            // Verify persisted in db
            var meetingInDb = await _dbContext
                .Meetings.Include(m => m.Documents)
                .FirstOrDefaultAsync(m => m.Id == result.Data.Id);

            Assert.NotNull(meetingInDb);
            Assert.Single(meetingInDb.Documents);
        }

        [Fact]
        public async Task CreateNewAsync_WithInvalidMeetingTypeId_ReturnsNotFound()
        {
            // Arrange
            var newMeeting = new MeetingCreateRequestModel
            {
                Name = "Invalid Meeting",
                Description = "Invalid meeting type",
                StartDate = DateTime.UtcNow.AddDays(1),
                EndDate = DateTime.UtcNow.AddDays(1).AddHours(1),
                MeetingTypeId = Guid.NewGuid(), // Invalid ID
                ProgressStatusId = _progressStatuses[0].Id,
                EventId = _events[0].Id,
                SecurityLevelId = _securityLevels[0].Id,
                ClassificationLevelId = _classificationLevels[0].Id,
                RequestStatusId = _requestStatuses[0].Id,
                MeetingRoomId = _meetingRooms[0].Id,
                TopicIds = new[] { _topics[0].Id },
                SessionIds = new[] { _sessions[0].Id },
                ExtraRequirements = "Projector needed",
            };

            // Act
            var result = await _service.CreateNewAsync(newMeeting);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorType.NotFound, result.ErrorType);
        }

        [Fact]
        public async Task CreateNewAsync_WithSameNameDifferentDate_CreatesMeeting()
        {
            // Arrange - Create a meeting with same name but different date
            var newMeeting = new MeetingCreateRequestModel
            {
                Name = "Weekly Team Sync", // Same name as existing meeting
                Description = "Same name but different date",
                StartDate = DateTime.UtcNow.AddDays(10), // Different date
                EndDate = DateTime.UtcNow.AddDays(10).AddHours(1),
                MeetingTypeId = _meetingTypes[0].Id,
                ProgressStatusId = _progressStatuses[0].Id,
                EventId = _events[0].Id,
                SecurityLevelId = _securityLevels[0].Id,
                ClassificationLevelId = _classificationLevels[0].Id,
                RequestStatusId = _requestStatuses[0].Id,
                MeetingRoomId = _meetingRooms[0].Id,
                TopicIds = new[] { _topics[0].Id },
                SessionIds = new[] { _sessions[0].Id },
                DocumentIds = new[] { _documents[0].Id },
                ExtraRequirements = "Should be allowed - different date",
            };

            // Act
            var result = await _service.CreateNewAsync(newMeeting);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal("Weekly Team Sync", result.Data.Name);
            Assert.Equal(DateTime.UtcNow.AddDays(10).Date, result.Data.StartDate.Date);
        }

        [Fact]
        public async Task CreateNewAsync_WithSameNameAndDate_ReturnsConflict()
        {
            // Arrange - Create a meeting with same name and same date as an existing meeting
            var existingMeeting = _meetings[0];
            var newMeeting = new MeetingCreateRequestModel
            {
                Name = existingMeeting.Name, // Same name
                Description = "This should fail - duplicate name and date",
                StartDate = existingMeeting.StartDate, // Same date
                EndDate = existingMeeting.EndDate,
                MeetingTypeId = _meetingTypes[0].Id,
                ProgressStatusId = _progressStatuses[0].Id,
                EventId = _events[0].Id,
                SecurityLevelId = _securityLevels[0].Id,
                ClassificationLevelId = _classificationLevels[0].Id,
                RequestStatusId = _requestStatuses[0].Id,
                MeetingRoomId = _meetingRooms[0].Id,
                TopicIds = new[] { _topics[0].Id },
                SessionIds = new[] { _sessions[0].Id },
                DocumentIds = new[] { _documents[0].Id },
                ExtraRequirements = "Should fail - duplicate",
            };

            // Act
            var result = await _service.CreateNewAsync(newMeeting);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorType.Conflict, result.ErrorType);
        }
        #endregion

        #region Update
        [Fact]
        public async Task UpdateAsync_WithValidData_UpdatesMeeting()
        {
            // Arrange
            var meetingToUpdate = _meetings[0];
            var lastUpdated = meetingToUpdate.UpdatedAt;
            var updateRequest = new MeetingUpdateRequestModel
            {
                Id = meetingToUpdate.Id,
                Name = "Updated Team Sync",
                Description = meetingToUpdate.Description,
                StartDate = meetingToUpdate.StartDate,
                EndDate = meetingToUpdate.EndDate,
                MeetingTypeId = meetingToUpdate.MeetingTypeId,
                ProgressStatusId = _progressStatuses[1].Id, // Update status to Completed
                EventId = meetingToUpdate.EventId,
                SecurityLevelId = _securityLevels[0].Id,
                ClassificationLevelId = _classificationLevels[0].Id,
                RequestStatusId = _requestStatuses[1].Id, // Update to Approved
                MeetingRoomId = _meetingRooms[0].Id,
                TopicIds = new[] { _topics[0].Id },
                SessionIds = new[] { _sessions[0].Id },
                DocumentIds = new[] { _documents[0].Id },
                ExtraRequirements = "Updated requirements",
            };

            // Act
            var result = await _service.UpdateAsync(updateRequest);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal("Updated Team Sync", result.Data.Name);
            Assert.Equal(_progressStatuses[1].Id, result.Data.ProgressStatusId);
            Assert.True(result.Data.UpdatedAt > lastUpdated);
        }

        [Fact]
        public async Task UpdateAsync_WithNonExistentId_ReturnsNotFound()
        {
            // Arrange
            var updateRequest = new MeetingUpdateRequestModel
            {
                Id = Guid.NewGuid(), // Non-existent ID
                Name = "Non-existent Meeting",
                Description = "This meeting doesn't exist",
                StartDate = DateTime.UtcNow,
                EndDate = DateTime.UtcNow.AddHours(1),
                MeetingTypeId = _meetingTypes[0].Id,
                ProgressStatusId = _progressStatuses[0].Id,
                EventId = _events[0].Id,
                SecurityLevelId = _securityLevels[0].Id,
                ClassificationLevelId = _classificationLevels[0].Id,
                RequestStatusId = _requestStatuses[0].Id,
                MeetingRoomId = _meetingRooms[0].Id,
                TopicIds = new[] { _topics[0].Id },
                SessionIds = new[] { _sessions[0].Id },
                DocumentIds = new[] { _documents[0].Id },
                ExtraRequirements = "Test requirements",
            };

            // Act
            var result = await _service.UpdateAsync(updateRequest);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorType.NotFound, result.ErrorType);
        }

        [Fact]
        public async Task UpdateAsync_WithSameNameAndDateAsOtherMeeting_ReturnsConflict()
        {
            // Arrange - Get two different meetings
            var meetingToUpdate = _meetings[0];
            var otherMeeting = _meetings[1];

            // Try to update first meeting to have same name and date as second meeting
            var updateRequest = new MeetingUpdateRequestModel
            {
                Id = meetingToUpdate.Id,
                Name = otherMeeting.Name, // Same name as other meeting
                Description = meetingToUpdate.Description,
                StartDate = otherMeeting.StartDate, // Same date as other meeting
                EndDate = otherMeeting.EndDate,
                MeetingTypeId = meetingToUpdate.MeetingTypeId,
                ProgressStatusId = meetingToUpdate.ProgressStatusId,
                EventId = meetingToUpdate.EventId,
                SecurityLevelId = _securityLevels[0].Id,
                ClassificationLevelId = _classificationLevels[0].Id,
                RequestStatusId = _requestStatuses[0].Id,
                MeetingRoomId = _meetingRooms[0].Id,
                TopicIds = new[] { _topics[0].Id },
                SessionIds = new[] { _sessions[0].Id },
                DocumentIds = new[] { _documents[0].Id },
                ExtraRequirements = "Should fail - conflicts with other meeting",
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
        public async Task DeleteAsync_WithValidId_DeletesMeeting()
        {
            // Arrange
            var id = _meetings[0].Id;

            // Act
            var result = await _service.DeleteAsync(id);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.True(result.Data);

            // Verify deleted from db
            var meetingInDb = await _dbContext.Meetings.FindAsync(id);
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
