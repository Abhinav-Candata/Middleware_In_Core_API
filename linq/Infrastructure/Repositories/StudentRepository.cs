using linq.Application.Interfaces;
using linq.Domain.Entities;
using linq.Infrastructure;
using Microsoft.EntityFrameworkCore;
using System.Linq;
public class StudentRepository : IStudentRepository
{
    private readonly AppDbContext _context;

    public StudentRepository(AppDbContext context)
    {
        _context = context;
    }

    public void Add(Student student)
    {
        _context.students.Add(student);
        _context.SaveChanges();
    }
    public Student GetStudentWithDetails(int id)
    {
        return _context.students
            .Include(s => s.Marks)
            .ThenInclude(m => m.Subject)
            .FirstOrDefault(s => s.StudentId == id);
    }
    public List<Student> GetAll()
    {
        return _context.students.ToList();
    }
}