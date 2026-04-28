using linq.Application.Interfaces;
using linq.Application.DTOs;
using linq.Domain.Entities;

namespace linq.Application.Services
{
    public class MarkService : IMarkService
    {
        private readonly IMarkRepository _repo;

        public MarkService(IMarkRepository repo)
        {
            _repo = repo;
        }

        public void AddMark(MarkDto dto)
        {
            var mark = new Mark
            {
                StudentId = dto.StudentId,
                SubjectId = dto.SubjectId,
                Marks = dto.Marks
            };

            _repo.Add(mark);
        }
    }
}