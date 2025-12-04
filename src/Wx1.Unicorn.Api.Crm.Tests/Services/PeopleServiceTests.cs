using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Wx1.Unicorn.Api.Crm.Core.Data;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services;
using Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared;
using Xunit;

namespace Wx1.Unicorn.Api.Crm.Tests.Services
{
    public class PeopleServiceTests
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly PeopleService _service;
        private readonly List<Person> _people;

        private readonly Guid _departmentId;
        private readonly Guid _countryId;
        private readonly Guid _clearanceLevelId;
        private readonly Guid _positionId;
        private readonly Guid _licensePlateId;

        public PeopleServiceTests()
        {
            // Setup inMemory db
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _dbContext = new ApplicationDbContext(options);

            // Seed base lookup data required by validation
            _departmentId = Guid.NewGuid();
            _countryId = Guid.NewGuid();
            _clearanceLevelId = Guid.NewGuid();
            _positionId = Guid.NewGuid();
            _licensePlateId = Guid.NewGuid();

            var department = new Department
            {
                Id = _departmentId,
                Name = "Engineering"
            };

            var country = new Country
            {
                Id = _countryId,
                Name = "Testland",
                Abbreviation = "TL"
            };

            var clearanceLevel = new ClearanceLevel
            {
                Id = _clearanceLevelId,
                Name = "Top Secret"
            };

            var position = new Position
            {
                Title = "Developer",
                Id = _positionId
            };

            var licensePlate = new LicensePlate
            {
                Plate = "TEST-123",
                Id = _licensePlateId
            };

            _dbContext.Departments.Add(department);
            _dbContext.Countries.Add(country);
            _dbContext.ClearanceLevels.Add(clearanceLevel);
            _dbContext.Positions.Add(position);
            _dbContext.LicensePlates.Add(licensePlate);

            // Seed people
            _people = new List<Person>
            {
                new()
                {
                    Id = Guid.NewGuid(),
                    FirstName = "John",
                    LastName = "Doe",
                    Email = "john.doe@test.com",
                    DepartmentId = _departmentId,
                    CountryId = _countryId,
                    ClearanceLevelId = _clearanceLevelId,
                    Positions = new List<Position> { position },
                    LicensePlates = new List<LicensePlate> { licensePlate },
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    FirstName = "Jane",
                    LastName = "Smith",
                    Email = "jane.smith@test.com",
                    DepartmentId = _departmentId,
                    CountryId = _countryId,
                    ClearanceLevelId = _clearanceLevelId
                }
            };

            _dbContext.People.AddRange(_people);
            _dbContext.SaveChanges();

            // Create service (other dependencies are not used in current implementation)
            _service = new PeopleService(_dbContext, positions: null, relations: null, documents: null);
        }

        #region Get All

        [Fact]
        public async Task GetAllAsync_ReturnsAllPeople()
        {
            // Act
            var result = await _service.GetAllAsync();

            // Assert
            Assert.True(result.IsSuccess);

            var people = result.Data;
            Assert.Equal(_people.Count, people.Count());

            foreach (var person in people)
            {
                Assert.Contains(
                    _people,
                    p =>
                        p.Id == person.Id &&
                        p.FirstName == person.FirstName &&
                        p.LastName == person.LastName &&
                        p.Email == person.Email
                );
            }
        }

        #endregion

        #region Get By Id

        [Fact]
        public async Task GetById_ExistingId_ReturnsPerson()
        {
            // Arrange
            var personId = _people.First().Id;

            // Act
            var result = await _service.GetByIdAsync(personId);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(_people.First().FirstName, result.Data.FirstName);
            Assert.Equal(_people.First().LastName, result.Data.LastName);
            Assert.Equal(_people.First().Email, result.Data.Email);
        }

        [Fact]
        public async Task GetById_ExistingId_HasIncludes()
        {
            // Arrange
            var person = _people.First();
            var personId = person.Id;

            // Act
            var result = await _service.GetByIdAsync(personId);

            // Assert
            Assert.True(result.IsSuccess);

            // Positions and LicensePlates should be loaded due to IncludePropertiesForOne
            Assert.NotNull(result.Data.Positions);
            Assert.Single(result.Data.Positions);
            Assert.Equal(_positionId, result.Data.Positions.First().Id);

            Assert.NotNull(result.Data.LicensePlates);
            Assert.Single(result.Data.LicensePlates);
            Assert.Equal(_licensePlateId, result.Data.LicensePlates.First().Id);

            // ClearanceLevel should also be included
            Assert.NotNull(result.Data.ClearanceLevel);
            Assert.Equal(_clearanceLevelId, result.Data.ClearanceLevel.Id);
        }

