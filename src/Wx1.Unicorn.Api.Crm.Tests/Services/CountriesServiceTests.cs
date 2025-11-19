using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wx1.Unicorn.Api.Crm.Core.Data;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services;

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
            _countries = new List<Country>
            {
                new()
                {
                    Id = Guid.Parse("a1b2c3d4-e5f6-4789-90ab-cdef12345678"),
                    Name = "Testland",
                    Abbreviation = "TL",
                },
                new()
                {
                    Id = Guid.Parse("b2c3d4e5-f678-490a-bcde-f1234567890a"),
                    Name = "Examplestan",
                    Abbreviation = "EX",
                },
            };
            //Add test data to inMemory db
            _dbContext.Countries.AddRange(_countries);
            _dbContext.SaveChanges();
            //Create service
            _service = new CountriesService(_dbContext);
        }
    }
}
