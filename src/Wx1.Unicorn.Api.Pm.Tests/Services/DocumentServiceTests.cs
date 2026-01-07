using Microsoft.EntityFrameworkCore;
using Wx1.Unicorn.Api.Pm.Core.Data;
using Wx1.Unicorn.Api.Pm.Core.Services;
using Wx1.Unicorn.Api.Pm.Core.Services.Interfaces;

namespace Wx1.Unicorn.Api.Pm.Tests.Services
{
    public class DocumentServiceTests
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IDocumentsService _service;

        public DocumentServiceTests()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            _dbContext = new ApplicationDbContext(options);
            var documentTypeService = new DocumentTypeService(_dbContext);
            _service = new DocumentsService(_dbContext, documentTypeService);


        }
    }
}
