using linq.Application.DTOs;
using linq.Domain.Entities;

namespace linq.Application.Interfaces
{
    public interface IStudentService
    {
        void AddStudent(StudentDto dto);
        StudentDetailsDto GetStudentDetails(int id);
    }
}
