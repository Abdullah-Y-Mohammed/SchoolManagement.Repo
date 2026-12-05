using SchoolManagement.BL.DTOs.Stages;
using SchoolManagement.DAL.Data;
using Microsoft.EntityFrameworkCore;
using SchoolManagement.DAL.Entities;
namespace SchoolManagement.BL.Services
{
    public class StageService
    {
        private readonly SchoolDbContext db;
        public StageService(SchoolDbContext db)
        {
            this.db = db;
        }
        public async Task<List<StageDto>> GetAllAsync(CancellationToken ct = default)
        {
            return await db.Stages
                .AsNoTracking()
                .Select(s => new StageDto
                {
                    StageId = s.StageId,
                    Name = s.StageName
                })
                .ToListAsync(ct);
        }

        public async Task<StageDto> GetByIdAsync(byte id, CancellationToken ct = default)
        {
            var stage = await db.Stages
                .AsNoTracking()
                .Where(s => s.StageId == id)
                .Select(s => new StageDto
                {
                    StageId = s.StageId,
                    Name = s.StageName
                })
                .FirstOrDefaultAsync(ct);
            if (stage is null)
                throw new KeyNotFoundException($"Stage with ID {id} not found.");
            return stage;
        }

        public async Task<StageDto> CreateAsync(CreateStageDto request, CancellationToken ct = default)
        {
            var stage = new Stage
            {
                StageName = request.Name
            };
            db.Stages.Add(stage);
            await db.SaveChangesAsync(ct);
            return new StageDto
            {
                StageId = stage.StageId,
                Name = stage.StageName
            };
        }

        public async Task<StageDto> UpdateAsync(byte id, UpdateStageDto request, CancellationToken ct = default)
        {
            var stage = await db.Stages.FindAsync(new object[] { id }, ct);
            if (stage is null)
                throw new KeyNotFoundException($"Stage with ID {id} not found.");
            stage.StageName = request.Name;
            await db.SaveChangesAsync(ct);
            return new StageDto
            {
                StageId = stage.StageId,
                Name = stage.StageName
            };
        }
        public async Task DeleteAsync(byte id, CancellationToken ct = default)
        {
            var stage = await db.Stages.FindAsync(new object[] { id }, ct);
            if (stage is null)
                throw new KeyNotFoundException($"Stage with ID {id} not found.");
            db.Stages.Remove(stage);
            await db.SaveChangesAsync(ct);
        }
    }
}
