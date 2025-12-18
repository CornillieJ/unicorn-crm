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
    {
    }
}
