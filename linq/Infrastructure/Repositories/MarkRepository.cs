using Microsoft.EntityFrameworkCore;
using linq.Infrastructure;
using linq.Domain.Entities;
using linq.Application.Interfaces;


namespace linq.Infrastructure.Repositories
{
    public class MarkRepository:IMarkRepository
    {
        private readonly AppDbContext _context;

        public MarkRepository(AppDbContext context)
        {
            _context = context;
        }
        public void Add(Mark mark)
        {
            _context.marks.Add(mark);
            _context.SaveChanges();
        }
    }
}