        [Fact]
        public async Task GetById_NonExistingId_ReturnsNotFound()
        {
            // Arrange
            var personId = Guid.NewGuid();

            // Act
            var result = await _service.GetByIdAsync(personId);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorType.NotFound, result.ErrorType);
        }

        #endregion

        #region Create

        [Fact]
        public async Task CreateNewAsync_WithValidData_CreatesPerson()
        {
            // Arrange
            var model = new PersonCreateRequestModel
            {
                FirstName = "New",
                LastName = "Person",
                Email = "new.person@test.com",
                Phone = "123456",
                DepartmentId = _departmentId,
                CountryId = _countryId,
                ClearanceLevelId = _clearanceLevelId,
                PositionIds = new[] { _positionId },
                LicensePlateIds = new[] { _licensePlateId }
            };

            // Act
            var result = await _service.CreateNewAsync(model);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.NotEqual(Guid.Empty, result.Data.Id);
            Assert.Equal(model.FirstName, result.Data.FirstName);
            Assert.Equal(model.LastName, result.Data.LastName);
            Assert.Equal(model.Email.ToLower(), result.Data.Email);

            // verify it was added to the database
            var personInDb = await _dbContext.People
                .Include(p => p.Positions)
                .Include(p => p.LicensePlates)
                .FirstOrDefaultAsync(p => p.Id == result.Data.Id);

            Assert.NotNull(personInDb);
            Assert.Single(personInDb.Positions);
            Assert.Equal(_positionId, personInDb.Positions.First().Id);
            Assert.Single(personInDb.LicensePlates);
            Assert.Equal(_licensePlateId, personInDb.LicensePlates.First().Id);
        }

        [Fact]
        public async Task CreateNewAsync_WithDuplicateEmail_ReturnsConflict()
        {
            // Arrange
            var existing = _people.First();

            var model = new PersonCreateRequestModel
            {
                FirstName = "SomeoneElse",
                LastName = "DuplicateEmail",
                Email = existing.Email, // duplicate email
                DepartmentId = _departmentId,
                CountryId = _countryId,
                ClearanceLevelId = _clearanceLevelId
            };

            // Act
            var result = await _service.CreateNewAsync(model);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorType.Conflict, result.ErrorType);
        }

        [Fact]
        public async Task CreateNewAsync_WithDuplicateFirstName_ReturnsConflict()
        {
            // Arrange
            var existing = _people.First();

            var model = new PersonCreateRequestModel
            {
                FirstName = existing.FirstName, // duplicate first name
                LastName = "Other",
                Email = "unique.email@test.com",
                DepartmentId = _departmentId,
                CountryId = _countryId,
                ClearanceLevelId = _clearanceLevelId
            };

            // Act
            var result = await _service.CreateNewAsync(model);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorType.Conflict, result.ErrorType);
        }

        [Fact]
        public async Task CreateNewAsync_WithNonExistingDepartment_ReturnsValidation()
        {
            // Arrange
            var model = new PersonCreateRequestModel
            {
                FirstName = "Invalid",
                LastName = "Department",
                Email = "invalid.department@test.com",
                DepartmentId = Guid.NewGuid(), // does not exist
                CountryId = _countryId,
                ClearanceLevelId = _clearanceLevelId
            };

            // Act
            var result = await _service.CreateNewAsync(model);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorType.Validation, result.ErrorType);
        }

        [Fact]
        public async Task CreateNewAsync_WithNonExistingCountry_ReturnsValidation()
        {
            // Arrange
            var model = new PersonCreateRequestModel
            {
                FirstName = "Invalid",
                LastName = "Country",
                Email = "invalid.country@test.com",
                DepartmentId = _departmentId,
                CountryId = Guid.NewGuid(), // does not exist
                ClearanceLevelId = _clearanceLevelId
            };

            // Act
            var result = await _service.CreateNewAsync(model);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorType.Validation, result.ErrorType);
        }

        [Fact]
        public async Task CreateNewAsync_WithNonExistingClearanceLevel_ReturnsValidation()
        {
            // Arrange
            var model = new PersonCreateRequestModel
            {
                FirstName = "Invalid",
                LastName = "Clearance",
                Email = "invalid.clearance@test.com",
                DepartmentId = _departmentId,
                CountryId = _countryId,
                ClearanceLevelId = Guid.NewGuid() // does not exist
            };

            // Act
            var result = await _service.CreateNewAsync(model);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorType.Validation, result.ErrorType);
        }

        [Fact]
        public async Task CreateNewAsync_WithNonExistingPosition_ReturnsValidation()
        {
            // Arrange
            var model = new PersonCreateRequestModel
            {
                FirstName = "Invalid",
                LastName = "Position",
                Email = "invalid.position@test.com",
                DepartmentId = _departmentId,
                CountryId = _countryId,
                ClearanceLevelId = _clearanceLevelId,
                PositionIds = new[] { Guid.NewGuid() } // does not exist
            };

            // Act
            var result = await _service.CreateNewAsync(model);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorType.Validation, result.ErrorType);
        }

        [Fact]
        public async Task CreateNewAsync_WithNonExistingLicensePlate_ReturnsValidation()
        {
            // Arrange
            var model = new PersonCreateRequestModel
            {
                FirstName = "Invalid",
                LastName = "LicensePlate",
                Email = "invalid.license@test.com",
                DepartmentId = _departmentId,
                CountryId = _countryId,
                ClearanceLevelId = _clearanceLevelId,
                LicensePlateIds = new[] { Guid.NewGuid() } // does not exist
            };

            // Act
            var result = await _service.CreateNewAsync(model);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorType.Validation, result.ErrorType);
        }

        #endregion

        #region Update

        [Fact]
        public async Task UpdateAsync_WithValidData_UpdatesPerson()
        {
            // Arrange
            var person = _people.First();

            var model = new PersonUpdateRequestModel
            {
                Id = person.Id,
                FirstName = "UpdatedFirst",
                LastName = "UpdatedLast",
                Email = "updated.email@test.com",
                Phone = "999999",
                DepartmentId = _departmentId,
                CountryId = _countryId,
                ClearanceLevelId = _clearanceLevelId,
                PositionIds = new[] { _positionId },
                LicensePlateIds = new[] { _licensePlateId }
            };

            // Act
            var result = await _service.UpdateAsync(model);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(model.FirstName, result.Data.FirstName);
            Assert.Equal(model.LastName, result.Data.LastName);
            Assert.Equal(model.Email.ToLower(), result.Data.Email);

            // Verify in database
            var personInDb = await _dbContext.People
                .Include(p => p.Positions)
                .Include(p => p.LicensePlates)
                .FirstOrDefaultAsync(p => p.Id == person.Id);

            Assert.NotNull(personInDb);
            Assert.Equal(model.FirstName, personInDb.FirstName);
            Assert.Equal(model.LastName, personInDb.LastName);
            Assert.Equal(model.Email.ToLower(), personInDb.Email);
            Assert.Single(personInDb.Positions);
            Assert.Equal(_positionId, personInDb.Positions.First().Id);
            Assert.Single(personInDb.LicensePlates);
            Assert.Equal(_licensePlateId, personInDb.LicensePlates.First().Id);
        }

        [Fact]
        public async Task UpdateAsync_WithDuplicateEmail_ReturnsConflict()
        {
            // Arrange
            var person = _people.First();
            var other = _people.Last();

            var model = new PersonUpdateRequestModel
            {
                Id = person.Id,
                FirstName = "Updated",
                LastName = "Person",
                Email = other.Email, // duplicate email
                DepartmentId = _departmentId,
                CountryId = _countryId,
                ClearanceLevelId = _clearanceLevelId
            };

            // Act
            var result = await _service.UpdateAsync(model);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorType.Conflict, result.ErrorType);
        }

        [Fact]
        public async Task UpdateAsync_WithDuplicateFirstName_ReturnsConflict()
        {
            // Arrange
            var person = _people.First();
            var other = _people.Last();

            var model = new PersonUpdateRequestModel
            {
                Id = person.Id,
                FirstName = other.FirstName, // duplicate first name
                LastName = "Person",
                Email = "unique.email@test.com",
                DepartmentId = _departmentId,
                CountryId = _countryId,
                ClearanceLevelId = _clearanceLevelId
            };

            // Act
            var result = await _service.UpdateAsync(model);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorType.Conflict, result.ErrorType);
        }

        [Fact]
        public async Task UpdateAsync_NonExistingId_ReturnsNotFound()
        {
            // Arrange
            var model = new PersonUpdateRequestModel
            {
                Id = Guid.NewGuid(),
                FirstName = "NonExisting",
                LastName = "Person",
                Email = "non.existing@test.com",
                DepartmentId = _departmentId,
                CountryId = _countryId,
                ClearanceLevelId = _clearanceLevelId
            };

            // Act
            var result = await _service.UpdateAsync(model);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorType.NotFound, result.ErrorType);
        }

        #endregion

        #region Delete

        [Fact]
        public async Task DeleteAsync_ExistingId_DeletesPerson()
        {
            // Arrange
            var person = _people.First();

            // Act
            var result = await _service.DeleteAsync(person.Id);

            // Assert
            Assert.True(result.IsSuccess);

            var personInDb = await _dbContext.People.FindAsync(person.Id);
            Assert.Null(personInDb);
        }

        [Fact]
        public async Task DeleteAsync_NonExistingId_ReturnsNotFound()
        {
            // Arrange
            var id = Guid.NewGuid();

            // Act
            var result = await _service.DeleteAsync(id);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorType.NotFound, result.ErrorType);
        }

        #endregion
    }
}
