using linq.Application.DTOs;
using linq.Application.Interfaces;
using linq.Domain.Entities;
using linq.Application.Exceptions;

namespace linq.Application.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _repo;

        public StudentService(IStudentRepository repo)
        {
            _repo = repo;
        }

        public void AddStudent(StudentDto dto)
        {
            var exists = _repo.GetAll()
                .Any(s => s.StudentEmail == dto.StudentEmail);

            if (exists)
                throw new DuplicateEmailException("Email already exists");

            var student = new Student
            {
                StudentName = dto.StudentName,
                StudentEmail = dto.StudentEmail
            };

            _repo.Add(student);
        }

        public StudentDetailsDto GetStudentDetails(int id)
        {
            var student = _repo.GetStudentWithDetails(id);

            if (student == null)
                return null;

            return new StudentDetailsDto
            {
                StudentName = student.StudentName,
                StudentEmail = student.StudentEmail,

                Subjects = student.Marks.Select(m => new SubjectMarkDto
                {
                    SubjectName = m.Subject.SubjectName,
                    Marks = m.Marks
                }).ToList()
            };
        }
    }
}
