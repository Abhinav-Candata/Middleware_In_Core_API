using linq.Application.Interfaces;
using linq.Application.DTOs;
using linq.Domain.Entities;


namespace linq.Application.Services
{
    public class SubjectService:ISubjectService
    {
        private readonly ISubjectRepository _repo;

        public SubjectService(ISubjectRepository repo)
        {
            _repo = repo;
        }
        public void AddSubject(SubjectDto dto)
        {
            var subject = new Subject
            {
                SubjectName = dto.SubjectName,
            };
            _repo.Add(subject);
        }
    }
}
