using EduPath.DTOs;
using EduPath.Models;
using EduPath.Repositories;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EduPath.Services
{
    public class ResultService : IResultService
    {
        private readonly IResultRepository _repo;

        public ResultService(IResultRepository repo)
        {
            _repo = repo;
        }

        public async Task<ResultDto> CreateAsync(CreateResultDto dto)
        {
            var r = new Result { CourseId = dto.CourseId, TraineeId = dto.TraineeId, Score = dto.Score, Grade = dto.Grade };
            var created = await _repo.AddAsync(r);
            return new ResultDto { Id = created.Id, CourseId = created.CourseId, TraineeId = created.TraineeId, Score = created.Score, Grade = created.Grade, DateRecorded = created.DateRecorded };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return false;
            await _repo.DeleteAsync(existing);
            return true;
        }

        public async Task<List<ResultDto>> GetAllAsync()
        {
            var list = await _repo.GetAllAsync();
            return list.Select(r => new ResultDto { Id = r.Id, CourseId = r.CourseId, TraineeId = r.TraineeId, Score = r.Score, Grade = r.Grade, DateRecorded = r.DateRecorded }).ToList();
        }

        public async Task<ResultDto?> GetByIdAsync(int id)
        {
            var r = await _repo.GetByIdAsync(id);
            if (r == null) return null;
            return new ResultDto { Id = r.Id, CourseId = r.CourseId, TraineeId = r.TraineeId, Score = r.Score, Grade = r.Grade, DateRecorded = r.DateRecorded };
        }

        public async Task<bool> UpdateAsync(int id, CreateResultDto dto)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return false;
            existing.CourseId = dto.CourseId;
            existing.TraineeId = dto.TraineeId;
            existing.Score = dto.Score;
            existing.Grade = dto.Grade;
            await _repo.UpdateAsync(existing);
            return true;
        }
    }
}
