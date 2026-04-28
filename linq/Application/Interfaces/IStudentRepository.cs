using linq.Domain.Entities;

namespace linq.Application.Interfaces
{
    public interface IStudentRepository
    {
        void Add(Student student);
        Student GetStudentWithDetails(int id);
        List<Student> GetAll();
    }
}
