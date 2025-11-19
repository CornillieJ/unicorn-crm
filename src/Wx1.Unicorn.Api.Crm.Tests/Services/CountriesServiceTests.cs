using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wx1.Unicorn.Api.Crm.Core.Data;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services;
using Wx1.Unicorn.Api.Shared;

namespace Wx1.Unicorn.Api.Crm.Tests.Services
{
    public class CountriesServiceTests
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly CountriesService _service;
        private readonly List<Country> _countries;

        public CountriesServiceTests()
        {
            //Setup inMemory db
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            _dbContext = new ApplicationDbContext(options);

            //Setup test data

            var people = new List<Person>
            {
                new()
                {
                    Id = Guid.NewGuid(),
                    FirstName = "John",
                    LastName = "Doe",
                    CountryId = Guid.Parse("a1b2c3d4-e5f6-4789-90ab-cdef12345678"),
                },
                new ()
                {
                    Id = Guid.NewGuid(),
                    FirstName = "Jane",
                    LastName = "Smith",
                    CountryId = Guid.Parse("b2c3d4e5-f678-490a-bcde-f1234567890a"),
                }
            };

            var organisations = new List<Organisation>
            {
                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "Org 1",
                    CountryId = Guid.Parse("a1b2c3d4-e5f6-4789-90ab-cdef12345678"),
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "Org 2",
                    CountryId = Guid.Parse("b2c3d4e5-f678-490a-bcde-f1234567890a"),
                }
            };

            var services = new List<Service>
            {
                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "Service 1",
                    CountryId = Guid.Parse("a1b2c3d4-e5f6-4789-90ab-cdef12345678"),
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "Service 2",
                    CountryId = Guid.Parse("b2c3d4e5-f678-490a-bcde-f1234567890a"),
                }
            };

            _countries = new List<Country>
            {
                new()
                {
                    Id = Guid.Parse("a1b2c3d4-e5f6-4789-90ab-cdef12345678"),
                    Name = "Testland",
                    Abbreviation = "TL",
                    People = new List<Person> { people[0] },
                    Organisations = new List<Organisation> { organisations[0] },
                    Services = new List<Service> { services[0] },
                },
                new()
                {
                    Id = Guid.Parse("b2c3d4e5-f678-490a-bcde-f1234567890a"),
                    Name = "Examplestan",
                    Abbreviation = "EX",
                    People = new List<Person> { people[1] },
                    Organisations = new List<Organisation> { organisations[1] },
                    Services = new List<Service> { services[1] },
                },
            };
            //Add test data to inMemory db
            _dbContext.Countries.AddRange(_countries);
            _dbContext.SaveChanges();
            //Create service
            _service = new CountriesService(_dbContext);
        }

        #region Get All
        [Fact]
        public async Task GetAllAsync_ReturnsAllCountries()
        {
            // Act
            var result = await _service.GetAllAsync();
            // Assert
            Assert.True(result.IsSuccess);
            var countries = result.Data;
            Assert.Equal(_countries.Count, countries.Count());
            foreach (var country in countries)
            {
                Assert.Contains(_countries, c => c.Id == country.Id && c.Name == country.Name && c.Abbreviation == country.Abbreviation);
            }
        }
        #endregion

        #region Get By Id

        [Fact]
        public async Task GetById_ExistingId_ReturnsCountry()
        {
            // Arrange
            var countryId = _countries.First().Id;
            // Act
            var result = await _service.GetByIdAsync(countryId);
            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal("Testland", result.Data.Name);
        }

        [Fact]
        public async Task GetById_ExistingId_HasIncludes()
        {
            // Arrange
            var countryId = _countries.First().Id;
            var people = _countries.First().People;
            var organisations = _countries.First().Organisations;
            var services = _countries.First().Services;
            // Act
            var result = await _service.GetByIdAsync(countryId);
            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(people, result.Data.People);
            Assert.Equal(organisations, result.Data.Organisations);
            Assert.Equal(services, result.Data.Services);
        }

        [Fact]
        public async Task GetById_NonExistingId_ReturnsNotFound()
        {
            // Arrange
            var countryId = Guid.NewGuid();
            // Act
            var result = await _service.GetByIdAsync(countryId);
            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorType.NotFound, result.ErrorType);
        }
        #endregion
    }
}
