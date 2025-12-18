using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Wx1.Unicorn.Api.Pm.Tests.Services
{
    public class MeetingTypesServiceTests
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly MeetingTypesService _service;
        private readonly List<MeetingType> _meetingTypes;

        public MeetingTypesServiceTests()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _dbContext = new ApplicationDbContext(options);
            _service = new MeetingTypesService(_dbContext);

            _meetingTypes = new List<MeetingType>
            {
                new MeetingType
                {
                    Id = Guid.NewGuid(),
                    Name = "Standup",
                    Description = "Daily standup",
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    UpdatedAt = DateTime.UtcNow.AddDays(-30),
                },
                new MeetingType
                {
                    Id = Guid.NewGuid(),
                    Name = "Planning",
                    Description = "Sprint planning",
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    UpdatedAt = DateTime.UtcNow.AddDays(-30),
                },
                new MeetingType
                {
                    Id = Guid.NewGuid(),
                    Name = "Retro",
                    Description = "Sprint retrospective",
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    UpdatedAt = DateTime.UtcNow.AddDays(-30),
                },
            };

            _dbContext.MeetingTypes.AddRange(_meetingTypes);
            _dbContext.SaveChanges();
        }

        #region Gets

        [Fact]
        public async Task GetAllAsync_ReturnsAllMeetingTypes()
        {
            var result = await _service.GetAllAsync();

            Assert.True(result.IsSuccess);
            var meetingTypes = result.Data.ToList();
            Assert.Equal(3, meetingTypes.Count);
            Assert.Contains(meetingTypes, mt => mt.Name == "Standup");
            Assert.Contains(meetingTypes, mt => mt.Name == "Planning");
            Assert.Contains(meetingTypes, mt => mt.Name == "Retro");
        }

        [Fact]
        public async Task GetByIdAsync_ExistingId_ReturnsMeetingType()
    {
            var expected = _meetingTypes[0];

            var result = await _service.GetByIdAsync(expected.Id);

            Assert.True(result.IsSuccess);
            Assert.Equal(expected.Id, result.Data.Id);
            Assert.Equal(expected.Name, result.Data.Name);
            Assert.Equal(expected.Description, result.Data.Description);
        }

        [Fact]
        public async Task GetByIdAsync_NonExistentId_ReturnsFailure()
        {
            var result = await _service.GetByIdAsync(Guid.NewGuid());

            Assert.False(result.IsSuccess);
            Assert.Null(result.Data);
        }

        #endregion

        #region Create

        [Fact]
        public async Task CreateNewAsync_ValidData_CreatesMeetingType()
        {
            var newType = new MeetingTypeCreateRequestModel
            {
                Name = "New Type",
                Description = "Description",
            };

            var result = await _service.CreateNewAsync(newType);

            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Data);
            Assert.Equal(newType.Name.Trim(), result.Data.Name);
            Assert.Equal(newType.Description.Trim(), result.Data.Description);
            Assert.NotEqual(Guid.Empty, result.Data.Id);
            Assert.True(result.Data.CreatedAt > DateTime.UtcNow.AddMinutes(-1));
            Assert.True(result.Data.UpdatedAt > DateTime.UtcNow.AddMinutes(-1));

            var inDb = await _dbContext.MeetingTypes.FindAsync(result.Data.Id);
            Assert.NotNull(inDb);
            Assert.Equal(newType.Name.Trim(), inDb.Name);
        }

        [Fact]
        public async Task CreateNewAsync_DuplicateName_ReturnsValidationFailure()
        {
            var duplicate = new MeetingTypeCreateRequestModel
            {
                Name = "Standup",
                Description = "Duplicate",
            };

            var result = await _service.CreateNewAsync(duplicate);

            Assert.False(result.IsSuccess);
            Assert.Null(result.Data);
            Assert.Equal(ErrorType.Validation, result.ErrorType);
        }

        [Fact]
        public async Task CreateNewAsync_InvalidRequestModel_ReturnsValidationFailure()
        {
            ICreateRequestModel invalid = new FakeCreateRequestModel();

            var result = await _service.CreateNewAsync(invalid);

            Assert.False(result.IsSuccess);
            Assert.Null(result.Data);
            Assert.Equal(ErrorType.Validation, result.ErrorType);
        }

        #endregion
            Assert.False(result.IsSuccess);
            Assert.Null(result.Data);
        }

        #endregion
    }
}
