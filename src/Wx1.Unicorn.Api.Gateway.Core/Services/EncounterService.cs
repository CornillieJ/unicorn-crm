using Microsoft.EntityFrameworkCore;
using Wx1.Unicorn.Api.Contracts.Dtos.Gateway;
using Wx1.Unicorn.Api.Gateway.Core.Data;
using Wx1.Unicorn.Api.Gateway.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Gateway.Core.Services
{
    public class EncounterService : IEncounterService
    {
        private readonly ApplicationDbContext _dbContext;

        public EncounterService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<ResultModel<IEnumerable<EncounterGwDto>>> GetByRelationId(Guid relationId)
        {
            var encounters = await _dbContext
                .Encounters.AsNoTracking()
                .Where(e => e.RelationId == relationId)
                .Select(e => new EncounterGwDto
                {
                    Id = e.Id,
                    RelationId = e.RelationId,
                    MeetingId = e.MeetingId,
                })
                .ToListAsync();

            return ResultModel<IEnumerable<EncounterGwDto>>.Success(encounters);
        }
    }
}
