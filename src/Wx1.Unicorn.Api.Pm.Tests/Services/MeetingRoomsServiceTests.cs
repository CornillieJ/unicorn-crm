using Microsoft.EntityFrameworkCore;
using Wx1.Unicorn.Api.Pm.Core.Data;
using Wx1.Unicorn.Api.Pm.Core.Entities;
using Wx1.Unicorn.Api.Pm.Core.Services;
using Wx1.Unicorn.Api.Pm.Core.Services.Models.RequestModels;
using Xunit;

namespace Wx1.Unicorn.Api.Pm.Tests.Services
{
    public class MeetingRoomsServiceTests
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly MeetingRoomsService _service;
        private readonly List<MeetingRoom> _meetingRooms;

        public MeetingRoomsServiceTests()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _dbContext = new ApplicationDbContext(options);
            _service = new MeetingRoomsService(_dbContext);

            // Setup test data
            _meetingRooms = new List<MeetingRoom>
            {
                new MeetingRoom
                {
                    Id = Guid.NewGuid(),
                    Name = "Meeting Room A",
                    Description = "First floor conference room",
                    AmountOfSeats = 10,
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    UpdatedAt = DateTime.UtcNow.AddDays(-30),
                },
                new MeetingRoom
                {
                    Id = Guid.NewGuid(),
                    Name = "Board Room",
                    Description = "Executive board room",
                    AmountOfSeats = 20,
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    UpdatedAt = DateTime.UtcNow.AddDays(-30),
                },
                new MeetingRoom
                {
                    Id = Guid.NewGuid(),
                    Name = "Training Room",
                    Description = "Large training facility",
                    AmountOfSeats = 50,
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    UpdatedAt = DateTime.UtcNow.AddDays(-30),
                },
            };

