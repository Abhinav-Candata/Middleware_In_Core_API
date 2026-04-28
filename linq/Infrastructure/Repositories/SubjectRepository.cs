using linq.Application.Interfaces;
using linq.Domain.Entities;
using linq.Infrastructure;

public class SubjectRepository : ISubjectRepository
{
    private readonly AppDbContext _context;

    public SubjectRepository(AppDbContext context)
    {
        _context = context;
    }

    public void Add(Subject subject)
    {
        _context.subjects.Add(subject);
        _context.SaveChanges();
    }
}