            _dbContext.MeetingRooms.AddRange(_meetingRooms);
            _dbContext.SaveChanges();
        }

        [Fact]
        public async Task GetAllAsync_ReturnsAllMeetingRooms()
        {
            // Act
            var result = await _service.GetAllAsync();

            // Assert
            Assert.True(result.IsSuccess);
            var meetingRooms = result.Data.ToList();
            Assert.Equal(3, meetingRooms.Count);
            Assert.Contains(meetingRooms, mr => mr.Name == "Meeting Room A");
            Assert.Contains(meetingRooms, mr => mr.Name == "Board Room");
            Assert.Contains(meetingRooms, mr => mr.Name == "Training Room");
        }

        [Fact]
        public async Task GetByIdAsync_ExistingId_ReturnsMeetingRoom()
        {
            // Arrange
            var expectedRoom = _meetingRooms[0];

            // Act
            var result = await _service.GetByIdAsync(expectedRoom.Id);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(expectedRoom.Id, result.Data.Id);
            Assert.Equal(expectedRoom.Name, result.Data.Name);
            Assert.Equal(expectedRoom.Description, result.Data.Description);
            Assert.Equal(expectedRoom.AmountOfSeats, result.Data.AmountOfSeats);
        }

        [Fact]
        public async Task GetByIdAsync_NonExistentId_ReturnsFailure()
        {
            // Act
            var result = await _service.GetByIdAsync(Guid.NewGuid());

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Null(result.Data);
        }

        [Fact]
        public async Task CreateNewAsync_ValidData_CreatesMeetingRoom()
        {
            // Arrange
            var newRoom = new MeetingRoomCreateRequestModel
            {
                Name = "New Meeting Room",
                Description = "Brand new room",
                AmountOfSeats = 15,
                MeetingIds = new List<Guid>(),
            };

            // Act
            var result = await _service.CreateNewAsync(newRoom);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Data);
            Assert.Equal(newRoom.Name, result.Data.Name);
            Assert.Equal(newRoom.Description, result.Data.Description);
            Assert.Equal(newRoom.AmountOfSeats, result.Data.AmountOfSeats);
            Assert.NotEqual(Guid.Empty, result.Data.Id);
            Assert.True(result.Data.CreatedAt > DateTime.UtcNow.AddMinutes(-1));
            Assert.True(result.Data.UpdatedAt > DateTime.UtcNow.AddMinutes(-1));

            // Verify in database
            var inDb = await _dbContext.MeetingRooms.FindAsync(result.Data.Id);
            Assert.NotNull(inDb);
            Assert.Equal(newRoom.Name, inDb.Name);
            Assert.Equal(newRoom.AmountOfSeats, inDb.AmountOfSeats);
        }

        [Fact]
        public async Task CreateNewAsync_DuplicateName_ReturnsFailure()
        {
            // Arrange
            var duplicateRoom = new MeetingRoomCreateRequestModel
            {
                Name = "Meeting Room A", // Already exists
                Description = "Duplicate room",
                AmountOfSeats = 10,
                MeetingIds = new List<Guid>(),
            };

            // Act
            var result = await _service.CreateNewAsync(duplicateRoom);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Null(result.Data);
        }

        [Fact]
        public async Task CreateNewAsync_InvalidSeats_ReturnsFailure()
        {
            // Arrange
            var invalidRoom = new MeetingRoomCreateRequestModel
            {
                Name = "Invalid Room",
                Description = "Room with invalid seat count",
                AmountOfSeats = 0, // Invalid
                MeetingIds = new List<Guid>(),
            };

            // Act
            var result = await _service.CreateNewAsync(invalidRoom);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Null(result.Data);
        }

        [Fact]
        public async Task UpdateAsync_ValidData_UpdatesMeetingRoom()
        {
            // Arrange
            var roomToUpdate = _meetingRooms[1];
            var updateModel = new MeetingRoomUpdateRequestModel
            {
                Id = roomToUpdate.Id,
                Name = "Updated Board Room",
                Description = "Renovated executive room",
                AmountOfSeats = 25,
                MeetingIds = new List<Guid>(),
            };

            // Act
            var result = await _service.UpdateAsync(updateModel);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(updateModel.Name, result.Data.Name);
            Assert.Equal(updateModel.Description, result.Data.Description);
            Assert.Equal(updateModel.AmountOfSeats, result.Data.AmountOfSeats);

            // Verify in database
            var inDb = await _dbContext.MeetingRooms.FindAsync(roomToUpdate.Id);
            Assert.NotNull(inDb);
            Assert.Equal(updateModel.Name, inDb.Name);
            Assert.Equal(updateModel.AmountOfSeats, inDb.AmountOfSeats);
        }

        [Fact]
        public async Task UpdateAsync_DuplicateName_ReturnsFailure()
        {
            // Arrange
            var roomToUpdate = _meetingRooms[2];
            var updateModel = new MeetingRoomUpdateRequestModel
            {
                Id = roomToUpdate.Id,
                Name = "Meeting Room A", // Already exists
                Description = roomToUpdate.Description,
                AmountOfSeats = roomToUpdate.AmountOfSeats,
                MeetingIds = new List<Guid>(),
            };

            // Act
            var result = await _service.UpdateAsync(updateModel);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Null(result.Data);
        }

        [Fact]
        public async Task UpdateAsync_InvalidSeats_ReturnsFailure()
        {
            // Arrange
            var roomToUpdate = _meetingRooms[0];
            var updateModel = new MeetingRoomUpdateRequestModel
            {
                Id = roomToUpdate.Id,
                Name = roomToUpdate.Name,
                Description = roomToUpdate.Description,
                AmountOfSeats = 0, // Invalid
                MeetingIds = new List<Guid>(),
            };

            // Act
            var result = await _service.UpdateAsync(updateModel);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Null(result.Data);
        }

        [Fact]
        public async Task DeleteAsync_ExistingId_DeletesMeetingRoom()
        {
            // Arrange
            var roomToDelete = _meetingRooms[0];

            // Act
            var result = await _service.DeleteAsync(roomToDelete.Id);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.True(result.Data);

            // Verify deleted
            var inDb = await _dbContext.MeetingRooms.FindAsync(roomToDelete.Id);
            Assert.Null(inDb);
        }

        [Fact]
        public async Task DeleteAsync_NonExistentId_ReturnsFailure()
        {
            // Act
            var result = await _service.DeleteAsync(Guid.NewGuid());

            // Assert
            Assert.False(result.IsSuccess);
            Assert.False(result.Data);
        }
    }
}
